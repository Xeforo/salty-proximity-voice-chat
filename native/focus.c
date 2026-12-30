// Local fixed-size streaming inference. All calls on a single worker thread.
#include <math.h>
#include <stdlib.h>
#include <string.h>
#ifdef _WIN32
#include <windows.h>
#pragma clang diagnostic ignored "-Wmacro-redefined"
#define EXPORT __declspec(dllexport)
#else
#define EXPORT __attribute__((visibility("default")))
#endif
#include <onnxruntime_c_api.h>

enum { N=512, HOP=128, BLOCK=640, HISTORY=N-HOP, STATE=6*32*256,
       SPEC=257*376, KV=32*2*64*298, DIM=192, REF=48000, WINDOW=24*BLOCK };
typedef struct { float spectrum[SPEC], k[KV], v[KV], speaker[DIM]; } Profile;
typedef struct {
    float wav[HISTORY+BLOCK], h[STATE], c[STATE], ola[N], norm[N];
    float recent[WINDOW], mic[WINDOW], gain, score;
    int soft_match;
    int blocks, quiet, verified, recheck, misses;
} Stream;
typedef struct {
    const OrtApi *api;
    OrtEnv *env;
    OrtSessionOptions *opts;
    OrtMemoryInfo *memory;
    OrtSession *enroll, *extract, *verify;
    Profile profile;
    Stream stream;
    float frames[5*N], nextH[STATE], nextC[STATE], hann2[N];
    float features[300][80], taper[400], mel[257], re[N], im[N], twiddle[N];
} Engine;

static int failed(Engine *e, OrtStatus *s) {
    if (!s) return 0;
    e->api->ReleaseStatus(s);
    return 1;
}

EXPORT void focus_free(Engine *e) {
    if (!e) return;
    const OrtApi *a=e->api;
    if (e->verify) a->ReleaseSession(e->verify);
    if (e->extract) a->ReleaseSession(e->extract);
    if (e->enroll) a->ReleaseSession(e->enroll);
    if (e->memory) a->ReleaseMemoryInfo(e->memory);
    if (e->opts) a->ReleaseSessionOptions(e->opts);
    if (e->env) a->ReleaseEnv(e->env);
    free(e);
}

static int load(Engine *e, const char *path, OrtSession **session) {
#ifdef _WIN32
    wchar_t file[4096];
    if (!MultiByteToWideChar(CP_UTF8,MB_ERR_INVALID_CHARS,path,-1,file,4096)) return 1;
#else
    const char *file=path;
#endif
    return failed(e,e->api->CreateSession(e->env,file,e->opts,session));
}

EXPORT Engine *focus_create(const OrtApiBase *base,const char *enroll,const char *chunk,const char *camp) {
    const OrtApi *a=base->GetApi(ORT_API_VERSION);
    if (!a) return NULL;
    Engine *e=calloc(1,sizeof(*e));
    if (!e) return NULL;
    e->api=a;
    if (failed(e,a->CreateEnv(ORT_LOGGING_LEVEL_ERROR,"SaltyFocus",&e->env)) ||
        failed(e,a->DisableTelemetryEvents(e->env)) ||
        failed(e,a->CreateSessionOptions(&e->opts)) ||
        failed(e,a->SetIntraOpNumThreads(e->opts,2)) ||
        failed(e,a->AddSessionConfigEntry(e->opts,"session.intra_op.allow_spinning","0")) ||
        failed(e,a->SetSessionGraphOptimizationLevel(e->opts,ORT_ENABLE_ALL)) ||
        failed(e,a->CreateCpuMemoryInfo(OrtArenaAllocator,OrtMemTypeDefault,&e->memory)) ||
        load(e,enroll,&e->enroll) || load(e,chunk,&e->extract) || load(e,camp,&e->verify)) {
        focus_free(e); return NULL;
    }
    const double tau=6.283185307179586;
    for (int i=0;i<N;i++) {
        double w=.5-.5*cos(tau*i/N);
        e->hann2[i]=(float)(w*w);
        e->twiddle[i]=(float)cos(tau*i/N);
    }
    for (int i=0;i<400;i++) e->taper[i]=(float)pow(.5-.5*cos(tau*i/399),.85);
    for (int i=0;i<=256;i++) e->mel[i]=(float)(81*log((700+i*31.25)/720)/log(8700./720));
    return e;
}

typedef struct { const char *name; float *data; int64_t shape[4]; } Tensor;
// Pre-bind output dimensions too, so mismatched models fail rather than
// returning a shorter buffer. The runtime never owns the sample buffers.
static int run(Engine *e, OrtSession *session, int inputs, int count, Tensor *t) {
    const OrtApi *a=e->api;
    const char *names[9]; OrtValue *values[9]={0}; int error=1;
    for (int i=0;i<count;i++) {
        names[i]=t[i].name;
        size_t bytes=sizeof(float),rank=0;
        while(rank<4 && t[i].shape[rank]) bytes*=t[i].shape[rank++];
        if (failed(e,a->CreateTensorWithDataAsOrtValue(e->memory,t[i].data,bytes,t[i].shape,rank,
                ONNX_TENSOR_ELEMENT_DATA_TYPE_FLOAT,&values[i]))) goto done;
    }
    error=failed(e,a->Run(session,NULL,names,(const OrtValue *const *)values,inputs,
                          names+inputs,count-inputs,values+inputs));
done:
    for (int i=0;i<count;i++) if (values[i]) a->ReleaseValue(values[i]);
    return error;
}

// Kaldi-compatible 25 ms Povey window, pre-emphasis, 80 log mel bands.
static void fbank(Engine *e,const float *x,float *bands) {
    float *r=e->re,*q=e->im,mean=0;
    for (int i=0;i<400;i++) mean+=x[i];
    mean/=400;
    for (int i=0,j=0;i<N;i++) {
        r[j]=i<400 ? ((x[i]-mean)-.97f*(x[i?i-1:0]-mean))*e->taper[i] : 0;
        q[j]=0;
        int bit=N/2;
        while (j&bit) { j^=bit; bit>>=1; }
        j|=bit;
    }
    for (int n=2;n<=N;n*=2) for (int i=0;i<N;i+=n) for (int j=0;j<n/2;j++) {
        int u=i+j,v=u+n/2,k=j*(N/n);
        float c=e->twiddle[k],s=e->twiddle[(k+N/4)%N];
        float a=c*r[v]-s*q[v],b=s*r[v]+c*q[v];
        r[v]=r[u]-a; q[v]=q[u]-b; r[u]+=a; q[u]+=b;
    }
    memset(bands,0,80*sizeof(float));
    for (int i=1;i<N/2;i++) {
        int k=(int)e->mel[i]; float f=e->mel[i]-k,p=r[i]*r[i]+q[i]*q[i];
        if (k>0) bands[k-1]+=p*(1-f);
        if (k<80) bands[k]+=p*f;
    }
    for (int j=0;j<80;j++) bands[j]=logf(fmaxf(1.19209e-7f,bands[j]));
}

static int embedding(Engine *e,const float *x,int length,float *out) {
    int rows=1+(length-400)/160;
    float sum[80]={0};
    for(int i=0;i<rows;i++) {
        fbank(e,x+i*160,e->features[i]);
        for(int j=0;j<80;j++) sum[j]+=e->features[i][j];
    }
    for(int i=0;i<rows;i++) for(int j=0;j<80;j++) e->features[i][j]-=sum[j]/rows;
    Tensor t[]={{"x",e->features[0],{1,rows,80}},{"embedding",out,{1,DIM}}};
    if (run(e,e->verify,1,2,t)) return 1;
    float norm=0;
    for(int j=0;j<DIM;j++) norm+=out[j]*out[j];
    if (!isfinite(norm) || norm<1e-10f) return 1;
    norm=sqrtf(norm);
    for(int j=0;j<DIM;j++) out[j]/=norm;
    return 0;
}

EXPORT int focus_profile(Engine *e,float *sample,void *data,int size) {
    if (size!=sizeof(Profile)) return 1;
    Profile *p=&e->profile;
    if (sample) {
        Tensor t[]={{"enroll",sample,{1,REF}},{"enroll_n",p->spectrum,{257,376}},
                    {"k",p->k,{32,2,64,298}},{"v",p->v,{32,2,298,64}}};
        if (run(e,e->enroll,1,4,t) || embedding(e,sample,REF,p->speaker)) return 1;
        memcpy(data,p,size);
    } else memcpy(p,data,size);
    return 0;
}

// Pool two consistent normalized embeddings. Don't enrol a second person
// if the remainder of the recording sounds unlike the primary speaker.
EXPORT int focus_extend(Engine *e,float *sample,void *data,int size) {
    float other[DIM],dot=0;
    if (size!=sizeof(Profile) || !sample || embedding(e,sample,REF,other)) return 1;
    float *speaker=e->profile.speaker;
    for (int i=0;i<DIM;i++) dot+=speaker[i]*other[i];
    if (dot>=.25f) {
        float norm=sqrtf(2+2*dot);
        for (int i=0;i<DIM;i++) speaker[i]=(speaker[i]+other[i])/norm;
        memcpy(data,&e->profile,size);
    }
    return 0;
}

static int similarity(Engine *e,const float *audio,int length,float *score) {
    float vector[DIM];
    if (embedding(e,audio,length,vector)) return 1;
    *score=0;
    for (int i=0;i<DIM;i++) *score+=vector[i]*e->profile.speaker[i];
    return 0;
}

EXPORT int focus_process(Engine *e,const float *input,float *out,int reset,int strict,float *score) {
    Stream *s=&e->stream; Profile *p=&e->profile;
    if (reset) { memset(s,0,sizeof(*s)); s->gain=1; }
    memcpy(s->wav+HISTORY,input,BLOCK*sizeof(float));
    // The overlap-add output starts HISTORY samples behind the microphone.
    float input_energy=0;
    for (int i=0;i<BLOCK;i++) input_energy+=s->wav[i]*s->wav[i];
    Tensor t[]={{"wav",s->wav,{1,HISTORY+BLOCK}},{"enroll_n",p->spectrum,{257,376}},
        {"k",p->k,{32,2,64,298}},{"v",p->v,{32,2,298,64}},
        {"h",s->h,{6,32,256}},{"c",s->c,{6,32,256}},{"frames",e->frames,{1,5,N}},
        {"h_out",e->nextH,{6,32,256}},{"c_out",e->nextC,{6,32,256}}};
    if (run(e,e->extract,6,9,t)) return 1;
    memcpy(s->h,e->nextH,sizeof(s->h)); memcpy(s->c,e->nextC,sizeof(s->c));
    for(int j=0;j<5;j++) {
        for(int i=0;i<N;i++) { s->ola[i]+=e->frames[j*N+i]; s->norm[i]+=e->hann2[i]; }
        for(int i=0;i<HOP;i++) out[j*HOP+i]=reset && j<3 ? 0 : -.5f*s->ola[i]/s->norm[i];
        memmove(s->ola,s->ola+HOP,HISTORY*sizeof(float)); memset(s->ola+HISTORY,0,HOP*sizeof(float));
        memmove(s->norm,s->norm+HOP,HISTORY*sizeof(float)); memset(s->norm+HISTORY,0,HOP*sizeof(float));
    }
    // Measure VoxLock's output *before* applying the verifier gain. An old
    // rejection or a window of background noise must not mute the next word.
    float energy=0;
    for(int i=0;i<BLOCK;i++) energy+=out[i]*out[i];
    // About -62 dBFS after separation, six blocks (240 ms) to end a phrase.
    if (energy>BLOCK*6.4e-7f) s->quiet=0;
    else if (s->quiet<6) s->quiet++;
    if (!strict || s->quiet>=6) {
        s->blocks=s->verified=s->recheck=s->misses=s->soft_match=0;
    } else if (s->blocks || !s->quiet) {
        memmove(s->recent,s->recent+BLOCK,(WINDOW-BLOCK)*sizeof(float));
        memcpy(s->recent+WINDOW-BLOCK,out,BLOCK*sizeof(float));
        memmove(s->mic,s->mic+BLOCK,(WINDOW-BLOCK)*sizeof(float));
        memcpy(s->mic+WINDOW-BLOCK,s->wav,BLOCK*sizeof(float));
        // A single short phoneme isn't reliable evidence against the speaker.
        // Use 320–960 ms of this phrase, with no additional audio delay.
        if (s->blocks<WINDOW/BLOCK) s->blocks++;
        if (s->recheck) s->recheck--;
        if (!s->quiet && s->blocks>=8 && !s->recheck) {
            int length=s->blocks*BLOCK;
            if (similarity(e,s->recent+WINDOW-length,length,&s->score)) return 1;
            float threshold=.003f*strict-.06f;
            // VoxLock can attenuate quiet syllables enough to lose the voice
            // signature. Cross-check the aligned microphone window with a
            // higher confidence requirement. Never mix raw audio into output.
            float power=0;
            for (int i=WINDOW-length;i<WINDOW;i++) power+=s->mic[i]*s->mic[i];
            int soft=power<length*.015f*.015f;
            s->soft_match=0;
            if (s->score<threshold || soft) {
                float raw_score;
                if (similarity(e,s->mic+WINDOW-length,length,&raw_score)) return 1;
                if (raw_score>=threshold+.20f) {
                    s->score=fmaxf(s->score,raw_score);
                    s->soft_match=soft;
                }
            }
            // Count consecutive mismatches, with a small recovery margin.
            // Once rejected, recheck a shorter window so a change of speaker
            // can be picked up quickly even when there is no intervening gap.
            if (s->misses && s->score<threshold && length>8*BLOCK) {
                float short_score=0;
                if (similarity(e,s->recent+WINDOW-8*BLOCK,8*BLOCK,&short_score)) return 1;
                if (short_score>threshold+.06f) s->score=short_score;
            }
            if (s->score>=threshold) s->misses=0;
            else if (s->misses<3) s->misses++;
            s->verified=1;
            s->recheck=s->misses ? 3 : 4;
        }
    }
    memcpy(s->wav,s->wav+BLOCK,HISTORY*sizeof(float));
    *score=s->verified?s->score:-2;
    // Keep VoxLock's isolated signal intact on one bad check. A long verifier
    // window can still describe the previous speaker when the player starts
    // talking. If the separator now passes nearly all the signal, let that
    // onset through at reduced gain while the short check catches up.
    float target=s->misses>=3 ? 0 : s->misses==2 ? .4f : 1;
    if (s->misses>=2 && !s->quiet && energy>.64f*input_energy)
        target=fmaxf(target,.8f*(1-.01f*strict));
    // Restore some level only on a verified quiet phrase. Cap the boost
    // and leave silence, loud onsets and near-total rejections alone.
    if (s->soft_match && !s->quiet && input_energy<BLOCK*.02f*.02f && energy>.005f*input_energy)
        target=fmaxf(1,fminf(2.5f,.65f*sqrtf(input_energy/energy)));
    for(int i=0;i<BLOCK;i++) {
        if (!isfinite(out[i])) return 1;
        out[i]*=s->gain+(target-s->gain)*(i+1)/BLOCK;
    }
    s->gain=target;
    return 0;
}

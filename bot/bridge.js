import { createHmac } from 'node:crypto';
import { OpusDecoder } from 'opus-decoder';

export async function makeDecoder() {
  const decoder = new OpusDecoder({ sampleRate: 24000, channels: 1 });
  await decoder.ready;
  return decoder;
}

export function decode(decoder, opus) {
  const { channelData, samplesDecoded, errors } = decoder.decodeFrame(opus);
  if (errors.length || !samplesDecoded || samplesDecoded % 240) throw Error('Invalid Discord frame');
  return channelData[0];
}

export function sender(key, send) {
  let last = 0;
  return (pcm = [], preview = false) => {
    if (pcm.length % 240) throw Error('Expected whole 10 ms frames');
    for (let i = 0; i < Math.max(1, pcm.length); i += 240) {
      const body = Buffer.alloc(pcm.length ? 492 : 12);
      last = Math.max(last + 1, Date.now() * 1000);
      body.writeBigInt64LE(BigInt(last));
      body.write(preview ? 'TST2' : 'PCM2', 8);
      for (let j = 0; j < 240 && pcm.length; j++) {
        body.writeInt16LE(Math.round(32767 * Math.max(-1, Math.min(1, pcm[i+j]))), 12 + j*2);
      }
      send(Buffer.concat([body, createHmac('sha256', key).update(body).digest()]));
    }
  };
}

export function listen(receiver, userId, allowed, send) {
  let stopped = false, stream, retry;
  function subscribe() {
    stream = receiver.subscribe(userId);
    stream.on('data', opus => {
      if (!stopped && allowed() && opus.length) send(opus);
    });
    stream.on('error', () => console.warn('Ошибка приёма Discord, повторное подключение…'));
    stream.once('close', () => {
      if (!stopped) retry = setTimeout(subscribe, 500);
    });
  }
  subscribe();
  return () => { stopped = true; clearTimeout(retry); stream.destroy(); };
}

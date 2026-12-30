# SaltyProximityVoiceChat · Português (Portugal)

[Languages / Языки](./README.md) · [GitHub](https://github.com/Xeforo/salty-proximity-voice-chat) · AGPL-3.0-only

## Instalação

Instale o mod no computador de cada jogador. Usa a versão Steam de Valheim com o jogo cruzado desativado. Os jogadores sem o mod podem entrar, mas não podem usar o chat de voz.

Feche o jogo. No r2modman, instale o BepInExPack Valheim e o mod. Importe o ficheiro local `*-Thunderstore.zip` em **Settings → Import local mod** e inicie com **Start modded**. Na instalação manual, instale primeiro o BepInEx e extraia `SaltyProximityVoiceChat.zip` para a pasta do jogo ou para a raiz do perfil.

Ao atualizar, remova primeiro o plugin antigo. Mantenha o seu ficheiro de configuração: `BepInEx/config/salty.proximitychat.cfg`

**A interface segue a linguagem do jogo. O microfone está aberto por defeito. Todos os sons, incluindo o ruído de fundo, são enviados automaticamente para os ouvintes próximos num raio de 120 metros.**

## Teclas predefinidas

- **F8** — Definições de voz
- **F9** — Silenciar microfone
- **F10** — Silenciar outros jogadores
- **V** — Conversar
- **B** — Chamamento mundial · Mantenha a tecla premida até 10 segundos.

Prima F8 no mundo. Em «Controlos → Atalhos», clique na tecla atual e prima a nova tecla. Selecione «Guardar e fechar».

## Modos de microfone

- **Manter premido** — Mantenha a tecla premida enquanto fala.
- **Alternar** — Prima uma vez para falar e novamente para parar.
- **Ativação por voz** — Se houver ouvintes ao alcance, a transmissão começa quando o som atinge o limiar.
- **Sempre ligado** — Todo o áudio é enviado enquanto os ouvintes estão por perto.

**Microfone → Entrada / Testes** · Escolha o seu dispositivo de entrada com as setas. Teste o seu microfone com auscultadores e ajuste o ganho. O teste utiliza o microfone mesmo quando está sem som, mas o som permanece no computador.

O ajuste automático do volume aumenta a fala silenciosa e limita os picos. Reduza o ganho se o ruído de fundo for demasiado elevado.

**F8 → Microfone → Redução de ruído** · Atenua ruídos constantes, como o de uma ventoinha. Valor predefinido: 60%. Selecione 0% para desativar.

- **Thunderstore** · 5 ms · 0% → 0 ms
- **`SaltyProximityVoiceChat.zip`** · **RNNoise** ☑ 20 ms · ☐ 5 ms · 0% → 0 ms

**F8 → Especial** · Isolamento de voz (experimental). Inicia a gravação e lê em voz alta durante 6 segundos em silêncio. Testa antes de ativar. **Gravar amostra** → **Testar microfone** → **Só a minha voz**. O perfil fica neste computador. O filtro exige mais do processador, aumenta a latência e pode deixar passar outras vozes. `BepInEx/SaltyVoicePrivate/` · **Eliminar perfil**.

- **Thunderstore** · `speaker-v1.bin` · Ao mudares da versão 0.9.x, grava uma nova amostra. O filtro não separa as vozes de pessoas que falam ao mesmo tempo.
- **`SaltyProximityVoiceChat.zip`** · `voice-v1.bin` · VoxLock + CAM++

**Só a minha voz** → **Redução de ruído** · **Rigor da verificação**: 60%

**F8 → Tamanho do texto** · − / + · 90–120%

**Calibrar limiar** · Para ativação por voz, inicie a calibração e mantenha-se em silêncio durante 2,5 segundos. Ajuste o limite e o atraso após a fala, se necessário.

## Áudio e jogadores

Se ambos usarem a versão 0.9.6 ou posterior, podes falar com os jogadores perto da tua sepultura até renasceres. O microfone aberto continua ativo. Prime F9 para o silenciar.

Aplica-se o menor dos dois alcances de voz. As vozes desvanecem com a distância. Rode a câmara para mudar a direção de audição. Paredes, água e salas afetam o som.

**Áudio → Testes → Teste estéreo com microfone** · Utilize auscultadores estéreo. Durante o teste estéreo, fale continuamente. A direção muda a cada dois segundos.

**Áudio / Jogadores** · Aumente o volume de entrada até 300% ou ajuste cada leitor em separado até 200%. Se o som falhar, tente aumentar o buffer de 30 para 50 milissegundos.

Junte-se ao mesmo mundo, fique a alguns metros de distância e espere que o Steam se ligue. Revezem-se a falar. Abrir o menu, escrever chat ou mudar para outra janela interrompe a transmissão.

## Chamadas e privacidade

**Chamamento mundial** · Mantenha premida a tecla de chamada para falar com todos os utilizadores do mod ligados até 10 segundos. Largue a tecla para parar. Aguarde 60 segundos desde o início da chamada antes de voltar a premir.

As chamadas partilham as suas coordenadas aproximadas em passos de 8 metros, mesmo que a sua posição esteja oculta no mapa. Os pacotes de fala normais não contêm coordenadas. Silenciar o microfone também bloqueia as chamadas.

A voz é enviada diretamente entre jogadores através do Steam. O diagnóstico local regista tempos, níveis e distâncias sem gravação de áudio. Mantenha a sua configuração privada porque contém identificadores Steam. Para desativar o registo, defina:

```ini
[Diagnostics]
Enabled = false
```

## Servidor dedicado (opcional, experimental)

Instale o mesmo pacote com o BepInEx no servidor para definir regras comuns. Inicie o servidor uma vez, pare-o, edite o ficheiro de configuração e reinicie-o. `BepInEx/config/salty.proximitychat.cfg`

```ini
[Server]
MaxRadius = 240
AllowShout = true
```

`MaxRadius` define um limite de 3 a 240 m para a voz de proximidade. `AllowShout = false` desativa o envio e a receção de chamamentos mundiais nos clientes compatíveis.

Os clientes compatíveis aplicam estas regras sem alterar as definições guardadas. Os clientes mais antigos ou modificados podem ignorá-los. As regras do servidor foram testadas apenas com ligações simuladas.

## Configuração e resolução de problemas

Saia do jogo antes de editar este ficheiro. Os valores seguintes são os predefinidos para novos perfis. `BepInEx/config/salty.proximitychat.cfg`

```ini
[Voice]
Mode = Open
Radius = 120
FullVolumeMeters = 3
Volume = 1
Gain = 4
AutoLevel = true
ThresholdDb = -41
TailMs = 250
BufferMs = 30
Walls = true
WallStrength = 1
Reverb = true
RoomMix = 0.8
```

Por predefinição, a distância não atenua a voz nos primeiros 3 m. Aplica-se o menor alcance entre as definições dos dois jogadores e o limite do servidor. Nesse limite, a voz deixa de se ouvir.

O ganho do microfone é de 400% por defeito. O nivelamento automático atua antes da codificação e também se aplica às chamadas. O medidor e a calibração utilizam o nível antes da correção automática.

A memória intermédia de áudio pode ser ajustada de 10 a 80 ms, em passos de 10 ms. O novo valor aplica-se às novas fontes de voz. Uma fonte de voz normal é removida após um segundo sem pacotes.

A pedra atenua mais a voz do que a madeira. Reduza a atenuação pelas paredes para ouvir melhor. A 0%, não são verificadas as barreiras. Uma barreira sólida oculta o marcador por cima do jogador que está a falar.

Os reflexos são mais fortes em ambientes interiores e subterrâneos. A definição dos reflexos como zero não desativa o eco separado para chamadas. Debaixo de água, as frequências altas são atenuadas.

A distância é medida a partir da sua personagem. Se ambos os lados soarem iguais no teste estéreo, verifique se o áudio mono está ativado no seu sistema ou auscultadores.

## Diagnóstico local

Teste com dois jogadores utilizando a mesma versão mod. Aguarde dez segundos, fale baixo e normalmente, depois compare uma porta aberta e uma porta fechada à mesma distância. Anote a hora de quaisquer interrupções.

Saia do jogo normalmente e guarde toda a pasta da sessão de cada computador. As últimas cinco sessões são mantidas. Procure o resumo e os ficheiros de eventos nesta pasta: `BepInEx/SaltyProximityVoiceChatLogs/` → `summary.txt`, `events-*.csv`

Se a pasta estiver em falta, verifique o seguinte registo para erros de carregamento. Este registo pode conter dados pessoais. `BepInEx/LogOutput.log`

Para comparar duas sessões do mesmo teste, execute este comando no diretório de origem com o Python 3.9 ou posterior. Substitua os dois últimos argumentos pelas pastas da sessão.

```sh
python3 analyze.py SESSION_A SESSION_B
```

Os números dos pacotes repetem-se a cada 65 536 fotogramas. As folgas podem ser causadas por filtragem ou alterações na distância. O Steam informa o tempo de ida e volta. As medições terminam no misturador Unity e não podem determinar o atraso exato do microfone aos auscultadores.

## Compilação a partir do código-fonte

No Linux, instale as seguintes ferramentas e utilize os comandos abaixo. Defina as duas variáveis de ambiente se o seu jogo e perfil utilizarem caminhos diferentes. Os testes utilizam dados simulados.

.NET SDK 8 · Python 3.9+ · curl · unzip

`MANAGED` → `Valheim/valheim_Data/Managed` · `BEPINEX_CORE` → `BepInEx/core`

**Thunderstore**

```sh
./build.sh --thunderstore
dotnet run --project tests/Smoke.csproj -c Release -p:Thunderstore=true
```

**Thunderstore + `SaltyProximityVoiceChat.zip`** · + Zig 0.13.0 · tar

```sh
./build.sh
dotnet run --project tests/Smoke.csproj -c Release
```

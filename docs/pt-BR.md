# SaltyProximityVoiceChat · Português (Brasil)

[Languages / Языки](./README.md) · [GitHub](https://github.com/Xeforo/salty-proximity-voice-chat) · AGPL-3.0-only

## Instalação

Instale o mod no computador de cada jogador. Use a versão Steam de Valheim com o jogo cruzado desativado. Jogadores sem o mod podem entrar, mas não podem usar o chat de voz.

Feche o jogo. No r2modman, instale o BepInExPack Valheim e o mod. Importe um `*-Thunderstore.zip` local em **Settings → Import local mod** e abra o jogo com **Start modded**. Para instalar manualmente, instale primeiro o BepInEx e extraia `SaltyProximityVoiceChat.zip` na pasta do jogo ou na raiz do perfil.

Ao atualizar, remova primeiro o plugin antigo. Mantenha seu arquivo de configuração: `BepInEx/config/salty.proximitychat.cfg`

**A interface segue a linguagem do jogo. O microfone está aberto por padrão. Todos os sons, incluindo ruído de fundo, são enviados automaticamente para ouvintes próximos num raio de 120 metros.**

## Teclas padrão

- **F8** — Configurações de voz
- **F9** — Silenciar microfone
- **F10** — Silenciar outros jogadores
- **V** — Conversar
- **B** — Chamado mundial · Segure a tecla por até 10 segundos.

Pressione F8 no mundo. Em “Controles → Atalhos”, clique na tecla atual e pressione a nova. Selecione “Salvar e fechar”.

## Modos de microfone

- **Segure para falar** — Segure a tecla enquanto fala.
- **Alternar** — Pressione uma vez para falar e novamente para parar.
- **Ativação por voz** — Se houver ouvintes no alcance, a transmissão começa quando o áudio atinge o limiar.
- **Sempre ligado** — Todo o áudio é enviado enquanto os ouvintes estão por perto.

**Microfone → Entrada / Testes** · Escolha seu dispositivo de entrada com as setas. Teste seu microfone com fones de ouvido e ajuste o ganho. O teste usa o microfone mesmo quando está sem som, mas o som permanece no computador.

O ajuste automático do volume aumenta a fala silenciosa e limita os picos. Reduza o ganho se o ruído de fundo for muito alto.

**F8 → Microfone → Supressão de ruído** · Reduz ruídos constantes, como o de um ventilador. Padrão: 60%. Selecione 0% para desativar.

- **Thunderstore** · 5 ms · 0% → 0 ms
- **`SaltyProximityVoiceChat.zip`** · **RNNoise** ☑ 20 ms · ☐ 5 ms · 0% → 0 ms

**F8 → Especial** · Isolamento de voz (experimental). Inicie a gravação e leia em voz alta por 6 segundos em silêncio. Teste antes de ativar. **Gravar amostra** → **Testar microfone** → **Só minha voz**. O perfil fica neste computador. O filtro exige mais da CPU, aumenta a latência e pode deixar passar outras vozes. `BepInEx/SaltyVoicePrivate/` · **Excluir perfil**.

- **Thunderstore** · `speaker-v1.bin` · Ao atualizar da versão 0.9.x, grave uma nova amostra. O filtro não separa as vozes de pessoas que falam ao mesmo tempo.
- **`SaltyProximityVoiceChat.zip`** · `voice-v1.bin` · VoxLock + CAM++

**Só minha voz** → **Supressão de ruído** · **Rigor da verificação**: 60%

**F8 → Tamanho do texto** · − / + · 90–120%

**Calibrar limiar** · Para ativação por voz, inicie a calibração e fique em silêncio por 2,5 segundos. Ajuste o limite e o atraso após a fala, se necessário.

## Áudio e jogadores

Se os dois usarem a versão 0.9.6 ou mais recente, você poderá conversar com jogadores perto do seu túmulo até renascer. O microfone aberto continua ativo. Pressione F9 para silenciá-lo.

Aplica-se o menor dos dois alcances de voz. As vozes desaparecem com a distância. Gire a câmera para mudar a direção de audição. Paredes, água e salas afetam o som.

**Áudio → Testes → Teste estéreo com microfone** · Use fones de ouvido estéreo. Durante o teste estéreo, fale continuamente. A direção muda a cada dois segundos.

**Áudio / Jogadores** · Aumente o volume de entrada em até 300% ou ajuste cada player separadamente em até 200%. Se o som falhar, tente aumentar o buffer de 30 para 50 milissegundos.

Junte-se ao mesmo mundo, fique a alguns metros de distância e espere a conexão de voz ser estabelecida. Revezem-se falando. Abrir o menu, digitar chat ou mudar para outra janela interrompe a transmissão.

## Chamadas e privacidade

**Chamado mundial** · Segure a tecla de chamada para falar com todos os usuários do mod conectados por até 10 segundos. Solte para parar. Aguarde 60 segundos desde o início da chamada antes de pressionar novamente.

As chamadas compartilham suas coordenadas aproximadas em passos de 8 metros, mesmo que sua posição esteja oculta no mapa. Pacotes de fala normais não contêm coordenadas. Silenciar o microfone também bloqueia chamadas.

A voz é enviada diretamente entre jogadores via Steam. O diagnóstico local registra tempos, níveis e distâncias sem gravação de áudio. Mantenha sua configuração privada porque ela contém identificadores do Steam. Para desativar o registro, defina:

```ini
[Diagnostics]
Enabled = false
```

## Servidor dedicado (opcional, experimental)

Instale o mesmo pacote com BepInEx no servidor para definir regras comuns. Inicie o servidor uma vez, pare-o, edite o arquivo de configuração e reinicie-o. `BepInEx/config/salty.proximitychat.cfg`

```ini
[Server]
MaxRadius = 240
AllowShout = true
```

`MaxRadius` define um limite de 3 a 240 m para a voz de proximidade. `AllowShout = false` desativa o envio e a recepção de chamados mundiais em clientes compatíveis.

Os clientes compatíveis aplicam essas regras sem alterar as configurações salvas. Clientes mais antigos ou modificados podem ignorá-los. As regras do servidor foram testadas apenas com conexões simuladas.

## Configuração e solução de problemas

Saia do jogo antes de editar este arquivo. Os valores a seguir são os padrões para novos perfis. `BepInEx/config/salty.proximitychat.cfg`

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

Por padrão, a distância não atenua a voz nos primeiros 3 m. Vale o menor alcance entre os dois jogadores e o limite do servidor. Nesse limite, a voz fica inaudível.

O ganho do microfone é 400% por padrão. O nivelamento automático atua antes da codificação e também se aplica às chamadas. O medidor e a calibração usam o nível antes da correção automática.

O buffer de áudio pode ser ajustado de 10 a 80 ms, em passos de 10 ms. A mudança vale para novas fontes de voz. Uma fonte de voz comum é removida após um segundo sem pacotes.

A pedra abafa mais a voz do que a madeira. Reduza o abafamento pelas paredes para ouvir a fala com mais clareza. Em 0%, o mod não verifica obstáculos. Uma barreira sólida esconde o indicador sobre o jogador que está falando.

Os reflexos são mais fortes em ambientes internos e subterrâneos. Definir os reflexos como zero não desativa o eco separado para chamadas. Debaixo d'água, as altas frequências são atenuadas.

A distância é medida a partir do seu personagem. Se ambos os lados soarem iguais no teste de estéreo, verifique se o áudio mono está habilitado em seu sistema ou fone de ouvido.

## Diagnóstico local

Teste com dois jogadores usando a mesma versão mod. Espere dez segundos, fale baixo e normalmente, depois compare uma porta aberta e uma porta fechada à mesma distância. Anote o horário de quaisquer interrupções.

Saia do jogo normalmente e salve toda a pasta da sessão de cada computador. As últimas cinco sessões são mantidas. Procure o resumo e os arquivos de eventos nesta pasta: `BepInEx/SaltyProximityVoiceChatLogs/` → `summary.txt`, `events-*.csv`

Se a pasta estiver faltando, verifique o seguinte log para erros de carregamento. Este registro pode conter dados pessoais. `BepInEx/LogOutput.log`

Para comparar duas sessões do mesmo teste, execute este comando no diretório de origem com Python 3.9 ou posterior. Substitua os dois últimos argumentos pelas pastas da sessão.

```sh
python3 analyze.py SESSION_A SESSION_B
```

Os números dos pacotes se repetem a cada 65 536 quadros. As lacunas podem ser causadas por filtragem ou alterações na distância. O Steam informa o tempo de ida e volta. As medições terminam no mixer Unity e não podem determinar o atraso exato do microfone aos fones de ouvido.

## Compilação a partir do código-fonte

No Linux, instale as seguintes ferramentas e use os comandos abaixo. Defina as duas variáveis de ambiente se o seu jogo e perfil usarem caminhos diferentes. Os testes usam dados simulados.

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

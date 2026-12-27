# SaltyProximityVoiceChat · Português (Portugal)

[Languages / Языки](./README.md) · [GitHub](https://github.com/Xeforo/salty-proximity-voice-chat) · AGPL-3.0-only

## Instalação

Instale o mod no computador de cada jogador. Usa a versão Steam de Valheim com o jogo cruzado desativado. Os jogadores sem o mod podem entrar, mas não podem usar o chat de voz.

Feche o jogo. Instale o BepInExPack Valheim e este mod com o r2modman. Para instalação manual, extraia o seguinte ficheiro para a pasta do seu jogo ou perfil: `SaltyProximityVoiceChat.zip`

Ao atualizar, remova primeiro o plugin antigo. Mantenha o seu ficheiro de configuração: `BepInEx/config/salty.proximitychat.cfg`

**A interface segue a linguagem do jogo. O microfone está aberto por defeito. Todos os sons, incluindo o ruído de fundo, são enviados automaticamente para os ouvintes próximos num raio de 60 metros.**

## Chaves padrão

- **F8** — Definições de voz
- **F9** — Microfone mudo
- **F10** — Silenciar outros jogadores
- **V** — Conversar
- **B** — Chame todos os jogadores (mantenha até 10 segundos)

Prima a tecla actual no separador de controlos e, em seguida, prima uma nova tecla para alterar a ligação. Guarde as suas alterações com o botão no canto inferior direito.

## Modos de microfone

- **Manter premido** — Segure a tecla enquanto fala.
- **Alternar** — Prima uma vez para falar e novamente para parar.
- **Ativação por voz** — Quando os jogadores estão próximos, apenas são enviados sons acima do limite.
- **Sempre ligado** — Todo o áudio é enviado enquanto os ouvintes estão por perto.

Escolha o seu dispositivo de entrada com as setas. Teste o seu microfone com auscultadores e ajuste o ganho. O teste utiliza o microfone mesmo quando está sem som, mas o som permanece no computador.

O ajuste automático do volume aumenta a fala silenciosa e limita os picos. Reduza o ganho se o ruído de fundo for demasiado elevado.

**Definir limite utilizando ruído ambiente** · Para ativação por voz, inicie a calibração e mantenha-se em silêncio durante 2,5 segundos. Ajuste o limite e o atraso após a fala, se necessário.

## Som e jogadores

Aplica-se o menor dos dois intervalos de voz. As vozes desvanecem com a distância. Rode a câmara para mudar a direção de audição. Paredes, água e salas afetam o som.

**Teste estéreo com microfone** · Utilize auscultadores estéreo. Durante o teste estéreo, fale continuamente. A direção muda a cada dois segundos.

Aumente o volume de entrada até 300% ou ajuste cada leitor em separado até 200%. Se o som falhar, tente aumentar o buffer de 30 para 50 milissegundos.

Junte-se ao mesmo mundo, fique a alguns metros de distância e espere que o Steam se ligue. Revezem-se a falar. Abrir o menu, escrever chat ou mudar para outra janela interrompe a transmissão.

## Chamadas e privacidade

Mantém pressionada a tecla de chamada para falar com todos os utilizadores do mod ligados até 10 segundos. Solte para parar. Aguarde 60 segundos desde o início da chamada antes de voltar a premir.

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
MaxRadius = 60
AllowShout = true
```

O servidor pode limitar o alcance entre 3 e 60 metros. A seguinte configuração desativa as chamadas para todos: `AllowShout = false`

Os clientes compatíveis aplicam estas regras sem alterar as definições guardadas. Os clientes mais antigos ou modificados podem ignorá-los. As regras do servidor foram testadas apenas com ligações simuladas.

## Configuração e resolução de problemas

Saia do jogo antes de editar este ficheiro. Os valores seguintes são os predefinidos para novos perfis. `BepInEx/config/salty.proximitychat.cfg`

```ini
[Voice]
Mode = Open
Radius = 60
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

Os primeiros três metros estão no volume máximo. Aplica-se o intervalo mais curto escolhido pelo jogador ou pelo servidor. O som desaparece em silêncio àquela distância.

O ganho do microfone é de 400% por defeito. O nivelamento automático atua antes da codificação e também se aplica às chamadas. O medidor e a calibração utilizam o nível antes da correção automática.

O buffer de som pode ser definido de 10 a 80 milissegundos em passos de 10. As alterações entram em vigor quando a próxima fonte de áudio é iniciada após uma pausa de mais de um segundo.

A pedra bloqueia mais o som do que a madeira. Reduza o abafamento da parede para ouvir as vozes com mais clareza. Em zero, a deteção de obstáculos é desativada. Uma barreira sólida esconde o marcador acima do altifalante.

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

Os números dos pacotes repetem-se a cada 65.536 fotogramas. As folgas podem ser causadas por filtragem ou alterações na distância. O Steam informa o tempo de ida e volta. As medições terminam no misturador Unity e não podem determinar o atraso exato do microfone aos auscultadores.

## Construindo a partir da fonte

No Linux, instale as seguintes ferramentas e utilize os comandos abaixo. Defina as duas variáveis ​​de ambiente se o seu jogo e perfil utilizarem caminhos diferentes. Os testes utilizam dados simulados.

.NET SDK 8 · Python 3.9+ · curl · unzip

`MANAGED` → `Valheim/valheim_Data/Managed` · `BEPINEX_CORE` → `BepInEx/core`

```sh
./build.sh
dotnet run --project tests/Smoke.csproj
```

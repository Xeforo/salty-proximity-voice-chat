# SaltyProximityVoiceChat · Español

[Languages / Языки](./README.md) · [GitHub](https://github.com/Xeforo/salty-proximity-voice-chat) · AGPL-3.0-only

## Instalación

Instala el mod en la computadora de cada jugador. Usa la versión Steam de Valheim con el juego cruzado desactivado. Los jugadores sin el mod pueden unirse pero no pueden usar el chat de voz.

Cierre el juego. Instale BepInExPack Valheim y el mod en r2modman. Para importar `*-Thunderstore.zip`, use **Settings → Import local mod**. Inicie con **Start modded**. Para instalar manualmente, instale BepInEx y descomprima `SaltyProximityVoiceChat.zip` en la carpeta del juego o en la raíz del perfil.

Al actualizar, elimine primero el complemento anterior. Mantenga su archivo de configuración: `BepInEx/config/salty.proximitychat.cfg`

**La interfaz sigue el idioma del juego. El micrófono está abierto de forma predeterminada. Todos los sonidos, incluido el ruido de fondo, se envían automáticamente a los oyentes cercanos en un radio de 120 metros.**

## Teclas predeterminadas

- **F8** — Configuraciones de voz
- **F9** — Silenciar micrófono
- **F10** — Silenciar a otros jugadores
- **V** — Hablar / alternar
- **B** — Llamamiento a todo el mundo · Mantenga pulsada la tecla hasta 10 segundos.

Pulse F8 en el mundo. En «Controles → Asignación de teclas», haga clic en la asignación actual y pulse la nueva tecla. Seleccione «Guardar y cerrar».

## Modos de micrófono

- **Mantener pulsado** — Mantenga presionada la tecla mientras habla.
- **Alternar** — Presione una vez para hablar y nuevamente para detenerse.
- **Activación por voz** — Si hay oyentes al alcance, la transmisión empieza cuando el sonido alcanza el umbral.
- **Siempre encendido** — Todo el audio se envía mientras los oyentes están cerca.

**Micrófono → Entrada / Pruebas** · Elija su dispositivo de entrada con las flechas. Pruebe su micrófono con auriculares y ajuste la ganancia. La prueba utiliza su micrófono incluso cuando está silenciado, pero el sonido permanece en su computadora.

El ajuste automático del volumen potencia el habla tranquila y limita los picos. Reduzca la ganancia si el ruido de fondo es demasiado alto.

**F8 → Micrófono → Reducción de ruido** · Atenúa el ruido constante, como el de un ventilador. Valor predeterminado: 60 %. Para desactivarla, elige 0 %.

- **Thunderstore** · 5 ms · 0% → 0 ms
- **`SaltyProximityVoiceChat.zip`** · **RNNoise** ☑ 20 ms · ☐ 5 ms · 0% → 0 ms

**F8 → Especial** · Aislamiento de voz (experimental). Inicia la grabación y lee en voz alta durante 6 segundos en silencio. Haz una prueba antes de activar. **Grabar muestra** → **Probar micrófono** → **Solo mi voz**. El perfil se guarda en este equipo. El filtro aumenta el uso de CPU y la latencia y puede dejar pasar otras voces. `BepInEx/SaltyVoicePrivate/` · **Eliminar perfil**.

- **Thunderstore** · `speaker-v1.bin` · Al pasar de la versión 0.9.x, graba una muestra nueva. El filtro no puede separar voces que se superponen.
- **`SaltyProximityVoiceChat.zip`** · `voice-v1.bin` · VoxLock + CAM++

**Solo mi voz** → **Reducción de ruido** · **Rigor de verificación**: 60%

**F8 → Tamaño del texto** · − / + · 90–120%

**Calibrar umbral** · Para activación por voz, inicie la calibración y permanezca en silencio durante 2,5 segundos. Ajuste el umbral y la duración de transmisión tras hablar si es necesario.

## Sonido y jugadores

Si ambos usan la versión 0.9.6 o posterior, puedes hablar con los jugadores que estén cerca de tu tumba hasta que reaparezcas. El micrófono abierto sigue activo. Pulsa F9 para silenciarlo.

Se aplica el rango de voz más corto de los dos. Las voces se desvanecen con la distancia. Gire la cámara para cambiar la dirección de escucha. Las paredes, el agua y las habitaciones influyen en el sonido.

**Sonido → Pruebas → Prueba estéreo con micrófono** · Utilice auriculares estéreo. Durante la prueba estéreo, hable continuamente. La dirección cambia cada dos segundos.

**Sonido / Jugadores** · Aumente el volumen entrante hasta un 300% o ajuste cada jugador por separado hasta un 200%. Si el sonido se interrumpe, intente aumentar el búfer de 30 a 50 milisegundos.

Únete al mismo mundo, mantente a unos metros de distancia y espera a que Steam se conecte. Túrnense para hablar. Abrir el menú, escribir en el chat o cambiar a otra ventana detiene la transmisión.

## Llamadas y privacidad

**Llamamiento a todo el mundo** · Mantenga presionada la tecla de llamada para hablar con todos los usuarios de mod conectados durante hasta 10 segundos. Suelte para parar. Espere 60 segundos desde el inicio de la llamada antes de presionar nuevamente.

Las llamadas comparten tus coordenadas aproximadas en pasos de 8 metros incluso si tu posición está oculta en el mapa. Los paquetes de voz normales no contienen coordenadas. Silenciar el micrófono también bloquea las llamadas.

La voz se envía directamente entre jugadores a través de Steam. Los diagnósticos locales registran tiempos, niveles y distancias sin grabar audio. Mantenga su configuración privada porque contiene identificadores de Steam. Para deshabilitar el registro, configure:

```ini
[Diagnostics]
Enabled = false
```

## Servidor dedicado (opcional, experimental)

Instale el mismo paquete con BepInEx en el servidor para establecer reglas comunes. Inicie el servidor una vez, deténgalo, edite el archivo de configuración y reinícielo. `BepInEx/config/salty.proximitychat.cfg`

```ini
[Server]
MaxRadius = 240
AllowShout = true
```

`MaxRadius` fija un límite de 3 a 240 m para la conversación normal. `AllowShout = false` desactiva el envío y la recepción de llamamientos en los clientes compatibles.

Los clientes compatibles aplican estas reglas sin cambiar sus configuraciones guardadas. Los clientes antiguos o modificados pueden ignorarlos. Las reglas del servidor sólo se han probado con conexiones simuladas.

## Configuración y solución de problemas

Sal del juego antes de editar este archivo. Los siguientes valores son los valores predeterminados para los nuevos perfiles. `BepInEx/config/salty.proximitychat.cfg`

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

De forma predeterminada, la distancia no atenúa la voz en los primeros 3 m. Se usa el menor alcance entre ambos jugadores y el límite del servidor. La voz se apaga al llegar a ese límite.

La ganancia del micrófono es del 400% por defecto. La nivelación automática actúa antes de la codificación y también se aplica a las llamadas. El medidor y la calibración utilizan el nivel antes de la corrección automática.

El búfer de audio admite valores de 10 a 80 ms en pasos de 10 ms. El nuevo valor se aplica a las fuentes de voz nuevas. Una fuente de conversación normal caduca tras un segundo sin paquetes.

La piedra atenúa más la voz que la madera. Reduzca la atenuación por paredes para oír mejor. Al 0 %, no se comprueban obstáculos. Una barrera sólida oculta el marcador sobre el jugador que habla.

Los reflejos son más fuertes en interiores y bajo tierra. Establecer los reflejos en cero no desactiva el eco separado para las llamadas. Bajo el agua las altas frecuencias se atenúan.

La distancia se mide desde tu personaje. Si ambos lados suenan igual en la prueba estéreo, verifique si el audio mono está habilitado en su sistema o auriculares.

## Diagnóstico local

Prueba con dos jugadores usando la misma versión mod. Espere diez segundos, hable en voz baja y con normalidad, luego compare una puerta abierta y una puerta cerrada a la misma distancia. Anote el momento de cualquier interrupción.

Sal del juego normalmente y guarda la carpeta completa de la sesión de cada computadora. Se mantienen las últimas cinco sesiones. Busque los archivos de resumen y eventos en esta carpeta: `BepInEx/SaltyProximityVoiceChatLogs/` → `summary.txt`, `events-*.csv`

Si falta la carpeta, consulte el siguiente registro para detectar errores de carga. Este registro puede contener datos personales. `BepInEx/LogOutput.log`

Para comparar dos sesiones de la misma prueba, ejecute este comando en el directorio de origen con Python 3.9 o posterior. Reemplace los dos últimos argumentos con las carpetas de la sesión.

```sh
python3 analyze.py SESSION_A SESSION_B
```

Los números de paquetes se repiten cada 65536 fotogramas. Los espacios pueden deberse a filtrado o cambios de distancia. Steam informa el tiempo de ida y vuelta. Las mediciones finalizan en el mezclador Unity y no pueden determinar el retardo exacto entre el micrófono y los auriculares.

## Compilación desde el código fuente

En Linux, instale las siguientes herramientas y utilice los siguientes comandos. Establece las dos variables de entorno si tu juego y tu perfil usan rutas diferentes. Las pruebas utilizan datos simulados.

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

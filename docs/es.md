# SaltyProximityVoiceChat · Español

[Languages / Языки](./README.md) · [GitHub](https://github.com/Xeforo/salty-proximity-voice-chat) · AGPL-3.0-only

## Instalación

Instala el mod en la computadora de cada jugador. Usa la versión Steam de Valheim con el juego cruzado desactivado. Los jugadores sin el mod pueden unirse pero no pueden usar el chat de voz.

Cierra el juego. Instale BepInExPack Valheim y este mod con r2modman. Para la instalación manual, extraiga el siguiente archivo en la carpeta de su juego o perfil: `SaltyProximityVoiceChat.zip`

Al actualizar, elimine primero el complemento anterior. Mantenga su archivo de configuración: `BepInEx/config/salty.proximitychat.cfg`

**La interfaz sigue el idioma del juego. El micrófono está abierto de forma predeterminada. Todos los sonidos, incluido el ruido de fondo, se envían automáticamente a los oyentes cercanos en un radio de 60 metros.**

## Teclas predeterminadas

- **F8** — Configuraciones de voz
- **F9** — Silenciar micrófono
- **F10** — Silenciar a otros jugadores
- **V** — hablar
- **B** — Llamar a todos los jugadores (mantener presionado por hasta 10 segundos)

Presione la tecla actual en la pestaña de controles, luego presione una nueva tecla para cambiar el enlace. Guarde sus cambios con el botón en la parte inferior derecha.

## Modos de micrófono

- **Mantener pulsado** — Mantenga presionada la tecla mientras habla.
- **Alternar** — Presione una vez para hablar y nuevamente para detenerse.
- **Activación por voz** — Cuando los jugadores están cerca, solo se envían sonidos por encima del umbral.
- **Siempre encendido** — Todo el audio se envía mientras los oyentes están cerca.

Elija su dispositivo de entrada con las flechas. Pruebe su micrófono con auriculares y ajuste la ganancia. La prueba utiliza su micrófono incluso cuando está silenciado, pero el sonido permanece en su computadora.

El ajuste automático del volumen potencia el habla tranquila y limita los picos. Reduzca la ganancia si el ruido de fondo es demasiado alto.

**Establecer un umbral utilizando el ruido ambiental** · Para activación por voz, inicie la calibración y permanezca en silencio durante 2,5 segundos. Ajuste el umbral y el retraso después del discurso si es necesario.

## Sonido y reproductores

Se aplica el rango de voz más corto de los dos. Las voces se desvanecen con la distancia. Gire la cámara para cambiar la dirección de escucha. Las paredes, el agua y las habitaciones influyen en el sonido.

**Prueba estéreo con micrófono** · Utilice auriculares estéreo. Durante la prueba estéreo, hable continuamente. La dirección cambia cada dos segundos.

Aumente el volumen entrante hasta un 300% o ajuste cada reproductor por separado hasta un 200%. Si el sonido se interrumpe, intente aumentar el búfer de 30 a 50 milisegundos.

Únete al mismo mundo, mantente a unos metros de distancia y espera a que Steam se conecte. Túrnense para hablar. Abrir el menú, escribir en el chat o cambiar a otra ventana detiene la transmisión.

## Llamadas y privacidad

Mantenga presionada la tecla de llamada para hablar con todos los usuarios de mod conectados durante hasta 10 segundos. Suelte para parar. Espere 60 segundos desde el inicio de la llamada antes de presionar nuevamente.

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
MaxRadius = 60
AllowShout = true
```

El servidor puede limitar el alcance entre 3 y 60 metros. La siguiente configuración desactiva las llamadas para todos: `AllowShout = false`

Los clientes compatibles aplican estas reglas sin cambiar sus configuraciones guardadas. Los clientes antiguos o modificados pueden ignorarlos. Las reglas del servidor sólo se han probado con conexiones simuladas.

## Configuración y solución de problemas

Sal del juego antes de editar este archivo. Los siguientes valores son los valores predeterminados para los nuevos perfiles. `BepInEx/config/salty.proximitychat.cfg`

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

Los primeros tres metros están a todo volumen. Se aplica el rango más corto elegido por el jugador o el servidor. El sonido se desvanece hasta convertirse en silencio a esa distancia.

La ganancia del micrófono es del 400% por defecto. La nivelación automática actúa antes de la codificación y también se aplica a las llamadas. El medidor y la calibración utilizan el nivel antes de la corrección automática.

El búfer de sonido se puede configurar de 10 a 80 milisegundos en pasos de 10. Los cambios entran en vigor cuando comienza la siguiente fuente de audio después de una pausa de más de un segundo.

Los bloques de piedra son más sanos que la madera. Reduzca la amortiguación de las paredes para escuchar las voces con mayor claridad. En cero, la detección de obstáculos está desactivada. Una barrera sólida oculta el marcador sobre el altavoz.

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

## Construyendo desde la fuente

En Linux, instale las siguientes herramientas y utilice los siguientes comandos. Establece las dos variables de entorno si tu juego y tu perfil usan rutas diferentes. Las pruebas utilizan datos simulados.

.NET SDK 8 · Python 3.9+ · curl · unzip

`MANAGED` → `Valheim/valheim_Data/Managed` · `BEPINEX_CORE` → `BepInEx/core`

```sh
./build.sh
dotnet run --project tests/Smoke.csproj
```

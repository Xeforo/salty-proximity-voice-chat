# SaltyProximityVoiceChat · Français

[Languages / Языки](./README.md) · [GitHub](https://github.com/Xeforo/salty-proximity-voice-chat) · AGPL-3.0-only

## Installation

Installez le mod sur l'ordinateur de chaque joueur. Utilisez la version Steam de Valheim avec le jeu croisé désactivé. Les joueurs sans mod peuvent rejoindre mais ne peuvent pas utiliser le chat vocal.

Fermez le jeu. Installez BepInExPack Valheim et ce mod avec r2modman. Pour une installation manuelle, extrayez l'archive suivante dans votre dossier de jeu ou de profil : `SaltyProximityVoiceChat.zip`

Lors de la mise à niveau, supprimez d'abord l'ancien plugin. Conservez votre fichier de configuration : `BepInEx/config/salty.proximitychat.cfg`

**L'interface suit la langue du jeu. Le microphone est ouvert par défaut. Tous les sons, y compris le bruit de fond, sont automatiquement envoyés aux auditeurs proches dans un rayon de 60 mètres.**

## Touches par défaut

- **F8** — Paramètres vocaux
- **F9** — Couper le microphone
- **F10** — Couper le son des autres joueurs
- **V** — Parle
- **B** — Appelez tous les joueurs (maintenez jusqu'à 10 secondes)

Appuyez sur la touche actuelle dans l'onglet Contrôles, puis appuyez sur une nouvelle touche pour modifier la liaison. Enregistrez vos modifications avec le bouton en bas à droite.

## Modes du microphone

- **Maintenir** — Tenez la touche pendant que vous parlez.
- **Basculer** — Appuyez une fois pour parler et encore une fois pour arrêter.
- **Activation vocale** — Lorsque des joueurs sont à proximité, seuls les sons supérieurs au seuil sont envoyés.
- **Micro ouvert** — Tout l'audio est envoyé lorsque les auditeurs sont à proximité.

Choisissez votre périphérique d'entrée avec les flèches. Testez votre microphone avec des écouteurs et ajustez le gain. Le test utilise votre microphone même lorsqu'il est coupé, mais le son reste sur votre ordinateur.

Le réglage automatique du volume améliore les paroles silencieuses et limite les pics. Réduisez le gain si le bruit de fond est trop fort.

**Définir le seuil en utilisant le bruit de la pièce** · Pour l'activation vocale, démarrez l'étalonnage et restez silencieux pendant 2,5 secondes. Ajustez le seuil et le délai après la parole si nécessaire.

## Son et lecteurs

La plus courte des deux plages vocales s'applique. Les voix s'estompent avec la distance. Tournez la caméra pour changer la direction d'écoute. Les murs, l’eau et les pièces affectent le son.

**Test stéréo avec microphone** · Utilisez des écouteurs stéréo. Pendant le test stéréo, parlez continuellement. La direction change toutes les deux secondes.

Augmentez le volume entrant jusqu'à 300 % ou ajustez chaque lecteur séparément jusqu'à 200 %. Si le son est interrompu, essayez d'augmenter la mémoire tampon de 30 à 50 millisecondes.

Rejoignez le même monde, tenez-vous à quelques mètres les uns des autres et attendez que Steam se connecte. Parlez à tour de rôle. L'ouverture du menu, la saisie dans le chat ou le passage à une autre fenêtre arrêtent la transmission.

## Appels et confidentialité

Maintenez la touche d'appel enfoncée pour parler à tous les utilisateurs du mod connectés pendant 10 secondes maximum. Relâchez pour arrêter. Attendez 60 secondes après le début de l'appel avant d'appuyer à nouveau.

Les appels partagent vos coordonnées approximatives par pas de 8 mètres même si votre position est masquée sur la carte. Les paquets vocaux normaux ne contiennent aucune coordonnée. La désactivation du microphone bloque également les appels.

La voix est envoyée directement entre les joueurs via Steam. Les diagnostics locaux enregistrent les horaires, les niveaux et les distances sans enregistrer l'audio. Gardez votre configuration privée car elle contient des identifiants Steam. Pour désactiver la journalisation, définissez :

```ini
[Diagnostics]
Enabled = false
```

## Serveur dédié (facultatif, expérimental)

Installez le même package avec BepInEx sur le serveur pour définir des règles communes. Démarrez le serveur une fois, arrêtez-le, modifiez le fichier de configuration et redémarrez-le. `BepInEx/config/salty.proximitychat.cfg`

```ini
[Server]
MaxRadius = 60
AllowShout = true
```

Le serveur peut limiter la portée entre 3 et 60 mètres. Le paramètre suivant désactive les appels pour tout le monde : `AllowShout = false`

Les clients compatibles appliquent ces règles sans modifier leurs paramètres enregistrés. Les clients plus anciens ou modifiés peuvent les ignorer. Les règles du serveur ont uniquement été testées avec des connexions simulées.

## Configuration et dépannage

Quittez le jeu avant de modifier ce fichier. Les valeurs suivantes sont les valeurs par défaut pour les nouveaux profils. `BepInEx/config/salty.proximitychat.cfg`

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

Les trois premiers mètres sont à plein volume. La portée la plus courte choisie par le joueur ou le serveur s'applique. Le son devient silencieux à cette distance.

Le gain du microphone est de 400% par défaut. Le nivellement automatique agit avant l'encodage et s'applique également aux appels. Le compteur et l'étalonnage utilisent le niveau avant la correction automatique.

La mémoire tampon sonore peut être réglée entre 10 et 80 millisecondes par pas de 10. Les modifications prennent effet lorsque la source audio suivante démarre après une pause de plus d'une seconde.

La pierre bloque plus le son que le bois. Réduisez l’étouffement mural pour entendre les voix plus clairement. A zéro, la détection d'obstacles est désactivée. Une barrière solide cache le marqueur au-dessus du haut-parleur.

Les reflets sont plus forts à l’intérieur et sous terre. La définition des réflexions à zéro ne désactive pas l’écho séparé pour les appels. Sous l’eau, les hautes fréquences sont atténuées.

La distance est mesurée à partir de votre personnage. Si les deux côtés sonnent de la même manière lors du test stéréo, vérifiez si l'audio mono est activé sur votre système ou votre casque.

## Diagnostic local

Testez avec deux joueurs utilisant la même version du mod. Attendez dix secondes, parlez doucement et normalement, puis comparez une porte ouverte et une porte fermée à même distance. Notez l’heure de toute interruption.

Quittez le jeu normalement et enregistrez l'intégralité du dossier de session de chaque ordinateur. Les cinq dernières séances sont conservées. Recherchez les fichiers de résumé et d'événement dans ce dossier : `BepInEx/SaltyProximityVoiceChatLogs/` → `summary.txt`, `events-*.csv`

Si le dossier est manquant, vérifiez le journal suivant pour les erreurs de chargement. Ce journal peut contenir des données personnelles. `BepInEx/LogOutput.log`

Pour comparer deux sessions du même test, exécutez cette commande dans le répertoire source avec Python 3.9 ou version ultérieure. Remplacez les deux derniers arguments par les dossiers de session.

```sh
python3 analyze.py SESSION_A SESSION_B
```

Les numéros de paquets se répètent toutes les 65 536 images. Des écarts peuvent être causés par un filtrage ou des changements de distance. Steam rapporte le temps aller-retour. Les mesures se terminent au niveau du mélangeur Unity et ne peuvent pas déterminer le délai exact entre le microphone et le casque.

## Construire à partir de la source

Sous Linux, installez les outils suivants et utilisez les commandes ci-dessous. Définissez les deux variables d'environnement si votre jeu et votre profil utilisent des chemins différents. Les tests utilisent des données simulées.

.NET SDK 8 · Python 3.9+ · curl · unzip

`MANAGED` → `Valheim/valheim_Data/Managed` · `BEPINEX_CORE` → `BepInEx/core`

```sh
./build.sh
dotnet run --project tests/Smoke.csproj
```

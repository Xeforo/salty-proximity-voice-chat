# SaltyProximityVoiceChat · Français

[Languages / Языки](./README.md) · [GitHub](https://github.com/Xeforo/salty-proximity-voice-chat) · AGPL-3.0-only

## Installation

Installez le mod sur l'ordinateur de chaque joueur. Utilisez la version Steam de Valheim avec le jeu croisé désactivé. Les joueurs sans mod peuvent rejoindre mais ne peuvent pas utiliser le chat vocal.

Fermez le jeu. Installez BepInExPack Valheim et le mod dans r2modman. Pour importer un `*-Thunderstore.zip` local, utilisez **Settings → Import local mod**. Lancez le jeu avec **Start modded**. Pour une installation manuelle, installez d’abord BepInEx puis extrayez `SaltyProximityVoiceChat.zip` dans le dossier du jeu ou à la racine du profil.

Lors de la mise à niveau, supprimez d'abord l'ancien plugin. Conservez votre fichier de configuration : `BepInEx/config/salty.proximitychat.cfg`

**L'interface suit la langue du jeu. Le microphone est ouvert par défaut. Tous les sons, y compris le bruit de fond, sont automatiquement envoyés aux auditeurs proches dans un rayon de 120 mètres.**

## Touches par défaut

- **F8** — Paramètres vocaux
- **F9** — Couper le microphone
- **F10** — Couper le son des autres joueurs
- **V** — Parler
- **B** — Appel à tout le monde · Maintenez la touche jusqu’à 10 secondes.

En jeu, ouvrez le panneau avec F8. Dans « Contrôles → Raccourcis », cliquez sur la touche actuelle, puis appuyez sur la nouvelle. Choisissez « Enregistrer et fermer ».

## Modes du microphone

- **Maintenir pour parler** — Tenez la touche pendant que vous parlez.
- **Appuyer pour basculer** — Appuyez une fois pour parler et encore une fois pour arrêter.
- **Activation vocale** — S’il y a des auditeurs à portée, la transmission démarre dès que le seuil est atteint.
- **Micro ouvert** — Tout l'audio est envoyé lorsque les auditeurs sont à proximité.

**Micro → Entrée / Tests** · Choisissez votre périphérique d'entrée avec les flèches. Testez votre microphone avec des écouteurs et ajustez le gain. Le test utilise votre microphone même lorsqu'il est coupé, mais le son reste sur votre ordinateur.

Le réglage automatique du volume amplifie les voix faibles et limite les pics. Réduisez le gain si le bruit de fond est trop fort.

**F8 → Micro → Réduction du bruit** · Atténue les bruits constants, comme celui d’un ventilateur. Réglage par défaut : 60 %. Choisissez 0 % pour désactiver le filtre.

- **Thunderstore** · 5 ms · 0% → 0 ms
- **`SaltyProximityVoiceChat.zip`** · **RNNoise** ☑ 20 ms · ☐ 5 ms · 0% → 0 ms

**F8 → Spécial** · Isolation de la voix (expérimental). Lancez l’enregistrement et lisez à voix haute pendant 6 secondes au calme. Testez avant d’activer. **Enregistrer ma voix** → **Tester le micro** → **Ma voix uniquement**. Le profil reste sur cet ordinateur. Le filtre sollicite le processeur, ajoute de la latence et peut laisser passer d’autres voix. `BepInEx/SaltyVoicePrivate/` · **Supprimer le profil**.

- **Thunderstore** · `speaker-v1.bin` · Après la mise à jour depuis la version 0.9.x, enregistrez un nouvel échantillon. Le filtre ne sépare pas les voix qui se chevauchent.
- **`SaltyProximityVoiceChat.zip`** · `voice-v1.bin` · VoxLock + CAM++

**Ma voix uniquement** → **Réduction du bruit** · **Rigueur du contrôle**: 60%

**F8 → Taille du texte** · − / + · 90–120%

**Calibrer le seuil** · Pour l'activation vocale, démarrez l'étalonnage et restez silencieux pendant 2,5 secondes. Ajustez le seuil et le délai après la parole si nécessaire.

## Audio et joueurs

Avec la version 0.9.6 ou ultérieure sur les deux PC, vous pouvez parler aux joueurs près de votre tombe jusqu’à votre réapparition. Le micro ouvert reste actif. Appuyez sur F9 pour le couper.

La plus courte des deux portées vocales s'applique. Les voix s'estompent avec la distance. Tournez la caméra pour changer la direction d'écoute. Les murs, l’eau et les pièces affectent le son.

**Audio → Tests → Test stéréo avec microphone** · Utilisez des écouteurs stéréo. Pendant le test stéréo, parlez continuellement. La direction change toutes les deux secondes.

**Audio / Joueurs** · Augmentez le volume entrant jusqu'à 300 % ou ajustez chaque joueur séparément jusqu'à 200 %. Si le son est interrompu, essayez d'augmenter la mémoire tampon de 30 à 50 millisecondes.

Rejoignez le même monde, tenez-vous à quelques mètres les uns des autres et attendez que Steam se connecte. Parlez à tour de rôle. L'ouverture du menu, la saisie dans le chat ou le passage à une autre fenêtre arrêtent la transmission.

## Appels et confidentialité

**Appel à tout le monde** · Maintenez la touche d'appel enfoncée pour parler à tous les utilisateurs du mod connectés pendant 10 secondes maximum. Relâchez pour arrêter. Attendez 60 secondes après le début de l'appel avant d'appuyer à nouveau.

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
MaxRadius = 240
AllowShout = true
```

`MaxRadius` fixe la portée maximale des conversations ordinaires, de 3 à 240 m. `AllowShout = false` empêche les clients compatibles d’émettre et de recevoir les appels à tout le monde.

Les clients compatibles appliquent ces règles sans modifier leurs paramètres enregistrés. Les clients plus anciens ou modifiés peuvent les ignorer. Les règles du serveur ont uniquement été testées avec des connexions simulées.

## Configuration et dépannage

Quittez le jeu avant de modifier ce fichier. Les valeurs suivantes sont les valeurs par défaut pour les nouveaux profils. `BepInEx/config/salty.proximitychat.cfg`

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

Par défaut, la distance n’atténue pas la voix sur les 3 premiers mètres. La portée la plus courte des deux joueurs et de la limite du serveur s’applique. À cette distance, la voix devient inaudible.

Le gain du microphone est de 400% par défaut. Le nivellement automatique agit avant l'encodage et s'applique également aux appels. Le compteur et l'étalonnage utilisent le niveau avant la correction automatique.

Le tampon audio se règle de 10 à 80 ms par pas de 10 ms. La nouvelle valeur vaut pour les sources vocales créées ensuite. Une source de conversation ordinaire est supprimée après une seconde sans paquet.

La pierre atténue davantage la voix que le bois. Réduisez l’atténuation par les murs pour mieux comprendre vos interlocuteurs. À 0 %, les obstacles ne sont pas détectés. Un obstacle plein masque le repère au-dessus du joueur qui parle.

Les reflets sont plus forts à l’intérieur et sous terre. La définition des réflexions à zéro ne désactive pas l’écho séparé pour les appels. Sous l’eau, les hautes fréquences sont atténuées.

La distance est mesurée à partir de votre personnage. Si les deux côtés sonnent de la même manière lors du test stéréo, vérifiez si l'audio mono est activé sur votre système ou votre casque.

## Diagnostic local

Testez avec deux joueurs utilisant la même version du mod. Attendez dix secondes, parlez doucement et normalement, puis comparez une porte ouverte et une porte fermée à même distance. Notez l’heure de toute interruption.

Quittez le jeu normalement et enregistrez l'intégralité du dossier de session de chaque ordinateur. Les cinq dernières sessions sont conservées. Recherchez les fichiers de résumé et d'événement dans ce dossier : `BepInEx/SaltyProximityVoiceChatLogs/` → `summary.txt`, `events-*.csv`

Si le dossier est manquant, vérifiez le journal suivant pour les erreurs de chargement. Ce journal peut contenir des données personnelles. `BepInEx/LogOutput.log`

Pour comparer deux sessions du même test, exécutez cette commande dans le répertoire source avec Python 3.9 ou version ultérieure. Remplacez les deux derniers arguments par les dossiers de session.

```sh
python3 analyze.py SESSION_A SESSION_B
```

Les numéros de paquets se répètent toutes les 65 536 images. Des écarts peuvent être causés par un filtrage ou des changements de distance. Steam rapporte le temps aller-retour. Les mesures se terminent au niveau du mélangeur Unity et ne peuvent pas déterminer le délai exact entre le microphone et le casque.

## Compiler à partir du code source

Sous Linux, installez les outils suivants et utilisez les commandes ci-dessous. Définissez les deux variables d'environnement si votre jeu et votre profil utilisent des chemins différents. Les tests utilisent des données simulées.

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

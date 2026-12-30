# SaltyProximityVoiceChat · Polski

[Languages / Языки](./README.md) · [GitHub](https://github.com/Xeforo/salty-proximity-voice-chat) · AGPL-3.0-only

## Instalacja

Zainstaluj mod na komputerze każdego gracza. Użyj wersji Valheim na platformie Steam z wyłączoną grą krzyżową. Gracze bez moda mogą dołączyć, ale nie mogą korzystać z czatu głosowego.

Zamknij grę. Zainstaluj BepInExPack Valheim i mod w r2modman. Aby zaimportować lokalny `*-Thunderstore.zip`, użyj **Settings → Import local mod**. Uruchom grę przyciskiem **Start modded**. Przy instalacji ręcznej najpierw zainstaluj BepInEx, a następnie rozpakuj `SaltyProximityVoiceChat.zip` w głównym folderze gry lub profilu.

Podczas aktualizacji najpierw usuń starą wtyczkę. Zachowaj plik konfiguracyjny: `BepInEx/config/salty.proximitychat.cfg`

**Interfejs jest zgodny z językiem gry. Mikrofon jest domyślnie otwarty. Wszystkie dźwięki, w tym dźwięki tła, są automatycznie wysyłane do pobliskich słuchaczy w promieniu 120 metrów.**

## Domyślne klawisze

- **F8** — Ustawienia głosu
- **F9** — Wyciszenie mikrofonu
- **F10** — Wycisz innych graczy
- **V** — Rozmawiaj
- **B** — Zew na cały świat · Przytrzymaj klawisz do 10 sekund.

Naciśnij F8 w świecie gry. W sekcji „Sterowanie → Przypisanie klawiszy” kliknij aktualny klawisz i naciśnij nowy. Wybierz „Zapisz i zamknij”.

## Tryby mikrofonu

- **Przytrzymaj** — Przytrzymaj klawisz podczas mówienia.
- **Przełącz** — Naciśnij raz, aby mówić i ponownie, aby zatrzymać.
- **Aktywacja głosem** — Nadawanie rozpoczyna się po osiągnięciu progu, jeśli w zasięgu są słuchacze.
- **Zawsze włączone** — Cały dźwięk jest wysyłany, gdy słuchacze znajdują się w pobliżu.

**Mikrofon → Wejście / Testy** · Wybierz urządzenie wejściowe za pomocą strzałek. Przetestuj swój mikrofon za pomocą słuchawek i dostosuj wzmocnienie. W teście używany jest mikrofon nawet po wyciszeniu, ale dźwięk pozostaje na komputerze.

Automatyczna regulacja głośności wzmacnia cichą mowę i ogranicza szczyty. Zmniejsz wzmocnienie, jeśli szum tła jest zbyt głośny.

**F8 → Mikrofon → Redukcja szumów** · Tłumi stałe odgłosy tła, np. szum wentylatora. Domyślnie: 60%. Ustaw 0%, aby wyłączyć filtr.

- **Thunderstore** · 5 ms · 0% → 0 ms
- **`SaltyProximityVoiceChat.zip`** · **RNNoise** ☑ 20 ms · ☐ 5 ms · 0% → 0 ms

**F8 → Specjalne** · Izolacja głosu (eksperymentalna). Rozpocznij nagrywanie i czytaj na głos przez 6 sekund w ciszy. Przetestuj przed włączeniem. **Nagraj próbkę** → **Sprawdź mikrofon** → **Tylko mój głos**. Profil pozostaje na tym komputerze. Filtr obciąża procesor, dodaje opóźnienie i może przepuszczać inne głosy. `BepInEx/SaltyVoicePrivate/` · **Usuń profil**.

- **Thunderstore** · `speaker-v1.bin` · Po przejściu z wersji 0.9.x nagraj nową próbkę głosu. Filtr nie rozdziela głosów osób mówiących jednocześnie.
- **`SaltyProximityVoiceChat.zip`** · `voice-v1.bin` · VoxLock + CAM++

**Tylko mój głos** → **Redukcja szumów** · **Rygor weryfikacji**: 60%

**F8 → Rozmiar tekstu** · − / + · 90–120%

**Skalibruj próg** · Aby aktywować głos, rozpocznij kalibrację i zachowaj ciszę przez 2,5 sekundy. W razie potrzeby dostosuj próg i czas nadawania po wypowiedzi.

## Dźwięk i gracze

Jeśli oboje używacie wersji 0.9.6 lub nowszej, do odrodzenia możesz rozmawiać z graczami w pobliżu swojego grobu. Otwarty mikrofon pozostaje aktywny. Wycisz go klawiszem F9.

Obowiązuje krótszy z dwóch zakresów głosu. Głosy zanikają wraz z odległością. Obróć kamerę, aby zmienić kierunek słuchania. Ściany, woda i pomieszczenia wpływają na dźwięk.

**Dźwięk → Testy → Test stereo z mikrofonem** · Używaj słuchawek stereo. Podczas testu stereo mów ciągle. Kierunek zmienia się co dwie sekundy.

**Dźwięk / Gracze** · Zwiększ głośność przychodzącą do 300% lub dostosuj każdego odtwarzacza osobno do 200%. Jeśli dźwięk zaniknie, spróbuj zwiększyć bufor z 30 do 50 milisekund.

Dołącz do tego samego świata, stań kilka metrów od siebie i poczekaj, aż Steam się połączy. Mówicie na zmianę. Otwarcie menu, wpisanie na czacie lub przejście do innego okna powoduje zatrzymanie transmisji.

## Rozmowy i prywatność

**Zew na cały świat** · Przytrzymaj klawisz połączenia, aby porozmawiać ze wszystkimi podłączonymi użytkownikami modów przez maksymalnie 10 sekund. Zwolnij, aby zatrzymać. Poczekaj 60 sekund od rozpoczęcia połączenia przed ponownym naciśnięciem.

Połączenia udostępniają Twoje przybliżone współrzędne zaokrąglone do siatki co 8 metrów, nawet jeśli Twoja pozycja jest ukryta na mapie. Normalne pakiety mowy nie zawierają współrzędnych. Wyciszenie mikrofonu blokuje także połączenia.

Głos jest przesyłany bezpośrednio pomiędzy graczami za pośrednictwem Steam. Lokalna diagnostyka rejestruje czasy, poziomy i odległości bez nagrywania dźwięku. Zachowaj prywatność swojej konfiguracji, ponieważ zawiera identyfikatory Steam. Aby wyłączyć rejestrowanie, ustaw:

```ini
[Diagnostics]
Enabled = false
```

## Serwer dedykowany (opcjonalny, eksperymentalny)

Zainstaluj ten sam pakiet z BepInEx na serwerze, aby ustawić wspólne zasady. Uruchom serwer raz, zatrzymaj go, edytuj plik konfiguracyjny i zrestartuj go. `BepInEx/config/salty.proximitychat.cfg`

```ini
[Server]
MaxRadius = 240
AllowShout = true
```

`MaxRadius` wyznacza górny limit od 3 do 240 m dla zwykłej rozmowy. `AllowShout = false` wyłącza nadawanie i odbieranie zewów na zgodnych klientach.

Kompatybilni klienci stosują te reguły bez zmiany zapisanych ustawień. Starsi lub zmodyfikowani klienci mogą je zignorować. Reguły serwera zostały przetestowane wyłącznie z symulowanymi połączeniami.

## Konfiguracja i rozwiązywanie problemów

Wyjdź z gry przed edycją tego pliku. Poniższe wartości są wartościami domyślnymi dla nowych profili. `BepInEx/config/salty.proximitychat.cfg`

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

Domyślnie odległość nie tłumi głosu przez pierwsze 3 m. Obowiązuje najmniejszy zasięg z ustawień obu graczy i limitu serwera. Na tej granicy głos całkowicie cichnie.

Domyślnie wzmocnienie mikrofonu wynosi 400%. Automatyczne poziomowanie działa przed kodowaniem i dotyczy również połączeń. Miernik i kalibracja korzystają z poziomu sprzed automatycznej korekty.

Bufor dźwięku można ustawić od 10 do 80 ms co 10 ms. Zmiana dotyczy nowych źródeł głosu. Źródło zwykłej rozmowy jest usuwane po sekundzie bez pakietów.

Kamień tłumi głos mocniej niż drewno. Zmniejsz tłumienie ścian, aby lepiej rozumieć rozmówców. Przy 0% przeszkody nie są sprawdzane. Lita przeszkoda zasłania znacznik nad mówiącym graczem.

Odbicia są najsilniejsze w pomieszczeniach i pod ziemią. Ustawienie odbić na zero nie wyłącza oddzielnego echa dla połączeń. Pod wodą wysokie częstotliwości są tłumione.

Odległość mierzona jest od Twojej postaci. Jeśli w teście stereo obie strony brzmią tak samo, sprawdź, czy w systemie lub zestawie słuchawkowym włączono dźwięk mono.

## Diagnostyka lokalna

Przetestuj z dwoma graczami korzystającymi z tej samej wersji moda. Poczekaj dziesięć sekund, mów cicho i normalnie, a następnie porównaj otwarte drzwi i zamknięte drzwi w tej samej odległości. Zanotuj czas ewentualnych przerw.

Wyjdź z gry normalnie i zapisz cały folder sesji na każdym komputerze. Zachowanych zostanie pięć ostatnich sesji. Poszukaj plików podsumowań i zdarzeń w tym folderze: `BepInEx/SaltyProximityVoiceChatLogs/` → `summary.txt`, `events-*.csv`

Jeśli brakuje folderu, sprawdź poniższy dziennik pod kątem błędów ładowania. Ten dziennik może zawierać dane osobowe. `BepInEx/LogOutput.log`

Aby porównać dwie sesje z tego samego testu, uruchom to polecenie w katalogu źródłowym z Pythonem 3.9 lub nowszym. Zastąp dwa ostatnie argumenty folderami sesji.

```sh
python3 analyze.py SESSION_A SESSION_B
```

Numery pakietów powtarzają się co 65536 ramek. Luki mogą być spowodowane filtrowaniem lub zmianami odległości. Steam zgłasza czas podróży w obie strony. Pomiary kończą się na mikserze Unity i nie mogą określić dokładnego opóźnienia między mikrofonem a słuchawkami.

## Kompilacja z kodu źródłowego

W systemie Linux zainstaluj następujące narzędzia i użyj poniższych poleceń. Ustaw dwie zmienne środowiskowe, jeśli Twoja gra i profil korzystają z różnych ścieżek. W testach wykorzystywane są symulowane dane.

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

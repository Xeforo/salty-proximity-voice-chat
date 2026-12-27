# SaltyProximityVoiceChat · Polski

[Languages / Языки](./README.md) · [GitHub](https://github.com/Xeforo/salty-proximity-voice-chat) · AGPL-3.0-only

## Instalacja

Zainstaluj mod na komputerze każdego gracza. Użyj wersji Valheim na platformie Steam z wyłączoną grą krzyżową. Gracze bez moda mogą dołączyć, ale nie mogą korzystać z czatu głosowego.

Zamknij grę. Zainstaluj BepInExPack Valheim i ten mod za pomocą r2modman. W przypadku instalacji ręcznej wypakuj następujące archiwum do folderu z grą lub profilem: `SaltyProximityVoiceChat.zip`

Podczas aktualizacji najpierw usuń starą wtyczkę. Zachowaj plik konfiguracyjny: `BepInEx/config/salty.proximitychat.cfg`

**Interfejs jest zgodny z językiem gry. Mikrofon jest domyślnie otwarty. Wszystkie dźwięki, w tym dźwięki tła, są automatycznie wysyłane do pobliskich słuchaczy w promieniu 60 metrów.**

## Domyślne klucze

- **F8** — Ustawienia głosu
- **F9** — Wyciszenie mikrofonu
- **F10** — Wycisz innych graczy
- **V** — Rozmawiaj
- **B** — Zadzwoń do wszystkich graczy (przytrzymaj do 10 sekund)

Naciśnij bieżący klawisz na karcie sterowania, a następnie naciśnij nowy klawisz, aby zmienić powiązanie. Zapisz zmiany za pomocą przycisku w prawym dolnym rogu.

## Tryby mikrofonu

- **Przytrzymaj** — Przytrzymaj klawisz podczas mówienia.
- **Przełącz** — Naciśnij raz, aby mówić i ponownie, aby zatrzymać.
- **Aktywacja głosem** — Kiedy gracze znajdują się w pobliżu, wysyłane są tylko dźwięki powyżej progu.
- **Zawsze włączone** — Cały dźwięk jest wysyłany, gdy słuchacze znajdują się w pobliżu.

Wybierz urządzenie wejściowe za pomocą strzałek. Przetestuj swój mikrofon za pomocą słuchawek i dostosuj wzmocnienie. W teście używany jest mikrofon nawet po wyciszeniu, ale dźwięk pozostaje na komputerze.

Automatyczna regulacja głośności wzmacnia cichą mowę i ogranicza szczyty. Zmniejsz wzmocnienie, jeśli szum tła jest zbyt głośny.

**Ustaw próg na podstawie szumu pomieszczenia** · Aby aktywować głos, rozpocznij kalibrację i zachowaj ciszę przez 2,5 sekundy. W razie potrzeby dostosuj próg i opóźnienie po mowie.

## Dźwięk i gracze

Obowiązuje krótszy z dwóch zakresów głosu. Głosy zanikają wraz z odległością. Obróć kamerę, aby zmienić kierunek słuchania. Ściany, woda i pomieszczenia wpływają na dźwięk.

**Test stereo z mikrofonem** · Używaj słuchawek stereo. Podczas testu stereo mów ciągle. Kierunek zmienia się co dwie sekundy.

Zwiększ głośność przychodzącą do 300% lub dostosuj każdego odtwarzacza osobno do 200%. Jeśli dźwięk zaniknie, spróbuj zwiększyć bufor z 30 do 50 milisekund.

Dołącz do tego samego świata, stań kilka metrów od siebie i poczekaj, aż Steam się połączy. Mówicie na zmianę. Otwarcie menu, wpisanie na czacie lub przejście do innego okna powoduje zatrzymanie transmisji.

## Rozmowy i prywatność

Przytrzymaj klawisz połączenia, aby porozmawiać ze wszystkimi podłączonymi użytkownikami modów przez maksymalnie 10 sekund. Zwolnij, aby zatrzymać. Poczekaj 60 sekund od rozpoczęcia połączenia przed ponownym naciśnięciem.

Połączenia udostępniają Twoje przybliżone współrzędne z dokładnością do 8 metrów, nawet jeśli Twoja pozycja jest ukryta na mapie. Normalne pakiety mowy nie zawierają współrzędnych. Wyciszenie mikrofonu blokuje także połączenia.

Głos jest przesyłany bezpośrednio pomiędzy graczami za pośrednictwem Steam. Lokalna diagnostyka rejestruje czasy, poziomy i odległości bez nagrywania dźwięku. Zachowaj prywatność swojej konfiguracji, ponieważ zawiera identyfikatory Steam. Aby wyłączyć rejestrowanie, ustaw:

```ini
[Diagnostics]
Enabled = false
```

## Serwer dedykowany (opcjonalny, eksperymentalny)

Zainstaluj ten sam pakiet z BepInEx na serwerze, aby ustawić wspólne zasady. Uruchom serwer raz, zatrzymaj go, edytuj plik konfiguracyjny i zrestartuj go. `BepInEx/config/salty.proximitychat.cfg`

```ini
[Server]
MaxRadius = 60
AllowShout = true
```

Serwer może ograniczyć zasięg do od 3 do 60 metrów. Poniższe ustawienie wyłącza połączenia dla wszystkich: `AllowShout = false`

Kompatybilni klienci stosują te reguły bez zmiany zapisanych ustawień. Starsi lub zmodyfikowani klienci mogą je zignorować. Reguły serwera zostały przetestowane wyłącznie z symulowanymi połączeniami.

## Konfiguracja i rozwiązywanie problemów

Wyjdź z gry przed edycją tego pliku. Poniższe wartości są wartościami domyślnymi dla nowych profili. `BepInEx/config/salty.proximitychat.cfg`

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

Pierwsze trzy metry mają pełną głośność. Obowiązuje krótszy zasięg wybrany przez gracza lub serwer. Z tej odległości dźwięk cichnie.

Domyślnie wzmocnienie mikrofonu wynosi 400%. Automatyczne poziomowanie działa przed kodowaniem i dotyczy również połączeń. Miernik i kalibracja korzystają z poziomu sprzed automatycznej korekty.

Bufor dźwięku można ustawić w zakresie od 10 do 80 milisekund w krokach co 10. Zmiany zaczną obowiązywać, gdy po przerwie trwającej dłużej niż jedną sekundę uruchomi się następne źródło dźwięku.

Kamień blokuje więcej dźwięków niż drewno. Zmniejsz tłumienie ścian, aby wyraźniej słyszeć głosy. Przy zera wykrywanie przeszkód jest wyłączone. Solidna bariera ukrywa znacznik nad głośnikiem.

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

## Budowanie ze źródła

W systemie Linux zainstaluj następujące narzędzia i użyj poniższych poleceń. Ustaw dwie zmienne środowiskowe, jeśli Twoja gra i profil korzystają z różnych ścieżek. W testach wykorzystywane są symulowane dane.

.NET SDK 8 · Python 3.9+ · curl · unzip

`MANAGED` → `Valheim/valheim_Data/Managed` · `BEPINEX_CORE` → `BepInEx/core`

```sh
./build.sh
dotnet run --project tests/Smoke.csproj
```

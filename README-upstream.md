# Path of Exile 2 po polsku / in Polish

**[Polski](#polski) · [English](#english)**

## Polski

Polski tekst w Path of Exile 2 (tłumaczenie maszynowe z poprawkami). Aktualne wydanie: wersja gry **1.0.0** (Steam build 27491293).

### Instalacja
1. Zamknij Path of Exile 2.
2. Pobierz `PoE2-Polish-DropIn.zip` z [Releases](https://github.com/Ancez/poe2-polish-patch/releases) i rozpakuj całe archiwum.
3. Kliknij dwukrotnie `Install.bat`. Sam znajdzie grę, zrobi kopię zapasową i zainstaluje łatkę. Jeśli twoja wersja gry nie pasuje do łatki, niczego nie zmieni.
4. Uruchom grę → **Opcje** (Options) → **Język** (Language) → **English**. Gra pokazuje teraz polski tekst.

Nazwy przedmiotów zostają po angielsku, żeby mieściły się w opisach i zgadzały ze stroną handlu.

### Cofnięcie
Kliknij dwukrotnie `Uninstall.bat`. Albo w Steam: prawy przycisk na Path of Exile 2 → **Właściwości** → **Zainstalowane pliki** → **Sprawdź spójność plików gry** (Verify integrity of game files).

### Po aktualizacji gry
Steam zwykle sam przywraca oryginalny plik, więc gra wraca do angielskiego. Pobierz wydanie dla nowej wersji gry (wersja jest w tytule wydania); `Install.bat` nie zainstaluje starego.

### Filtr przedmiotów
1. Przeciągnij swój plik `.filter` na `LootFilter\Translate-Filter.bat` (jest w archiwum).
2. Skopiuj utworzony plik `.pl.filter` do `Documents\My Games\Path of Exile 2`.
3. Wybierz go w grze: **Opcje** (Options) → **Interfejs** (UI) → **Filtr przedmiotów** (Item Filter).

### Uwaga
Projekt nieoficjalny, niezwiązany z Grinding Gear Games. Zmiana plików gry narusza ich Warunki korzystania z usług. Używasz na własne ryzyko.

## English

Puts Polish text in Path of Exile 2 (machine translated, then corrected). Current release: game version **1.0.0** (Steam build 27491293).

### Install
1. Close Path of Exile 2.
2. Download `PoE2-Polish-DropIn.zip` from [Releases](https://github.com/Ancez/poe2-polish-patch/releases) and unzip all of it.
3. Double-click `Install.bat`. It finds the game, backs up your original file and installs the patch. If your game version doesn't match the patch, it changes nothing.
4. Start the game → **Options** → **Language** → **English**. It now shows Polish.

Item names stay English so they fit the tooltips and match the trade site.

### Undo
Double-click `Uninstall.bat`. Or in Steam: right-click Path of Exile 2 → **Properties** → **Installed Files** → **Verify integrity of game files**.

### After a game update
Steam usually puts the original file back itself, so the game goes back to English. Get the release made for the new version (the version is in the release title); `Install.bat` won't install an old one.

### Loot filter
1. Drag your `.filter` file onto `LootFilter\Translate-Filter.bat` (in the zip).
2. Copy the `.pl.filter` it creates into `Documents\My Games\Path of Exile 2`.
3. Pick it in **Options** → **UI** → **Item Filter**.

### Warning
Unofficial, not made by Grinding Gear Games. Changing game files is against their Terms of Service. Use at your own risk.

## Budowanie samemu / Build it yourself
Wymaga / Needs: Node.js 20+, .NET SDK 8+, PowerShell 7, `oo2core_9_win64.dll` (z dowolnej gry na Unreal Engine / from any Unreal Engine game).
```powershell
git clone https://github.com/Ancez/poe2-polish-patch.git
cd poe2-polish-patch
git clone https://github.com/aianlinb/LibGGPK3.git
npm install
pwsh -File .\rebuild.ps1 -Oo2core 'C:\path\to\oo2core_9_win64.dll'
```
Tłumaczy nowy tekst i nakłada łatkę na twoją grę. Uruchom ponownie po każdej aktualizacji gry.
Translates new text and patches your game. Run it again after every game update.

Code: [MIT](LICENSE). Uses [LibGGPK3](https://github.com/aianlinb/LibGGPK3), [pathofexile-dat](https://github.com/SnosMe/poe-dat-viewer) and [dat-schema](https://github.com/poe-tool-dev/dat-schema). Based on [rocky6777/poe2-polish-patch](https://github.com/rocky6777/poe2-polish-patch).

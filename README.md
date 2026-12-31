# Path of Exile 2 po polsku

Nieoficjalne spolszczenie Path of Exile 2 dla wersji gry **1.0.1.2.2** i **1.0.1.2.3** (ta sama paczka pasuje do obu). Działa z klientem ze strony GGG (`Content.ggpk`) i ze Steamem.

**[Pobierz najnowszą wersję](../../releases/latest)** (`PoE2-po-polsku.zip`)

> [!WARNING]
> Zmiana plików gry łamie regulamin Grinding Gear Games i **może skończyć się banem**. Używasz na własne ryzyko.
>
> Instalacja i cofanie są sprawdzone na danych tej wersji gry, ale spolszczenie nie było jeszcze testowane podczas grania. Jeśli gra się wywala, użyj `Odinstaluj.bat` i zgłoś to w [Issues](../../issues).

## Instalacja

1. Zaktualizuj grę, a potem zamknij ją razem z launcherem.
2. Pobierz `PoE2-po-polsku.zip` i **wypakuj cały** do zwykłego folderu, np. na pulpit.
3. Kliknij dwukrotnie `Instaluj.bat`. Sam znajdzie grę i zrobi kopię zapasową. Nie zamykaj okna, dopóki nie skończy.
4. W grze wybierz **Options → Language → English**. Pod angielskim jest teraz polski.

Nie trzeba instalować .NET ani niczego innego.

- **Nie znalazł gry?** Przeciągnij `Content.ggpk` (na Steamie: folder gry) na `Instaluj.bat`.
- **Brak uprawnień?** Kliknij `Instaluj.bat` prawym przyciskiem i wybierz „Uruchom jako administrator”.
- **Windows ostrzega przed plikiem?** Program nie jest podpisany cyfrowo. Kod jest w tym repo i możesz zbudować go samodzielnie.

## Cofnięcie

Zamknij grę i kliknij `Odinstaluj.bat` w tym samym folderze. Nie usuwaj folderu `backup`, bo jest w nim oryginalny plik gry. Na Steamie możesz też użyć opcji „Sprawdź spójność plików gry”.

## Nie wiesz, co zrobić? Kliknij `Sprawdz.bat`

`Sprawdz.bat` tylko czyta pliki gry i niczego nie zmienia. Mówi, czy paczka pasuje do Twojej gry i czy spolszczenie jest wgrane. Użyj go po każdej aktualizacji gry albo gdy polski nagle zniknie.

1. Zaktualizuj grę, a potem zamknij ją razem z launcherem.
2. Kliknij dwukrotnie `Sprawdz.bat` w folderze z **najnowszą** paczką.
3. Znajdź swój komunikat w tabeli:

| Komunikat | Co to znaczy | Co zrobić |
|---|---|---|
| **Spolszczenie jest zainstalowane.** | Wszystko jest wgrane. | Nic. Jeśli w grze dalej jest angielski, ustaw Options → Language → English. |
| **Gra jest oryginalna i pasuje do tej paczki.** | Spolszczenia nie ma, np. cofnęła je aktualizacja. | Kliknij `Instaluj.bat`. |
| **Gra ma inną wersję niż ta paczka.** | Masz wgraną starszą wersję spolszczenia albo gra dostała nowe dane. | Jeśli masz folder starej paczki, kliknij w nim `Odinstaluj.bat`, a potem `Instaluj.bat` w nowym. Jeśli to nie pomoże, poczekaj na nowe wydanie. |
| **Nie znalazłem Path of Exile 2.** | Gra jest w nietypowym folderze. | Przeciągnij `Content.ggpk` (na Steamie: folder gry) na `Sprawdz.bat`. Tak samo zrób potem z `Instaluj.bat`. |
| **Pliki gry są zajęte.** | Gra albo launcher dalej działa. | Zamknij je i spróbuj ponownie. |

Dalej nie działa? Zrób zrzut okna ze `Sprawdz.bat` i wrzuć go do [Issues](../../issues).

## Nowa wersja spolszczenia

Najpierw kliknij `Odinstaluj.bat` w **starym** folderze, a potem `Instaluj.bat` w nowym. Dlatego nie usuwaj starego folderu, dopóki go nie odinstalujesz.

## Po aktualizacji gry

Nie każda aktualizacja psuje spolszczenie. Jeśli zmienił się tylko program gry, jak w 1.0.1.2.3, paczka dalej pasuje. Jeśli zmieniły się dane, instalator to wykryje i niczego nie ruszy. Trzeba wtedy poczekać na nowe wydanie albo zbudować je samodzielnie. Co masz u siebie, powie `Sprawdz.bat`.

## Co jest przetłumaczone

- Interfejs, umiejętności, statystyki, questy i dialogi, razem ok. 153 tysiące tekstów.
- Większość tłumaczeń pochodzi z projektów rocky6777 i Anceza. Teksty, których brakowało, przetłumaczył automat Google, a część z nich poprawiono ręcznie. Nowe dialogi i opisy ze sklepu mogą brzmieć drętwo.
- Po angielsku zostają nazwy przedmiotów (mieszczą się w ramkach i zgadzają z rynkiem), klasy przedmiotów (wymagają ich filtry łupów) oraz wiadomości handlowe do innych graczy.

Złe tłumaczenie? Zgłoś je w [Issues](../../issues) albo popraw w [`src/fixes.pl.json`](src/fixes.pl.json). Terminy są w [słowniczku](src/glossary.pl.md).

## Jak to działa

1. `GgpkTool` wyciąga z gry tabele z tekstem. Gra jest otwarta tylko do odczytu.
2. `src/build.mjs` podmienia angielskie teksty na polskie i pomija nazwy techniczne, których potrzebuje silnik gry.
3. Wynik trafia do osobnej paczki danych i nowego indeksu.
4. Instalator dodaje paczkę danych, podmienia indeks i sprawdza zapis. Jeśli coś się nie zgadza, przywraca oryginał.

### Budowanie

Potrzebne: Windows z Git Bash, Node.js 20+, .NET SDK 8+ i własna kopia biblioteki Oodle (`oo2core`). Biblioteka jest zamknięta licencyjnie, więc nie ma jej w repo.

```bash
./build-package.sh "D:/Gry/Path of Exile 2/Content.ggpk" "1.0.1.2.2" "C:/sciezka/oo2core.dll"
```

## Creditsy

Ten projekt stoi na cudzej pracy:

- **[rocky6777/poe2-polish-patch](https://github.com/rocky6777/poe2-polish-patch)** (MIT): oryginalne spolszczenie, narzędzia do podmiany tekstów i [baza tłumaczeń](https://github.com/rocky6777/poe2-polish-translations).
- **[Ancez/poe2-polish-patch](https://github.com/Ancez/poe2-polish-patch)** (MIT): wersja pod PoE2 1.0.0, naprawa crasha przy walce, słowniczek i ok. 43 tysiące poprawek. To repo jest zbudowane bezpośrednio na tym kodzie, z zachowaną historią commitów.
- **[LibGGPK3](https://github.com/aianlinb/LibGGPK3)** od aianlinb (AGPL-3.0): odczyt i zapis `Content.ggpk` oraz paczek gry.
- **[pathofexile-dat](https://github.com/SnosMe/poe-dat-viewer)** od SnosMe (MIT): odczyt tabel gry.
- **[dat-schema](https://github.com/poe-tool-dev/dat-schema)** od poe-tool-dev (MIT): opis budowy tabel.
- **Tłumacz Google**: tłumaczenie maszynowe.
- **[Claude Code](https://claude.com/claude-code)**: pomoc przy kodzie i poprawkach tłumaczeń.

Co doszło tutaj: obsługa klienta ze strony GGG, przenośny instalator dla obu wersji gry, dane pod 1.0.1.2.2 i dodatkowe poprawki tłumaczeń. Wcześniejszy opis projektu jest w [README-upstream.md](README-upstream.md).

## Licencja

Kod z poe2-polish-patch jest na licencji [MIT](LICENSE). `GgpkTool` korzysta z LibGGPK3, więc jest na [AGPL-3.0](GgpkTool/LICENSE). Licencje nie obejmują danych gry ani tekstów z niej pochodzących (© Grinding Gear Games).

Projekt fanowski, niezwiązany z Grinding Gear Games i przez nich niewspierany.

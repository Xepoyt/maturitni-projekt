# Online 2D hra s prvky cestování časem

[![Unity Version](https://img.shields.io/badge/Unity-6.0+-blue.svg?style=for-the-badge&logo=unity)](https://unity.com/)
[![Language](https://img.shields.io/badge/Language-C%23-green.svg?style=for-the-badge&logo=c-sharp)](https://learn.microsoft.com/en-us/dotnet/csharp/)
[![Platform](https://img.shields.io/badge/Platform-Windows-lightgrey.svg?style=for-the-badge&logo=windows)](https://microsoft.com)
[![School Project](https://img.shields.io/badge/Maturitní%20Projekt-2024%2F2025-orange.svg?style=for-the-badge)](https://www.spseplzen.cz/)

Dlouhodobá maturitní práce s obhajobou na **VOŠ a SPŠE Plzeň** (Koterovská 85). Projekt představuje interaktivní 2D sandbox simulaci zaměřenou na teorii chaosu (efekt motýlích křídel) a evoluci ekosystému napříč čtyřmi historickými epochami.

---

## Anotace

Hlavním cílem této 2D hry je poskytnout hráči otevřené a kreativní prostředí (sandbox), ve kterém může budovat a ovlivňovat vývoj vlastního světa napříč čtyřmi historickými obdobími – **od pravěku až po současnost**. 

Hra se ovládá výhradně pomocí myši a nabízí intuitivní rozhraní s inventářem obsahujícím přírodní a civilizační prvky, které lze libovolně umisťovat do herního pole. Klíčovým prvkem je **interaktivní časová osa (time-travel slider)**, díky které hráč může měnit minulost a tím přímo ovlivňovat budoucí vývoj světa (akce v minulosti se propisují do budoucnosti). Hra obsahuje sadu 13 úkolů, které hráče provádějí herními mechanikami. Po jejich splnění hra přechází do čistě kreativního sandbox módu, kde je hlavním smyslem zkoumání možností a dopadů vlastních rozhodnutí v čase.

---

## Použité technologie (Tech Stack)

*   **Herní engine:** Unity (C#)
*   **Grafika a pixel-art:** Aseprite
*   **Audio a SFX:** Audacity + zvuky z platformy [freesound.org](https://freesound.org)
*   **Vývojové prostředí (IDE):** Visual Studio Code (s frameworkem .NET a GitHub Copilot)
*   **Správa verzí:** Git & GitLab
*   **Ukládání dat:** JSON-based lokální databáze (žebříček hráčů)

---

## Klíčové herní mechaniky

### 1. Cestování časem a "Efekt motýlích křídel"
Hra implementuje čtyři časové epochy:
1.  **Pravěk** (Prehistory)
2.  **Středověk** (Middle Ages)
3.  **Století páry** (Steam Age)
4.  **Současnost** (Present Day)

**Základní pravidlo kauzality:**  
> *Cokoliv uděláte v minulosti, ovlivní budoucnost. Nic, co uděláte v budoucnosti, však neovlivní minulost.*

Při cestování do budoucnosti se stav aktuální scény zkopíruje do následujících epoch a dojde k simulaci evolučních procesů (množení, mutace, vymírání). Pokud se vrátíte do minulosti a provedete změnu (např. zbouráte dům nebo vyhubíte druh), tato změna se dominovým efektem přepíše do všech následujících epoch po opětovném posunu času vpřed.

### 2. Simulace ekosystému a evoluce
Zvířata a rostliny reagují na prostředí a interagují mezi sebou:
*   **Množení a vymírání:** Pokud v dané epochě existují alespoň dva jedinci stejného druhu, mají při skoku do budoucnosti šanci na reprodukci (30% šance na 3 potomky, 35% na 2 potomky, 20% na 1 potomka, 15% na vymření). Pokud je ve scéně pouze jeden osamocený jedinec svého druhu, v dalším období vymře.
*   **Mezidruhové křížení:** Např. u dobytka (tur a ovce) je rozdíl čistě vizuální – dokáží se množit i napříč těmito variantami.

### 3. Interaktivní inventář

| Položka | Popis a interakce |
| :--- | :--- |
| **Země (Hlína)** | Základní stavební blok pro úpravu terénu, stavbu zdí, podlah a ohraničení jezer. Může se stát domovem pro krtky. |
| **Voda** | Vyžaduje vytvořenou nádobu ze země. Umožňuje život rybám a růst chaluh. |
| **Semínko** | Zasazené na suchu vyroste v **strom** (pokud má dost místa). Zaseté hluboko pod vodou vyroste v **chaluhu**. |
| **Vajíčko** | Má 4 různé stavy podle místa položení: <br>• Na zemi -> vylíhne se dobytek (kráva/ovce)<br>• Pod zemí (v hlíně) -> vylíhne se krtek<br>• Ve vodě -> vylíhne se ryba<br>• V koruně stromu -> vylíhne se pták |
| **Člověk** | Vyvíjí se v závislosti na epoše a délce trvání lidstva. Postupně získává nové schopnosti (sázení stromů, stavění domů, výroba aut v moderní době). |
| **Guma** | Umožňuje kliknutím smazat jakýkoliv herní objekt (hlinu, vodu, lidi, zvířata). |

---

## Ovládání hry

*   **Pohyb kamery:** Přiblížením kurzoru myši k levému či pravému okraji obrazovky se kamera plynule posouvá (rychlost je určena kvadratickou funkcí podle vzdálenosti od okraje).
*   **Interakce s objekty:** Mnoho živých i neživých objektů lze chytit levým tlačítkem myši a libovolně přetahovat (**Drag & Drop**).
*   **Pokládání z inventáře:** Výběr položky kliknutím v pravém horním rohu UI, následné umísťování klikáním nebo držením levého tlačítka myši do herního světa.
*   **Změna epochy:** Pomocí posuvníku (slideru) a potvrzovacího tlačítka v pravém dolním rohu.

---

## Seznam úkolů (Quest System)

Hra obsahuje 13 navazujících úkolů, které hráče provádějí možnostmi sandboxu. Splněné úkoly a čas se zaznamenávají do lokálního JSON žebříčku.

1.  **Vyberte hlínu z inventáře**
2.  **Položte hlínu do herního pole**
3.  **Položte vejce do herního pole**
4.  **Zasaďte semínko do hlíny a vypěstujte strom**
5.  **Vylíhněte ptáka z vejce na stromě**
6.  **Vytvořte hejno ryb**
7.  **Vypěstujte chaluhu**
8.  **Vygumujte 5 objektů**
9.  **Rozšiřte populaci dobytku pomocí posouvání času**
10. **Vytvořte 2. generaci lidí**
11. **Nechte lidi zasadit 10 stromů**
12. **Nechte lidi postavit 5 domů**
13. **Nechte lidi sestrojit 3 auta**

---

## Struktura projektu (Assets)

Pro přehlednost je projekt strukturován do následujících složek:

*   `Animations/` – Obsahuje `.anim` soubory a `.controller` (animátory) pro všechny živočichy a lidi.
*   `Images/` – Podadresáře `Inventar/`, `Objekty/` a `Pozadi/` (obsahuje 5 vrstev pro parallax efekt). Zdrojové soubory `.ase` (Aseprite) a vyexportované `.png`.
*   `Materials/` – Materiály pro vykreslování vody a shaderů (blur efekt).
*   `Prefabs/` – Šablony herních objektů (auto, dům, hlína, strom, zvířata, vajíčka atd.) používané skripty pro dynamický spawning.
*   `Scenes/` – Obsahuje 3 scény: hlavní herní scéna (`HlavniScena`), scéna menu (`Menu`) a scéna žebříčku (`Leaderboard`).
*   `Scripts/` – Všechny C# skripty zajišťující herní logiku (podrobnosti níže).
*   `Sounds/` – Zvukové soubory a hudební doprovod (formáty `.mp3` / `.wav`).
*   `StreamingAssets/` – Obsahuje soubor `leaderboard.json` sloužící jako lokální databáze výsledků hráčů.

---

## Technická dokumentace & Architektura kódu

### Významné třídy a skripty

#### `CestovaniCasem.cs`
Srdce časové mechaniky. Zajišťuje mazání a opětovné generování herních stavů při skocích v čase. Při postupu vpřed spouští evoluční algoritmus (metoda `Prepnuti(int i)`), který na základě pravděpodobnosti rozhoduje o přežití a rozmnožení entit.

#### `NPCParentClass.cs` (Abstraktní třída)
Základní stavební kámen pro všechna NPC (krtci, ryby, ptáci, lidé, suchozemci). Definuje základní chování jako:
*   Výběr cíle (`VybratCil()`) a pohyb k němu.
*   Zrcadlové otáčení spritu podle směru chůze (`Otaceni()`).
*   Detekce nebezpečí a kontrola přežití (`KontrolaZdaNazivu()`).
*   Přehrávání specifických zvuků s náhodným timeoutem.

#### `EvoluceCloveka.cs`
Řídí chování člověka v závislosti na stupni evoluce lidstva (`vyvojCloveka`). 
*   **Evoluce > 0:** Člověk získává schopnost sázet semínka stromů (`SazeniSeminka()`).
*   **Evoluce > 1:** Člověk dokáže stavět domy (`StaveniDomu()`).
*   **Evoluce > 2 (Současnost):** Člověk dokáže sestrojit auto (`VytvareniAuta()`).

#### `Pokladani.cs`
Zprostředkovává pokládání objektů z inventáře na základě kliknutí myši. Detekuje kolize s ostatními objekty a zabraňuje neplatnému umístění (např. položení bloku hlíny na jinou entitu). Spouští příslušné zvukové efekty při úspěšném položení či smazání.

#### `PosouvaniKamery.cs`
Zajišťuje plynulý posun kamery. Výpočet rychlosti posunu využívá kvadratickou funkci, což zaručuje, že čím blíže okraji obrazovky kurzor je, tím rychleji se kamera pohybuje. Zároveň synchronizuje pohyb sekundární kamery pro vodní efekty (`effectCamera`).

---

## Instalace a spuštění

1. Klonujte tento repozitář:
   ```bash
   git clone https://github.com/vasi-autori/maturitni-projekt-time-travel.git
   ```
2. Přepněte se do větve `build` pro spuštění hotové sestavené verze:
   ```bash
   git checkout build
   ```
3. Spusťte soubor **`MaturitniPrace.exe`**.
4. Pokud chcete projekt upravovat nebo studovat v editoru Unity:
   * Otevřete **Unity Hub**.
   * Přidejte projekt ze složky, do které jste naklonovali větev `main` (případně `master`).
   * Doporučená verze Unity je **6000.x** nebo novější.

---

## Autoři & Poděkování

Projekt vznikl pod vedením **Jakuba Svítka** jako dlouhodobá maturitní práce.

*   **Adam Herout** (4.F) – Front-end programování, pixel-art textury, návrh herních scén, UI design, animace a práce s herními objekty v Unity.
*   **Tomáš Martínek** (4.F) – Back-end programování, technická dokumentace, sound design a střih audia, návrh mechanik evoluce lidí, propojení scén a implementace žebříčku (JSON backend).

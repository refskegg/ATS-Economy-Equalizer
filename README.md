# ATS Economy Equalizer (ATSEE)

> 🇪🇺 **Looking for Euro Truck Simulator 2? / Du suchst die Euro Truck Simulator 2 Version?**  
> Check out **[ETS2 Economy Equalizer (ETS2EE)](https://github.com/refskegg/ETS2-Economy-Equalizer)**!

🌍 **[🇬🇧 English](#-english-version)** | **[🇩🇪 Deutsch](#-deutsche-version)**

---

## 🇬🇧 English Version

A lightweight, powerful open-source tool for **American Truck Simulator** to customize the entire in-game economy, ferry/train tariffs, and Road Trip courier settings without manually editing text files — or **import, upgrade, and expand existing economy `.scs` mods** — and export your setup directly as a single, conflict-free `.scs` mod with one click.

> ### 🎮 Compatibility & Game Versions
> - **Main Version (`ATSEE_v1.1.0.exe`):** Single standalone executable built for **American Truck Simulator 1.62 and newer** (also compatible with older ATS versions when Road Trip settings remain at Vanilla defaults).
> - **Version-Unlocked Export:** Generated mods no longer lock `manifest.sii` to a rigid `compatible_versions` string, keeping your economy setup active across future game updates.

---

### 🚚 Key Features (Version 1.1.0)

- **Import, Upgrade & Expand Any Existing Economy Mod:** Already using a realism or hardcore economy mod you love, but wish you could tweak a few numbers or add missing features? Load any existing `.scs` or `.zip` economy mod directly into the tool to fine-tune individual values, add custom ferry tariffs or 1.62+ Road Trip DLC settings, and re-export it as a clean, version-unlocked mod — no manual `.sii` editing required.
- **Universal Ferry & Train Manager (Vanilla, DLCs & Map Mods):**
  - Built-in **ZIP & SCS HashFS v1/v2** reader directly scans Vanilla, DLC (e.g., *Washington*, *Texas*, *Louisiana*), and map-mod ferry/train connections (such as *ProMods Canada*, *Reforma*, *Coast to Coast*, *Alaska – North to the Future*, etc.) in memory without external tools (`scs_extractor` is not required).
  - Adjust global price & crossing time multipliers (`-90%` to `+200%`), override individual routes in USD (`$`), or apply quick presets including the two-tier **Real Freight Prices (HGV)** commercial Class-8 tariff model (while preserving free `$0` crossings like Galveston–Bolivar).
  - Includes **Scan Badge Transparency** listing all skipped/encrypted archives along with their skip reason.
- **All 9 Economy & DLC Areas in One Place:**
  1. 🏦 **Bank & Loans (`bank_data.sii`):** Loan amounts, interest rates, individual durations (4, 6, 8, 10 weeks), overdraft grace periods, and warning emails.
  2. 💥 **Damage & Wear (`damage_data.sii`):** Collision multipliers, component damage distribution, and ongoing wear (both fixable & permanent unfixable wear) on long hauls.
  3. 📈 **Economy & Cargo (`economy_data.sii`):** Player revenue coefficients (Freight Market & Own Trailer), garage prices, fuel discounts, US DOT driving & sleeping hours (14h / 10h), F7 emergency services (15 gal refuel), AI driver wages & operating costs (`fuel_cost_per_km`, `driver_maintenance_cost`), and XP bonuses.
  4. 🚓 **Police & Fines (`police_data.sii`):** Fine amounts for every traffic offence, progressive speed camera multipliers, check delays, and offence probabilities (with/without a police patrol car nearby).
  5. 🔧 **Service & Restoration (`service_data.sii`):** Base fees and part price factors for complete restoration of trucks and owned trailers.
  6. ⭐ **Driver Skills (`skill_data.sii`):** XP bonuses, revenue increases, and maximum route distances per rank (250 – 2500 miles) across all 6 truck driver skills (Long Distance, High Value, Fragile, Just-In-Time, Eco-Driving, Hazmat).
  7. 🔓 **Events & Unlocks (`special_event_data.sii`):** Unlock thresholds for bank loans, truck dealers, and trailer ownership, plus maximum total credit limits.
  8. 🚛 **Used Truck Market (`used_vehicle_config.sii`):** Offer counts, refresh times, mileage limits, pre-existing wear, and price discounts at the used truck dealer.
  9. 🚗 **Road Trip DLC / Car Mode (`car_economy_data.sii`):** Quick & dispatch courier revenue, freight bonuses, abandoned job fines, courier tiers & delivery streaks, driving/rest times, delivery windows, customer ratings, and damage limits. Only exported when modified so users without the Road Trip DLC or on older ATS versions remain 100% log-clean.
- **6 Built-in Quick Presets:** Load directly via dropdown (including balanced Road Trip & Ferry defaults) and customize further as you like:
  - ⚙️ *Default (Vanilla)* – Unmodified original SCS Software values ($15 base rate, 14h US DOT shift)
  - ⚖️ *Realism Lite (Balanced)* – Fair loans, $9 base rate, 11h US DOT driving time, reduced passive AI driver profits
  - 💀 *Hardcore Real Economy* – True US haulage simulation ($2.20 rate, 0.5 XP factor, 11h drive / 10h rest, tight real-world margins)
  - 🚛 *Used Truck Career* – Large & affordable used truck assortment from Level 0 and cheaper workshop restoration
  - 🛡️ *Relaxed (No Damage/Police)* – Stress-free cruising with 0% vehicle/cargo damage and no police fines
  - ⚡ *Fast Money & XP (Arcade)* – Fast progression ($35 base rate, 2.5x XP, 0% permanent wear, instant unlocks)
- **Collapsible Parameter Explanations (`ⓘ Details`) & Section Resets:** Every single setting includes a clear explanation with its original default value, unit conversions (miles/gallons/USD), and practical tips — plus per-section and per-card **Reset to Default** buttons.
- **Live Search & Built-in Update Checker:** Instantly find any parameter via the search bar (e.g., *"Loan"*, *"Speed"*, *"XP"*, *"Hazmat"*, *"Road Trip"*) and get notified automatically when a new GitHub release is available.
- **One-Click Direct Export:** Builds a ready-to-use `.scs` mod archive (including `manifest.sii`, bilingual description, and icon) **directly into your `Documents\American Truck Simulator\mod` folder**.
- **Bilingual UI (German & English) & Dark Mode:** Switch the entire interface and all parameter explanations between **🇩🇪 DE** and **🇬🇧 EN** at any time with a single click.
- **No Installation Required:** Portable single-file application (`ATSEE_v1.1.0.exe`) with zero external runtime dependencies.

---

### 📥 Download & Getting Started

> ⚠️ **Important: Back Up Your Profile / Savegame First!**  
> Before testing custom economy values (especially extreme settings for loans, XP, or job generation), **always create a backup of your ATS profile** or test your mod on a separate profile first.  
> You can find your profiles under `Documents\American Truck Simulator\profiles` (or `steam_profiles` if Steam Cloud is enabled). Use at your own risk!

1. Download **`ATSEE_v1.1.0.exe`** from [Releases](https://github.com/refskegg/ATS-Economy-Equalizer/releases) (or build from source using `dotnet publish ATSEE.csproj -c Release`).
2. Double-click the file to launch it.
   > **Note on Windows SmartScreen:**  
   > Since this is a private, unsigned open-source tool without a paid code-signing certificate, Windows may show a one-time warning on first launch. Simply click **"More info"** $\rightarrow$ **"Run anyway"**.
3. Pick a preset, import an existing `.scs` economy mod, or customize your desired economy, Road Trip & ferry parameters.
4. Click **"📁 Direct to ATS Mod Folder"** (or **"🚀 Export Mod (.scs)"**) in the bottom right corner and activate the mod in the ATS Mod Manager.

---

### 💡 About the Project & AI Transparency

I created this tool because the vanilla economy in ATS often generates too much money too quickly for my taste, and manually editing game files becomes tedious over time.

Existing tools in this space didn't offer enough configuration options for me, which meant I still had to piece my own mods together manually.

The goal of **ATSEE** is to provide an all-in-one solution: maximum freedom in tweaking parameters, paired with a user interface designed to be as clean and intuitive as possible.

Since I don't have a professional background in C# development, this tool was built with the help of **AI as a coding partner**. The entire source code is openly available here – feel free to take a look or contribute!

---

### 💬 Feedback & Contributions

If you find bugs, have requests for additional parameters, or want to leave feedback:
- Feel free to open a [GitHub Issue](https://github.com/refskegg/ATS-Economy-Equalizer/issues).
- I am a hobbyist doing this for fun in my spare time.  
  Please bear with me if replies or bug fixes sometimes take a little while.

---
---

## 🇩🇪 Deutsche Version

Ein schlankes, leistungsstarkes Open-Source-Tool für **American Truck Simulator**, um die gesamte Spielwirtschaft, Fähr-/Zugtarife und Road-Trip-Kurier-Einstellungen ohne manuelles Bearbeiten von Textdateien individuell anzupassen — oder **bestehende Economy-`.scs`-Mods einzulesen, zu verfeinern und zu erweitern** — und mit einem Klick als eine einzige, konfliktfreie `.scs`-Mod zu exportieren.

> ### 🎮 Kompatibilität & Spielversionen
> - **Hauptversion (`ATSEE_v1.1.0.exe`):** Einzelne Standalone-Anwendung für **American Truck Simulator 1.62 und neuer** (auch mit älteren ATS-Versionen kompatibel, solange die Road-Trip-Werte auf Standard bleiben).
> - **Ohne starren Versions-Lock:** Generierte Mods schreiben kein festes `compatible_versions` mehr in die `manifest.sii`, sodass deine Wirtschafts-Mod über künftige Spiel-Updates hinweg aktiv bleibt.

---

### 🚚 Features (Version 1.1.0)

- **Bestehende Wirtschafts-Mods einlesen, upgraden & erweitern:** Du nutzt bereits eine Realismus- oder Hardcore-Mod, möchtest aber einzelne Werte feinjustieren oder fehlende Parameter ergänzen? Lade jede bestehende `.scs`- oder `.zip`-Wirtschaftsmod direkt in das Tool, passe beliebige Werte an, ergänze eigene Fährtarife oder 1.62+-Road-Trip-Einstellungen und exportiere alles wieder als saubere, versionsoffene Mod — ganz ohne manuelles Bearbeiten von `.sii`-Dateien.
- **Universeller Fähren- & Zug-Manager (Vanilla, DLCs & Map-Mods):**
  - Der integrierte **ZIP- & SCS-HashFS-v1/v2-Reader** liest Vanilla-, DLC- (z. B. *Washington*, *Texas*, *Louisiana*) und Map-Mod-Fähr-/Zugverbindungen (wie *ProMods Canada*, *Reforma*, *Coast to Coast*, *Alaska – North to the Future* usw.) direkt im Arbeitsspeicher aus — ganz ohne externe Tools (`scs_extractor` wird nicht benötigt).
  - Passe globale Preis- und Fahrzeit-Multiplikatoren (`-90 %` bis `+200 %`) an, überschreibe einzelne Routen in USD (`$`) oder nutze Schnell-Presets inklusive des zweistufigen **Real Freight Prices (HGV)**-Tarifmodells für US-Class-8-Trucks (wobei kostenlose `$0`-Überfahrten wie Galveston–Bolivar erhalten bleiben).
  - Inklusive **Scan-Badge-Transparenz**, die alle übersprungenen/verschlüsselten Archive samt Grund auflistet.
- **Alle 9 Wirtschafts- & DLC-Bereiche an einem Ort:**
  1. 🏦 **Bank & Kredite (`bank_data.sii`):** Kredithöhen, Zinssätze, individuelle Laufzeiten (4, 6, 8, 10 Wochen), Dispo-Tage und Mahnungen.
  2. 💥 **Schaden & Verschleiß (`damage_data.sii`):** Kollisionsfaktoren, Bauteil-Schadensverteilung und laufender Verschleiß (reparierbar & permanenter Dauerschaden) auf Langstrecken.
  3. 📈 **Wirtschaft & Fracht (`economy_data.sii`):** Spieler-Vergütungsfaktoren (Frachtmarkt & eigener Auflieger), Garagenpreise, Tankrabatte, US-DOT Lenk- und Ruhezeiten (14h / 10h), F7-Notdienst (15 Gallonen Notbetankung), KI-Fahrer-Löhne & Betriebskosten (`fuel_cost_per_km`, `driver_maintenance_cost`) und XP-Boni.
  4. 🚓 **Polizei & Bußgelder (`police_data.sii`):** Strafbeträge für jedes Delikt, Blitzer-Progression, Kontrollverzögerungen und Wahrscheinlichkeiten (mit/ohne Polizeistreife vor Ort).
  5. 🔧 **Werkstatt & Service (`service_data.sii`):** Kosten und Teilefaktoren für die Gesamtwiederherstellung von Trucks und eigenen Anhängern.
  6. ⭐ **Fähigkeiten / Skills (`skill_data.sii`):** XP-Boni, Umsatzsteigerungen und Maximaldistanzen je Rang (250 – 2500 Meilen) für alle 6 Fahrer-Fähigkeiten (Fernfahrt, Wertvolle Fracht, Zerbrechliche Fracht, Eillieferung, Sparsame Fahrweise, Gefahrgut / Hazmat).
  7. 🔓 **Events & Freischaltungen (`special_event_data.sii`):** Wann Bankkredite, Truck-Händler und der eigene Anhängerkauf freigeschaltet werden, sowie das maximale Gesamtkreditlimit.
  8. 🚛 **Gebrauchtfahrzeuge (`used_vehicle_config.sii`):** Angebotsgröße, Erneuerungszeiten, Laufleistungen (Mileage), Vorschäden und Preisrabatte beim Gebrauchtwagenhändler.
  9. 🚗 **Road Trip DLC / Car Mode (`car_economy_data.sii`):** Kurier-Vergütung (Quick & Dispatch Jobs), Frachtboni, Strafen bei Auftragsabbruch, Kurier-Stufen & Liefer-Serien (Streaks), Lenk-/Ruhezeiten, Lieferzeitfenster, Kundenbewertungen und Schadenslimits. Wird nur exportiert, wenn Werte geändert wurden — Spieler ohne Road Trip DLC oder auf älteren ATS-Versionen behalten dadurch 100 % saubere Game-Logs.
- **6 integrierte Schnell-Presets:** Direkt per Dropdown laden (inklusive abgestimmter Road-Trip- & Fähr-Voreinstellungen) und nach Belieben weiter verfeinern:
  - ⚙️ *Standard (Vanilla)* – Unveränderte Originalwerte von SCS Software (15 $ Basisrate, 14h US-DOT Schicht)
  - ⚖️ *Realismus Light (Ausgewogen)* – Faire Kredite, 9 $ Basisrate, 11h US-DOT Lenkzeit, reduzierter passiver KI-Fahrer-Gewinn
  - 💀 *Hardcore Real Economy* – Echte US-Speditions-Simulation (2,20 $ Rate, 0,5 XP Faktor, 11h Lenk- / 10h Ruhezeit, knappe Margen)
  - 🚛 *Gebrauchtwagen-Karriere* – Großes & günstiges Gebraucht-Angebot ab Level 0 und günstigere Restauration
  - 🛡️ *Entspannt (Kein Schaden/Polizei)* – Stressfreies Cruisen ohne Fahrzeug-/Frachtschaden und ohne Bußgelder
  - ⚡ *Schnelles Geld & XP (Arcade)* – Schneller Aufstieg (35 $ Basisrate, 2,5x XP, 0 % Dauerschaden, Sofort-Unlocks)
- **Ausklappbare Parameter-Erklärungen (`ⓘ Erklärung`) & Block-Resets:** Zu jedem einzelnen Wert gibt es eine verständliche Erklärung inklusive Original-Standardwert, Einheiten-Umrechnungen (Meilen / Gallonen / US-Dollar) und Praxis-Tipps — sowie **Zurücksetzen**-Buttons pro Hauptbereich und Unterkarte.
- **Live-Suche & integrierter Update-Check:** Finde jeden Parameter sofort per Suchfeld (z. B. *„Kredit“*, *„Blitzer“*, *„XP“*, *„Hazmat“*, *„Road Trip“*) und erhalte beim Start automatisch einen Hinweis, sobald eine neue GitHub-Version verfügbar ist.
- **1-Klick Direkt-Export:** Erstellt eine fertig gepackte `.scs`-Mod (inkl. `manifest.sii`, zweisprachiger Beschreibung und Icon) auf Wunsch **direkt in deinen `Dokumente\American Truck Simulator\mod`-Ordner**.
- **Zweisprachig (Deutsch & Englisch) & Dark Mode:** Komplette Oberfläche und alle Parameter-Erklärungen lassen sich jederzeit per Klick zwischen **🇩🇪 DE** und **🇬🇧 EN** umschalten.
- **Keine Installation nötig:** Portable Single-File-Anwendung (`ATSEE_v1.1.0.exe`), die ohne Installer oder zusätzliche Laufzeitumgebung sofort startet.

---

### 📥 Download & Erste Schritte

> ⚠️ **Wichtiger Hinweis: Vorher Profil / Savegame sichern!**  
> Bevor du eigene Wirtschaftswerte ausprobierst (insbesondere bei extremen Werten für Kredite, XP oder Auftragsgenerierung), **erstelle bitte unbedingt ein Backup deines ATS-Profils** oder teste die Mod zuerst mit einem separaten Testprofil.  
> Deine Profile findest du unter `Dokumente\American Truck Simulator\profiles` (bzw. `steam_profiles` bei aktiver Steam Cloud). Die Nutzung erfolgt auf eigene Gefahr!

1. Lade dir **`ATSEE_v1.1.0.exe`** unter [Releases](https://github.com/refskegg/ATS-Economy-Equalizer/releases) herunter (oder baue das Projekt selbst per `dotnet publish ATSEE.csproj -c Release`).
2. Starte die Datei per Doppelklick.
   > **Hinweis zu Windows SmartScreen:**  
   > Da es sich um ein privates, nicht kostenpflichtig signiertes Open-Source-Tool handelt, warnt Windows beim ersten Start einmalig. Einfach auf **„Weitere Informationen“** $\rightarrow$ **„Trotzdem ausführen“** klicken.
3. Wähle ein Preset, importiere eine bestehende `.scs`-Wirtschaftsmod oder passe die gewünschten Wirtschafts-, Road-Trip- & Fähr-Parameter frei an.
4. Klicke unten rechts auf **„📁 Direkt in ATS Mod-Ordner“** (oder **„🚀 Mod (.scs) exportieren“**) und aktiviere die Mod im ATS Mod-Manager.

---

### 💡 Über das Projekt & KI-Transparenz

Ich habe das Tool entwickelt, weil mir das originale Wirtschaftssystem in ATS oft zu schnell zu viel Geld abgeworfen hat und manuelles Bearbeiten der Spieldateien auf Dauer umständlich ist.

Die bereits existierenden Tools in dem Bereich hatten mir jeweils zu wenige Einstellungsmöglichkeiten, sodass ich mir die Mods dennoch selbst zusammenbasteln musste.

Das Ziel des **ATSEE** ist es, alles aus einer Hand zu haben: maximale Freiheit bei der Parameterwahl, gepaart mit einer so einfach und übersichtlich wie möglich gestalteten Benutzeroberfläche.

Da ich selbst keinen professionellen Hintergrund in der C#-Entwicklung habe, ist dieses Tool mit Unterstützung von **KI als Coding-Partner** entstanden. Der gesamte Quellcode ist hier transparent einsehbar – schaut gerne rein oder helft mit!

---

### 💬 Feedback & Mithilfe

Wenn ihr Fehler findet, Wünsche für Parameter habt oder Feedback dalassen wollt:
- Erstellt einfach ein [GitHub Issue](https://github.com/refskegg/ATS-Economy-Equalizer/issues).
- Ich bin kompletter Laie und mache das aus Spaß in meiner Freizeit.  
  Bitte verzeiht, wenn ich mal nicht schnell antworten sollte oder Fehlerbehebungen länger auf sich warten lassen.

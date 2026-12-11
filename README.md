# Acoustic Escape Room

Progetto individuale per il corso di **Procedural and Spatial Sound**, sviluppato in prima persona su **Unity** con integrazione di **FMOD Studio**, **PlugData** e **Meta XR Audio**.

## Panoramica

Il giocatore si trova in una stanza virtuale minimale e deve sbloccare la porta d'uscita completando tre enigmi in sequenza:
1. **Localizzazione sonora (armadietti):** individuare quale armadietto emette il ronzio (`Ronzio_Armadietto`) e aprire l'anta con il tasto `E`, modulando volume e filtro passa-basso tramite il parametro `AperturaArmadietto`.
2. **Sintonizzazione radio:** regolare il parametro `SintoniaRadio` (`0`–`1`) fino all'intervallo previsto intorno a `0,8`.
3. **Generatore e porta d'uscita:** inserire il codice `314` per avviare l'accelerazione del generatore (`RegimeMotore`) e della ventola, attendere lo scatto della serratura (`Serratura_Sblocco`), aprire la porta con il tasto `E` e completare l'uscita.

## Architettura e progettazione sonora

- **Unity:** gestione della scena 3D, movimento del giocatore, interazioni e logica degli enigmi tramite script C#.
- **FMOD Studio:** gestione eventi, parametri dinamici e bank esportati in `Unity/AcousticEscapeRoomA/Assets/StreamingAssets/`.
- **PlugData:** sintesi procedurale offline (esportata in WAV) per suoni ambientali come vento e pioggia; i passi utilizzano un *Multi Instrument* in modalità *Shuffle* su campioni.
- **Spazializzazione e auralizzazione:** **Meta XR Audio** integrato con FMOD per il rendering spaziale e le riflessioni ambientali nella configurazione completa.

## Valutazione sperimentale (stato attuale)

Il progetto include una valutazione *within-subject* che confronta due configurazioni audio sulle posizioni di localizzazione (Armadietto 1 e Armadietto 3). Al termine di ciascuna prova viene compilato un questionario tramite **Google Forms**, preceduto dal consenso volontario e dall'inserimento del *Codice partecipante* per appaiare le due condizioni, che include:
- **Domande di controllo sulla sessione:** condizione provata (*A* o *B*) e prova completata (*Armadietto 1* o *Armadietto 3*).
- **Percezione sonora (scala 1–7):** facilità nell'individuare la direzione del ronzio dell'armadietto e sensazione che il suono provenisse da un oggetto nella stanza virtuale anziché dalle cuffie.
- **Presenza nell'ambiente virtuale (IPQ, scala 0–6):** i 13 item basati sull'*igroup Presence Questionnaire*.

Configurazioni audio confrontate:
- **Condizione A:** spazializzazione standard FMOD, senza Meta XR Audio, senza riverbero e con volume/filtro del ronzio fissi.
- **Condizione B:** configurazione completa con Meta XR Audio, riverbero e controllo dinamico di volume e filtraggio.

## Struttura del repository

- `Presentation/` — Materiali di presentazione del progetto
- `Unity/AcousticEscapeRoomA/` — Progetto Unity, scene, script, risorse e bank in `Assets/StreamingAssets/`
- `archive/AcousticEscapeRoom_FMOD_RECUPERO_A/` — Archivio/metadati FMOD Studio
- `fmod/` — Progetto ed eventi FMOD Studio
- `plugdata/` — Patch e materiali di sintesi procedurale realizzati con PlugData
- `.gitignore` — Regole di esclusione Git (incluso `fmod_editor.log`)
- `README.md` — Documentazione generale del repository
- `ReportProceduralMartina.pdf` — Relazione di progetto e valutazione sperimentale

## Requisiti ed esecuzione

1. Aprire il progetto in **Unity** con il supporto **FMOD for Unity** e **Meta XR Audio** configurati.
2. Verificare che i file `.bank` siano presenti in `Unity/AcousticEscapeRoomA/Assets/StreamingAssets/`.
3. Avviare la scena principale in **Play mode** e utilizzare `E` per interagire con armadietti e porta.

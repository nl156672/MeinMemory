# MeinMemory — Blazor WebAssembly Memory-Spiel

Dieses Repository enthält ein einfaches Memory-Spiel in Blazor WebAssembly.

Projektstruktur (wichtig):
- `src/MeinMemory` — Blazor WASM Projekt
- `src/MeinMemory/wwwroot/memory-images` — Ordner für die Memory-Bilder (lege hier eigene Bilder ab)

Standardmäßig lädt das Spiel 10 Bildpaare (Grid 5x4).

Build & Run (dotnet SDK erforderlich):

```
cd src/MeinMemory
dotnet build
dotnet run
```

Die Seite wird lokal bereitgestellt (z.B. https://localhost:5001). Öffne die URL im Browser.

Highscores werden in Local Storage des Browsers gespeichert.

Hinweis: Du kannst eigene Bilder in `src/MeinMemory/wwwroot/memory-images` ablegen. Verwende am besten quadratische Bilder; die Standards sind `sample-01.svg` ... `sample-10.svg`.

Tipp zum Austauschen der Bilder:

- Lege eigene Bilder unter `src/MeinMemory/wwwroot/memory-images` ab.
- Die Projekt-Standardbilder heißen `sample-01.svg` ... `sample-10.svg`.
- Wenn du eigene Bilder verwenden möchtest, benenne sie wie oben oder passe die Liste in `src/MeinMemory/Models/MemoryDeck.cs` an.

Viel Spaß beim Spielen! 🎮

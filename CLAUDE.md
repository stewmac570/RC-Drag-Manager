# RC Drag Manager — Claude Code Context

This file is the entry point for Claude Code. Read this first, then read the
docs listed below before writing any code.

---

## Project in One Sentence

A Windows desktop app (C# / .NET 4.8 / SQLite) that lets a Race Director run
NHRA-style RC drag racing tournaments. One operator, one machine, offline,
no auto-advancement — every step is a manual click. An optional live scoreboard
broadcast exists, off by default (`AppSettings.LiveBroadcastEnabled`).

As of **v2.0.0** the primary UI is **WPF** (`RCDragManagerProd.WPF`), a dark /
flame-orange rebuild on top of the same engine and data layer. The original
**WinForms** UI (`Form1` and the other `UI/Forms/*`) is now **legacy** but still
in the solution and still builds. New UI work goes in the WPF project.

---

## Documentation Index

All docs live in `Docs/claude-context/`. Read them in this order when working
on this codebase:

| File | Read when |
|------|-----------|
| `PROJECT-OVERVIEW.md` | Always — tech stack, solution structure, build steps |
| `ARCHITECTURE.md` | Always — layer breakdown, component connections, key rules |
| `DOMAIN-MODEL.md` | Always — every entity, property, and relationship |
| `DATA-LAYER.md` | Touching DB or repositories — schema, serialization, quirks |
| `RACE-FLOW.md` | Touching race logic — step-by-step event flow, bracket types |
| `CODEBASE-MAP.md` | Finding files — every source file with one-line description |
| `TESTING.md` | Writing tests or refactoring UI — standard commands, coverage expectations, headless test helpers |
| `TECHNICAL-DEBT.md` | Before any refactor — known issues, closed bugs, weaknesses |
| `CURRENT-SESSION-SETUP-AUDIT.md` | Touching session setup or multi-class work |
| `MULTI-CLASS-EVENT-SPEC.md` | Working on the multi-class feature — full specification |
| `TIMING-CAPTURE-SPEC.md` | Working on Portatree timing capture — how run times attach to a race and reach the results form |

---

## How to Build

```
Solution: RCDragManagerProd.sln   (repo root — contains all three projects)
```

Open in Visual Studio 2022. NuGet packages restore automatically.
Build → Rebuild Solution. Output under each project's `bin/Debug` or `bin/Release`.

To run the **WPF app** (the current UI): right-click `RCDragManagerProd.WPF` →
Set as Startup Project → F5. To run the legacy WinForms app, set
`RCDragManagerProd` as startup instead.

Do not use `dotnet build` — this is .NET Framework 4.8, not .NET Core/5+.
Use MSBuild or Visual Studio only. Command-line example:
`MSBuild RCDragManagerProd.sln /t:Build /p:Configuration=Debug`.

> Note: there are two `.sln` files. The repo-root `RCDragManagerProd.sln` is the
> one to use — it includes the app projects **and** `RCDragManagerProd.Tests`.
> The older `src/RCDragManagerProd/RCDragManagerProd.sln` also includes the WPF
> project (CI builds it) but not the test project.

> Gotcha: a clean rebuild of the WinForms project needs
> `System.Resources.Extensions` present at its `HintPath`
> (`src/RCDragManagerProd/packages/...`). If a clean build fails with `MSB3822`,
> restore NuGet packages for the solution.

---

## How to Run Tests

Test project: `src/RCDragManagerProd.Tests/`

Run via Visual Studio Test Explorer → Run All.
Tests use a throwaway temp-file SQLite database (deleted on dispose). No external setup required.
All tests must pass before committing.

---

## WPF UI (current — v2.0.0)

Project: `src/RCDragManagerProd.WPF/`. Same Form → Service → Controller → Engine
discipline as the WinForms app — **views hold no race logic**; they bind to the
extracted AppServices (`RaceConsoleService`, `LoadSessionService`,
`MultiClassSetupService`, …) and subscribe to `RaceController` events.

Layout:
- `Windows/` — top-level windows (Landing, Setup, Load, DriverManager,
  DriverStats, RaceConsole, MultiClassRace, Settings, LiveScoreboard)
- `Views/RaceConsoleView` — the console UserControl, hosted standalone by
  `RaceConsoleWindow` and one-per-tab by `MultiClassRaceWindow`
- `Views/EventSettingsView` — the first tab of every event: reset a class (typed
  confirmation), buybacks on/off per class, and live theme switching. Both host
  windows build its rows with `EventSettingsRowBuilder`; the rules for what may
  change mid-event live in `EventSettingsService`
  (`src/RCDragManagerProd/AppServices/EventSettingsService.cs`, not in this project)
- `Dialogs/` — themed modal dialogs (incl. `MessageDialog`, the dark replacement
  for `MessageBox`)
- `ViewModels/` — INotifyPropertyChanged view models + display-row types
- `Resources/Theme.xaml` (brushes/radii/fonts) + `Resources/Styles.xaml` (control styles)
- `ThemeManager` — dark/light via swapping a `C.*` colour dictionary (theme
  brushes bind their `Color` with DynamicResource so they re-theme live and never
  freeze); applied at startup, switched on Settings save (which restarts the app)
- `WindowSizing` — clamps windows to the work area, constrains borderless maximize
  (`WM_GETMINMAXINFO`), and rounds corners (Win11 DWM)

Conventions:
- Use themed dialogs (`MessageDialog.Info/Warn/Error/Confirm`), never `MessageBox`
  (except the startup-error fallback in `App.xaml.cs`).
- Reference theme colours via `{StaticResource Brush.*}`; never hardcode hex.
- Marshal controller-event handlers to the UI thread (`Dispatcher`).
- Race-type card rows use an 8-DIU gap after every card except the last. Stewart
  identified the missing gap before the Multi-Car RR card during on-device UI
  testing on 2026-09-09.
- Multi-Car RR displays use the driver name above the car name, including the
  roster, race pairings, winner list, queue, and winner-selection buttons.
  Stewart established this on-device presentation requirement on 2026-09-09.
- The Multi-Car RR queue shows only one five-line \"Next up\" card: driver,
  car, \"vs\", driver, car. Stewart established this on-device presentation
  requirement on 2026-09-09.

### Window sizing standard

The **minimum supported display** is the race-day laptop: 1920×1080 at 150%
scaling = 1280×720 DIU, leaving **1280×688 usable** after the taskbar. Design
every window for that canvas — don't rely on `FitToScreen` clamping to rescue an
oversized layout.

| Tier | Windows | Size |
|------|---------|------|
| Workspace | Landing, Setup, Load, Driver Manager, Race Console, Multi-Class | `1180×660`, min `980×620` |
| Utility | Driver Stats, Settings, Live Scoreboard | width `600`; height content-sized or explicit |
| Small dialog | Add/edit driver or car, dial-in, qual time, edit result, reset class, message | width `440`, height to content, content in a `ScrollViewer` |
| Medium dialog | Buybacks, pick a result to edit, text summary | `600×560` |
| Large dialog | Class setup, race roster, results, class/event completion | `1040×660` |

Every dialog is resizable (`CanResizeWithGrip`, chrome `ResizeBorderThickness="5"`)
and keeps itself on screen: large dialogs call `WindowSizing.FitToScreen`, small
and medium call `WindowSizing.FitDialogToScreen` (stays beside its owner).
`DialogSizingStandardTests` enforces the tiers.

Workspace windows all share one footprint so navigating between them never
resizes the window. Anything that docks a footer of buttons must call
`WindowSizing.FitToScreen`, not `RoundCorners` alone, or the footer can end up
under the taskbar. `WindowSizingStandardTests` enforces the numbers by parsing
the XAML, so a new window that breaks the standard fails the build.

---

## Architecture Rules — Do Not Violate

These are non-negotiable. The codebase enforces them consistently and any
deviation will be caught in code review.

1. **No direct DB access from UI or engines.** All SQL goes through a
   repository class in `Repositories/`. Forms and engines never hold a
   connection or write SQL.

2. **No business logic in Forms.** Forms subscribe to controller events and
   forward user actions to the controller. They do not compute, validate,
   or make decisions.

3. **Controller emits events; UI only subscribes.** Forms never call engine
   methods directly. The call chain is: Form → Controller → Engine.

4. **Engine state is opaque to the UI.** UI sees only `EngineMatch` DTOs and
   `PairingRow` / `WinnerRow` view models. Never pass engine-internal types
   upward.

5. **No auto-advancement.** Every round transition requires an explicit user
   action. Do not add any timer, background task, or automatic progression.

6. **Engines are pluggable via `IRaceEngine`.** Adding a new race mode means
   implementing `IRaceEngine` and registering a key in `RaceEngineFactory`.
   Do not add switch/if-else on race type strings outside the factory and
   controller.

7. **Stats go through `DriverRepository` only.** Never write directly to the
   `Drivers` table from a form or controller. Use `IncrementWinsAndLosses`,
   `IncrementEventsEntered`, `IncrementEventsWon`.

---

## Key Conventions

- **Event / Class / Race is the user-facing vocabulary.** An *event* is the whole
  tournament, a *class* is one field of drivers (one bracket, one console tab),
  a *race* is two drivers head to head. Never write "session" or "match" in
  user-facing text, and make destructive confirmations name their scope ("Close
  this class?"). Code identifiers keep the older names on purpose — the glossary
  mapping UI words to types is at the top of `DOMAIN-MODEL.md`.

- **Round labels are strings**, not enums. Canonical values defined in
  `RoundLabels.cs`. Always use `RoundLabels` constants — never hardcode
  `"SF"`, `"F"`, `"RR1"`, etc. as raw strings.

- **BYE = null driver.** `ByePolicy.IsBye(driver)` is the only test. Never
  check `driver == null` directly in logic code.

- **`RaceSession.RaceType` mutates** during an event. It starts as the
  setup-time race type (`"Pro Ladder"`, `"Random"`, `"Round Robin"`, or
  `"Multi-Car Round Robin"`) and a classic RR event then flows
  `"Round Robin"` → `"Losers Bracket"` → `"Finals"`. Code that reads `RaceType`
  must handle every value. `RaceTypes.cs` holds the constants for
  `RoundRobin`, `MultiCarRoundRobin`, `LosersBracket` and `Finals`;
  `RaceTypes.IsRoundRobinFormat` covers both RR forms.

- **`RaceController` is a sealed partial class** split across 18 files.
  Adding new methods to the controller means either adding to the most
  relevant existing partial file or creating a new partial file named
  `RaceController.{Concern}.cs`.

- **Saves are INSERT-on-first-save, then UPDATE in place.**
  `RaceSessionRepository.SaveSession` and `MultiClassEventRepository.SaveEvent`
  assign the row id on the first save and update the same row on later saves.
  List/load paths never delete or overwrite damaged rows.

- **`System.Text.Json` only** — no Newtonsoft.Json. For any type that
  `System.Text.Json` cannot serialize (e.g. `HashSet<(int,int)>`), add a
  serialization backing store property and mark the original `[JsonIgnore]`.
  See `RaceSession.PairingHistory` / `PairingHistoryRaw` as the pattern.

---

## Status

- **Multi-Class Event Support** — shipped. (`MultiClassEvent` parent object,
  setup flow, tabbed race console, `MultiClassEventRepository`.) Spec:
  `MULTI-CLASS-EVENT-SPEC.md`.
- **WPF UI rebuild** — shipped in **v2.0.0** (see the WPF UI section above). All
  screens reimplemented; WinForms UI is legacy.
- **Multi-Car Round Robin** — shipped. One driver may enter several cars; races
  stay pairwise, and each entry gets a `RaceEntryId` so two cars from the same
  driver are distinct competitors. Scheduler:
  `MultiCarRoundRobinScheduler` / `MultiCarOpeningRoundPlanner`; engine key is
  registered in `RaceEngineFactory` beside `"round robin"`.
- **Race-day feedback fixes** (Aug 2026 meet, tracked under #293) — shipped:
  destructive Reset removed from the console (#413), Event/Class/Race wording
  (#414), per-event Settings tab (#415), one-click dial-in editing (#416),
  add-driver modal (#417), shared TextBox clipping fix (#418), two-pane class
  driver picker (#419), window sizing standard enforced by
  `WindowSizingStandardTests` (#421; the startup-placement half of #420 is
  still open).

No active feature in flight. New UI work goes in `RCDragManagerProd.WPF`.

---

## What Not to Touch

Unless the spec explicitly says otherwise, do not modify:

- `RaceSession` domain object
- `RaceSessionRepository`
- `IRaceEngine` and all engine adapters
- `RoundRobinEngine`, `RoundRobinRanker`
- `LosersBracketBuilder`, `RandomBracket`
- `Form1` and its partial files (legacy WinForms — leave as-is; do WPF work in
  `RCDragManagerProd.WPF`)
- Any existing test file (add new ones; don't change passing tests)

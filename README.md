<!--
  README.md for Aetherfall (based on the source code repository README template).
-->

<!-- [PROJECT WARNING] =========================================================
* Project warning
---------------------------------------------------------------------------- -->

> [!WARNING]
> Aetherfall is at version 0.0.2 and in early development. Art is placeholder, there is no sound, and deck balance is rough.

<!--
This divider separates the this section from the rest of the README. If you are
not using the this section, comment this divider out.
--->
***

<!-- ===================================================== [PROJECT WARNING] -->

<!-- [PROJECT INTRO] ===========================================================
* Project title
* Project catchphrase
* Project badges
  Stage: Alpha = Red, Beta = Yellow, Stable = Green
---------------------------------------------------------------------------- -->

<div align="center">

  <h1>Aetherfall</h1>

  ![RELEASE](https://img.shields.io/badge/Version-0.0.2-teal)&nbsp;
  ![STAGE](https://img.shields.io/badge/Stage-ALPHA-red)&nbsp;
  ![LICENSE](https://img.shields.io/badge/License-Apache%202.0-blue)&nbsp;
  ![Platform](https://img.shields.io/badge/Platform-Windows%20%7C%20macOS%20%7C%20Linux-lightgrey)&nbsp;

  <h3>An original two-player collectible card game set on a shattered world.</h3>

</div>

***

<!-- ======================================================= [PROJECT INTRO] -->

<!-- [HORIZONTAL MENU] =========================================================
* Horizontal menu (top)
  Contains components that aren't in/don't belong in the table of contents.
---------------------------------------------------------------------------- -->

<h6 align="center">

  [MANUAL](docs/man/README.md)&nbsp;&bull;&nbsp;[CHANGELOG](docs/CHANGELOG.md)&nbsp;&bull;&nbsp;[ROADMAP](docs/ROADMAP.md)&nbsp;&bull;&nbsp;[KNOWN ISSUES](docs/KNOWN-ISSUES.md)

</h6>

***

<!-- ===================================================== [HORIZONTAL MENU] -->

<!-- [TABLE OF CONTENTS] =======================================================
* The Table of Contents
---------------------------------------------------------------------------- -->

| CONTENTS                                    |
|---------------------------------------------|
| [About Aetherfall](#about-aetherfall)       |
| [How it works](#how-it-works)               |
| [Getting started](#getting-started)         |
| [Installing](#installing)                   |
| [Usage](#usage)                             |
| [Repository layout](#repository-layout)     |
| [Documentation](#documentation)             |
| [Built with](#built-with)                   |
| [License](#license)                         |

***

<!-- =================================================== [TABLE OF CONTENTS] -->

<!-- [ABOUT] ===================================================================
* About Aetherfall
* Setting and factions
* Features
---------------------------------------------------------------------------- -->

## About Aetherfall

Aetherfall is an original collectible card game for two players, built with
MonoGame (DesktopGL), .NET 11 and C# 15. Play against a heuristic AI, build
40-card decks from a 250-card launch set, and watch AI-vs-AI matches.

The moon, Hollowmoon, has fallen and shattered the world of Aetherfall. Five
factions fight over its shards:

| Faction     | Identity                                |
|-------------|-----------------------------------------|
| Cinderborn  | Fire, burn and speed (aggro)            |
| Tidecallers | Bounce, freeze and card draw (control)  |
| Thornwild   | Ramp, giants and healing                |
| Gravesong   | Drain, death triggers and reanimation   |
| Sunforged   | Healing, wide boards and auras          |
| Unbound     | Neutral cards playable in any deck      |

### Features

* **250-card launch set** — Five factions plus Unbound neutrals, stored as embedded JSON data.
* **Ability DSL** — Triggered, activated and static abilities are written in a compact text format (for example `OnPlay: Damage(3)@Enemy`). Card rules text is generated from it, so text always matches behaviour.
* **Deck builder** — Build and save custom 40-card decks.
* **Heuristic AI** — Play the computer, or watch AI-vs-AI matches.
* **Deterministic engine** — Seedable (`Game` + `Rng`) with no UI dependency, so matches can be simulated and tested.

<!-- =============================================================== [ABOUT] -->

<!-- [HOW IT WORKS] ============================================================
* How it works
  A high-level overview of the rules.
============================================================================= -->

## How it works

* 20 life. Decks are 40 cards with at most 3 copies of any card. Opening hand of 5 with one mulligan (redraw 4).
* **Resource system:** once per turn, attach a card from your hand face-down as a *shard*. A card costing N needs N ready shards, plus one shard of its own faction per 3 cost (Unbound cards need none).
* **Card types:** Creature, Spell, Relic (up to 4), Location (one), Champion (one), Reaction (cast when you are attacked).
* **Combat:** attackers are declared, the defender may cast Reactions, then assigns blockers. Summoning sickness applies unless a creature has Swift.
* **Keywords:** Swift, Soar, Skyguard, Pierce, Lifebond, Veil, Venom, Regrow, Plated, Quick, Fury, Shade, plus the numeric Overload.
* You lose at 0 life or when you must draw from an empty deck. A 120-turn cap decides by life total.

<!-- ========================================================= [HOW IT WORKS] -->

<!-- [GETTING STARTED] =========================================================
* Before you begin
* Requirements
============================================================================ -->

## Getting started

Clone the repository, install the .NET 11 SDK, then build, run and test from the
repository root (the folder containing `CardGame.slnx`).

### Before you begin

All commands below are run from the repository root. Build settings (`net11.0`,
C# 15, version 0.0.2) are set in `Directory.Build.props`.

### Requirements

| Requirement | Minimum version | Notes                                              |
|-------------|-----------------|----------------------------------------------------|
| .NET SDK    | 11              | Builds and runs the game and the tests             |
| C#          | 15              | Set via `LangVersion` in `Directory.Build.props`   |

<!-- ================================================== [GETTING STARTED] -->

<!-- [INSTALLING] ==============================================================
* Installing
============================================================================= -->

## Installing

There is no installer yet. Build from source:

```
dotnet build CardGame.slnx
```

<!-- ========================================================== [INSTALLING] -->

<!-- [USAGE] ===================================================================
* Usage
============================================================================= -->

## Usage

```
dotnet run --project src/CardGame.Game
dotnet test tests/CardGame.Tests
```

`dotnet run --project src/CardGame.Game -- --shots <dir>` renders the main
screens and a demo AI-vs-AI match to PNG files and exits (used as a smoke test).

### Controls

Left-click plays a card, selects an attacker or picks a target. Right-click
attaches a shard (hand), uses an ability (board) or cancels. Cards can be
dragged from hand. Hover any card to zoom. Space ends the turn, Enter attacks or
confirms, Esc pauses or cancels.

### Saved decks

Custom decks are saved as JSON in `%AppData%\Aetherfall\Decks`.

### Known limitations

* Art is procedural placeholder art; there is no sound.
* The AI is greedy with no lookahead; deck balance is rough (Cinderborn is currently weakest).
* The built-in pixel font is ASCII-only.

<!-- =============================================================== [USAGE] -->

## Repository layout

```
CardGame.slnx          solution
Directory.Build.props  shared build settings (net11.0, C# 15, version 0.0.2)
src/CardGame.Core      rules engine, card model, ability DSL, 250-card data (embedded JSON), AI, simulator
src/CardGame.Game      MonoGame client (assembly "Aetherfall")
tests/CardGame.Tests   xUnit tests
docs/                  changelog, roadmap, FAQ, development and support docs
```

See also [src/README.md](src/README.md). The test suite covers core rules and
every keyword, validation of the card set (250 unique cards, valid references,
every effect implemented), and seeded AI-vs-AI simulations.

<!-- [DOCUMENTATION] ===========================================================
* Documentation
============================================================================ -->

## Documentation

See the [changelog](docs/CHANGELOG.md), [roadmap](docs/ROADMAP.md) and
[development guide](docs/dev/DEVELOPMENT.md).

<!-- ======================================================= [DOCUMENTATION] -->

## Built with

* [MonoGame](https://monogame.net) (DesktopGL) - Game framework for the client.
* [.NET 11](https://dotnet.microsoft.com) / C# 15 - Language and runtime.
* [xUnit](https://xunit.net) - Test framework.

<!-- [LICENSE] =================================================================
* License
============================================================================= -->

## License

Copyright &copy; 2026 [Shovelchick Games](https://github.com/APrettyCoolProgram)  
Distributed under the [Apache 2.0 License](LICENSE)  

<!-- ============================================================= [LICENSE] -->

***

<!-- [HORIZONTAL MENU] =========================================================
* Horizontal menu (bottom)
---------------------------------------------------------------------------- -->

<h6 align="center">

  [FAQ](docs/FAQ.md)&nbsp;&bull;&nbsp;[DEVELOPMENT](docs/dev/DEVELOPMENT.md)&nbsp;&bull;&nbsp;[API](docs/api/README.md)&nbsp;&bull;&nbsp;[SUPPORT](docs/SUPPORT.md)&nbsp;&bull;&nbsp;[NOTICES](docs/NOTICES.md)

</h6>

<!-- ===================================================== [HORIZONTAL MENU] -->

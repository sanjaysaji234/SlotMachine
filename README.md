# Slot Machine (Unity 6)

A 2D slot machine prototype built in Unity 6 (`6000.6.0f1`, URP 2D) as an internship selection assignment for **UnderpinServices**.

## Overview

The player starts with an initial coin balance, pulls the 2D slot machine lever to choose a bet (`500`, `100`, `50`, or `All in`), and spins three independent reels. Each reel accelerates, holds a fast spin speed, decelerates, and stops sequentially from left to right by recycling symbol sprites across fixed display slots. Rewards are awarded based on matching symbols on the center row, with a restart option appearing when the balance reaches zero.

## Features

- **Three-Reel Spin Animation**: Coroutine-driven reel rolling with configurable acceleration, steady spin, deceleration, and sequential left-to-right stopping.
- **Interactive 2D Lever**: Uses the Unity Input System and `Collider2D` hit detection to open the bet menu and animate the lever pull.
- **Betting and Payouts**: Supports `500`, `100`, `50`, and `All in` bets, disables unaffordable options, awards `5x` for 3 matching center symbols and `2x` for 2 matching symbols, and reveals a Restart button at `0` balance.
- **Audio Feedback**: Looping background music, looping reeling audio during spins, and one-shot sound effects for placing bets, jackpots, pairs, and losses.

## Scripts (`Assets/Scripts/`)

- `SlotReel.cs` - Animates an individual reel by recycling symbol sprites across fixed `SpriteRenderer` slots and landing on predetermined symbols.
- `SlotMachineController.cs` - Generates spin outcomes, starts all three reels with staggered stop durations, and evaluates center-row matches.
- `SlotLever.cs` - Detects pointer input on the lever collider and switches between default and pulled sprites/positions.
- `BetManager.cs` - Manages player balance, bet selection UI, reward payouts, and game restart state.
- `AudioManager.cs` - Plays looping background music, spin reeling audio, and outcome sound effects via dedicated `AudioSource` components.

## WebBuild

Web build of the project is available on the folder named Build

1. Start a local HTTP server of the build folder from the terminal:

   paste this in the terminal: python -m http.server 8000

2. Open your browser and navigate to:

   http://localhost:8000

### Note
Do not open the index.html file directly, as Unity WebGL
requires an HTTP server to load its game files correctly.

To stop the server, press Ctrl+C in the terminal.

## Built With

- Unity `6000.6.0f1` (2D URP)
- C#
- Unity Input System (`com.unity.inputsystem`)
- TextMeshPro (`com.unity.ugui`)

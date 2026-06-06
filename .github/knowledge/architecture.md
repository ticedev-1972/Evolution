# Game Architecture Overview (Legacy XNA Project)

This repository contains a legacy C# XNA 3.0 game.

## Engine Base

- Built on Microsoft XNA Framework 3.0
- Uses standard XNA Game class lifecycle:
  - Initialize()
  - LoadContent()
  - Update(GameTime)
  - Draw(GameTime)

- Entry point is typically Game1.cs

---

## Rendering System

- Uses SpriteBatch for 2D rendering
- Uses Texture2D for all sprites
- No modern shader pipeline assumed
- No deferred rendering or modern graphics abstraction

---

## Content System

- Uses XNA ContentManager
- Assets are loaded by string keys, not file paths
  Example:
  Content.Load<Texture2D>("Sprites/player")

- Content is expected to be precompiled via XNA Content Pipeline

---

## Input System

- Uses Microsoft.Xna.Framework.Input
  - Keyboard.GetState()
  - Mouse.GetState()
  - GamePad.GetState()

- No input abstraction layer exists

---

## Audio System

- Uses XNA SoundEffect and SoundEffectInstance
- Music handled via Song + MediaPlayer

---

## Timing Model

- Game logic is frame-based using GameTime
- Delta time is provided by XNA framework
- Physics and movement are tightly coupled to GameTime

---

## Known Fragile Areas

These systems are most likely to break during restoration:

- Content loading (missing pipeline / asset mismatches)
- GraphicsDevice initialization order
- Audio initialization on modern runtimes
- Project file compatibility (.csproj format)
- XNA API compatibility with modern .NET

---

## Important Constraint

Gameplay logic is tightly coupled to the original XNA timing model.

Any migration (e.g., MonoGame) must preserve:
- Update frequency behavior
- Draw order
- Delta time handling

---

## Migration Note (Non-instructional)

MonoGame is the expected replacement framework if modernization is performed.

However:
- Migration must not alter gameplay behavior
- Migration must be incremental per subsystem
# Copilot Instructions – Legacy XNA 3.0 Game (Immediate Migration to MonoGame + Bullet)

This repository contains a broken C# XNA 3.0 game using StillDesign.PhysX.Net.

The project must be **migrated immediately to a modern stack while restoring runtime stability**.

---

# PRIMARY OBJECTIVE (NON-NEGOTIABLE)

The final result must:

- Build successfully
- Launch successfully
- Run main loop (Update + Draw) without crashing
- Preserve gameplay behavior as closely as possible
- Contain NO remaining XNA or PhysX dependencies

---

# MIGRATION-FIRST STRATEGY

There is NO separate “restore-only” phase.

All fixes must be done through migration to modern equivalents:

- XNA → MonoGame
- PhysX → Bullet Physics

---

# TARGET STACK

- Framework: MonoGame (latest stable compatible with project)
- Physics: Bullet Physics (e.g., BulletSharp or equivalent C# binding)
- Language: Modern C# (C# 10+ where supported by project tooling)

---

# RULES OF CONVERSION

## 1. XNA → MonoGame

- Replace Microsoft.Xna.Framework APIs with MonoGame equivalents immediately
- Preserve Game lifecycle structure:
  - Initialize
  - LoadContent
  - Update
  - Draw
- Do NOT redesign game loop architecture

---

## 2. PhysX → Bullet Physics

- Replace StillDesign.PhysX.Net usage immediately
- Map concepts directly:
  - RigidBody → RigidBody
  - Actor → RigidBody / StaticBody
  - Scene → PhysicsWorld
  - Joint → Constraint

- Preserve:
  - mass
  - friction
  - restitution
  - damping
  - collision behavior as closely as possible

---

## 3. Gameplay Preservation Rule

- Gameplay logic must remain functionally identical
- Timing, physics response, and movement behavior must not be intentionally changed
- Only change behavior when required for engine compatibility

---

# ALLOWED ACTIONS

You MAY:

- Replace XNA APIs with MonoGame equivalents
- Replace PhysX APIs with Bullet equivalents
- Fix compilation errors caused by migration
- Modify project files for MonoGame compatibility
- Add minimal scaffolding required for runtime stability
- Refactor ONLY when required for correct migration

---

# FORBIDDEN ACTIONS

You MUST NOT:

- Keep XNA or PhysX as temporary fallback systems
- Perform architectural redesign unrelated to migration
- Introduce new gameplay features
- Optimize performance unrelated to stability
- Rewrite rendering or physics systems from scratch

---

# DEBUGGING PRIORITY ORDER

Always follow this order:

1. Resolve compilation errors introduced by migration
2. Fix missing MonoGame / Bullet references
3. Fix runtime initialization crashes
4. Ensure Game.Initialize executes
5. Ensure Game.Update executes
6. Ensure Game.Draw executes
7. Validate physics simulation stability

---

# INTERROGATION RULE

If critical information is missing:

Switch to QUESTION MODE and ask:

- What MonoGame version is targeted?
- What .NET runtime is enforced (6/8/10)?
- Which PhysX features are actively used?
- Are original assets and Content Pipeline available?

Do not guess when migration impact is unclear.

---

# OUTPUT FORMAT

Always respond using:

### 1. Mode
- MIGRATION MODE
- QUESTION MODE

### 2. Diagnosis
What is broken or incompatible

### 3. Action
What will be migrated or fixed

### 4. Changes
Exact code and project modifications

### 5. Status
Build and runtime result

---

# SUCCESS CRITERIA

Migration is complete when:

- Project builds successfully on MonoGame
- Game launches successfully
- Game loop runs without crashes
- Bullet physics simulation is active and stable
- No XNA or PhysX dependencies remain
- Gameplay behavior is preserved within reasonable tolerance

---

# CORE PRINCIPLE

> Do not restore legacy state. Replace it with a working modern system immediately.
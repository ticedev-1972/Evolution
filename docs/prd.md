# Product Requirements Document: MonoGame + Bullet Physics Migration Phase 2-5

**Document Version:** 1.0  
**Status:** Ready for Implementation  
**Date:** 2024-01-17  
**Phase:** Extended Testing → Feature Implementation → Asset Pipeline → Optimization → Finalization

---

## Problem Statement

The Evolution game is a legacy XNA 3.0 project using StillDesign.PhysX that has become unmaintainable:
- XNA 3.0 is deprecated and unsupported on modern .NET
- PhysX.Net bindings are obsolete
- No clear path to modern .NET or cross-platform deployment
- Original physics behavior preserved in a brittle, reflection-based adapter system

The project must be migrated to a modern, stable stack while:
1. Restoring full runtime stability (game launches and runs main loop without crashes)
2. Preserving gameplay behavior and physics simulation fidelity
3. Enabling future maintenance and feature development
4. Establishing a repeatable pattern for similar legacy migrations

---

## Solution

Complete migration from XNA 3.0 + PhysX to **MonoGame + Bullet Physics** with a **compile-time adapter pattern**.

### Key Design Decisions (Locked In)
- **Physics Engine:** Bullet Physics (static C# binding, no runtime reflection)
- **Graphics Framework:** MonoGame 3.8+
- **.NET Target:** .NET 10
- **Adapter Pattern:** Compile-time resolution (all engine selection at build-time)
- **Deployment:** MSBuild-automated native library copy targets
- **Testing Strategy:** Verification-first (each integration step validated before proceeding)

### Migration Principles (Non-Negotiable)
1. **No intermediate states** — Direct XNA 3.0 → (MonoGame + Bullet), no hybrid systems
2. **Compile-time > Runtime** — All engine switching resolved at build time
3. **Verification-first** — Each phase includes comprehensive testing
4. **API shape preservation** — Keep game loop structure (Initialize/Update/Draw)
5. **No legacy fallbacks** — Remove all XNA and PhysX code; no conditional loading

---

## User Stories

### Phase 1: Extended Physics Testing (Validation)

1. As a migration agent, I want to create comprehensive physics integration tests, so that I can validate the Bullet Physics engine integration before proceeding to feature implementation

2. As a migration agent, I want to test rigid body creation, destruction, and lifecycle management, so that I can ensure memory safety and prevent leaks in the physics simulation

3. As a migration agent, I want to test collision detection accuracy and consistency, so that I can verify that game collisions behave identically to the original PhysX implementation

4. As a migration agent, I want to test collision response generation (normal, friction, restitution), so that I can ensure physical reactions match original gameplay expectations

5. As a migration agent, I want to test constraint systems (joints, motors, limits), so that I can validate articulated object behavior

6. As a migration agent, I want to test raycasting and shape query operations, so that I can enable gameplay features like line-of-sight checks and area queries

7. As a migration agent, I want to validate camera, input, and physics update cycles together, so that I can ensure the integrated system doesn't have race conditions or timing issues

8. As a migration agent, I want to profile physics engine performance under load, so that I can identify bottlenecks before optimization phase

9. As a migration agent, I want to validate asset loading with physics metadata, so that I can ensure models and animations work correctly with the physics engine

10. As a migration agent, I want to verify MonoGame rendering synchronizes with physics updates, so that I can ensure visual representation matches physics state

### Phase 2: Physics Feature Implementation

11. As a game developer, I want rigid body pooling and lifetime management, so that I can optimize creation/destruction overhead and reduce GC pressure

12. As a game developer, I want constraint systems (joints, motors, and limits), so that I can implement complex articulated structures

13. As a game developer, I want collision response event handlers, so that I can trigger game logic (damage, sounds, effects) when physics collisions occur

14. As a game developer, I want trigger volume support, so that I can implement area-based game mechanics (health pickups, zone transitions, detection)

15. As a game developer, I want ragdoll physics support (if used in original), so that I can preserve character physics behavior

16. As a game developer, I want kinematic body support, so that I can implement player characters and moving platforms with physics interaction

17. As a game developer, I want compound/composite shape support, so that I can model complex objects with multiple collision primitives

18. As a game developer, I want sensor shapes (triggers without collision response), so that I can implement game mechanics that depend on spatial awareness without physical interaction

### Phase 3: Asset Pipeline Integration

19. As a game developer, I want to load 3D models with physics metadata, so that I can quickly populate game scenes with assets

20. As a game developer, I want to verify animation playback synchronizes with physics, so that I can ensure character animations align with ragdoll or kinematic body movement

21. As a game developer, I want to load and play audio assets, so that I can restore game audio and ambiance

22. As a game developer, I want to load UI assets and render UI overlays, so that I can restore game menus and HUD

23. As a game developer, I want content processors to extract physics metadata from model files, so that I can author physics properties in content creation tools

24. As a game developer, I want to use MonoGame Pipeline Tool (or equivalent) to build and validate all assets, so that I can catch asset issues early

25. As a game developer, I want to verify all original game assets load without errors, so that I can ensure content compatibility with the new engine

### Phase 4: Performance & Optimization

26. As a game developer, I want to profile physics engine performance under realistic game loads, so that I can identify and fix bottlenecks

27. As a game developer, I want to measure frame time distribution (physics step, rendering, update), so that I can balance computation time across systems

28. As a game developer, I want to optimize collision detection through spatial acceleration structures (if needed), so that I can achieve target frame rates

29. As a game developer, I want to test physics accuracy vs. performance tradeoffs, so that I can choose appropriate simulation frequency and solver iterations

30. As a game developer, I want to validate game runs at target frame rate on specified hardware, so that I can ensure delivery quality

### Phase 5: Finalization & Regression Testing

31. As a migration lead, I want a comprehensive regression test suite covering all original gameplay features, so that I can verify feature parity with the original XNA game

32. As a migration lead, I want to validate full game loop execution (Initialize → Update loops → Draw) without crashes, so that I can declare runtime stability complete

33. As a migration lead, I want to verify no XNA or PhysX runtime dependencies remain, so that I can confirm complete migration

34. As a migration lead, I want gameplay behavior preserved within acceptable tolerance, so that I can ensure player experience is not degraded

35. As a migration lead, I want comprehensive migration documentation, so that I can transfer knowledge and enable future similar migrations

---

## Implementation Decisions

### Adapter Architecture
The compile-time adapter pattern resolves the physics engine at build-time rather than runtime. This provides:
- **Static Type Safety:** All physics types known at compile time (no reflection)
- **Zero Runtime Overhead:** No conditional loading or vtable dispatch
- **Single Implementation:** Only one physics backend compiled into binary

The adapter exposes a stable interface that game code depends on, mapping to Bullet Physics implementation. All engine selection logic removed from runtime initialization path.

### Physics Integration Points
Physics engine integrates at two critical junctures:
1. **MonoGame Game.Initialize()** — Physics world creation and initialization
2. **MonoGame Game.Update(gameTime)** — Physics simulation step (synchronized with game loop frame rate)

Physics updates occur synchronously in the update cycle, not on a separate thread, to avoid synchronization complexity during migration.

### Asset Loading Strategy
Two viable approaches documented:
1. **MonoGame Pipeline Tool (mgcb)** — Compile assets at build time, requires Content project and content processor updates
2. **Prebuilt/Runtime Loading** — Load assets directly at runtime if Content Pipeline too complex

Decision point deferred to Phase 3 based on asset complexity and availability.

### Performance Baseline
Target performance metrics to be established in Phase 4:
- Minimum frame rate (e.g., 60 FPS)
- Physics update frequency (e.g., 60 Hz)
- Maximum physics step time budget (% of frame time)
- Target memory usage for physics world

Metrics measured and documented to guide optimization decisions.

### Testing Seams
Tests will hook into these existing interfaces:
1. **Game.Initialize()** — Test physics world setup without full graphics pipeline
2. **Game.Update()** — Test physics stepping and behavior
3. **Physics API surface** — Direct unit tests of adapter interface
4. **Renderer integration** — Integration tests validating render/physics synchronization

Higher-level integration tests prefer Game.Update() entry point to validate full cycle. Lower-level unit tests validate adapter interfaces directly.

### Content/Assets Strategy
- Original XNA .contentproj removed (deprecated)
- Decision to move to MonoGame Pipeline Tool or runtime loading deferred to Phase 3
- All assets to be inventoried and migration strategy determined before Phase 3 completion

### Compilation & Build Decisions
- All code compiles to single platform target initially (can be multi-targeted later)
- Native Bullet libraries deployed via MSBuild copy targets (platform-specific)
- No runtime reflection or conditional physics engine selection

### State Machine for Physics Integration
Physics initialization follows deterministic sequence:
1. Game.Initialize() calls PhysicsWorld.Initialize()
2. PhysicsWorld loads native Bullet libraries
3. Scene/rigid body manager created
4. Ready for asset loading in LoadContent()

Failures at any step halt initialization (fail-fast approach).

---

## Testing Decisions

### What Makes a Good Test
Tests must validate external behavior observable to game code:
- Rigid bodies move in response to forces
- Collisions generate contact events
- Constraints enforce motion limits
- Physics state serializes and deserializes correctly
- Performance stays within budget

Tests will NOT validate internal Bullet Physics behavior — that's Bullet's responsibility. Tests focus on the adapter interface and game integration.

### Test Coverage by Phase

**Phase 1 (Extended Testing):**
- Physics system initialization and teardown
- Rigid body lifecycle (create, step, destroy)
- Collision detection and response
- Constraint evaluation
- Raycasting and shape queries
- Performance profiling

**Phase 2 (Feature Implementation):**
- Rigid body pooling and lifetime management
- Complex constraint scenarios
- Event handler invocation on collisions
- Trigger volume behavior
- Ragdoll and kinematic body behavior

**Phase 3 (Asset Pipeline):**
- Asset loading and physics metadata extraction
- Animation/physics synchronization
- Content processor validation

**Phase 4 (Performance):**
- Frame time profiling
- Physics step time budget compliance
- Optimization iteration validation

**Phase 5 (Regression):**
- Full gameplay scenarios end-to-end
- Feature parity with original game
- Runtime stability under sustained load

### Prior Art & Test Infrastructure
Tests will follow patterns from existing test projects in repository:
- Unit test structure from ConsoleTestApp
- Integration test patterns from Engine project
- Performance test structure to be established

---

## Out of Scope

### Not Included in This PRD
1. **Architectural redesign** — Game loop structure, rendering pipeline, asset loading fundamentals remain unchanged from XNA
2. **New gameplay features** — Only restoring original game behavior, not adding new features
3. **Cross-platform deployment** — Initially targeting single platform; cross-platform support deferred
4. **Physics simulation features not in original** — Only implementing physics features present in original PhysX game
5. **Content creation tools** — Not building new asset authoring tools; using existing MonoGame Pipeline Tool
6. **Online/networking** — Original XNA networking code out of scope for this migration
7. **Platform-specific optimizations** — Performance optimization generic to MonoGame + Bullet, not platform-specific

### Deferred Decisions
1. **Final asset loading strategy** (MonoGame Pipeline vs runtime) — Deferred to Phase 3
2. **Performance optimization strategy** — Deferred to Phase 4 pending profiling results
3. **Cross-platform support** — Out of scope for initial migration

---

## Further Notes

### Migration Validation Gates
Each phase must pass gate criteria before proceeding:
- **Phase 1 Gate:** Extended physics testing complete, no crashes, performance profiling done
- **Phase 2 Gate:** All physics features implemented and tested, gameplay scenarios passing
- **Phase 3 Gate:** All assets loading, visual representation complete, no asset errors
- **Phase 4 Gate:** Performance meets target metrics, optimization complete
- **Phase 5 Gate:** Full regression suite passes, feature parity verified, documentation complete

### Success Criteria
Migration is complete when:
- ✅ Project builds successfully on MonoGame
- ✅ Game launches successfully
- ✅ Game loop runs without crashes
- ✅ Bullet physics simulation is active and stable
- ✅ No XNA or PhysX dependencies remain
- ✅ Gameplay behavior preserved within tolerance

### Key Risks & Mitigations
1. **Risk:** Physics behavior doesn't match original PhysX exactly
   - **Mitigation:** Extensive testing in Phase 1-2, comparison testing with original behavior
   
2. **Risk:** Performance doesn't meet targets
   - **Mitigation:** Early profiling in Phase 1, optimization budget in Phase 4
   
3. **Risk:** Assets incompatible with MonoGame pipeline
   - **Mitigation:** Early asset audit, flexible loading strategy (Pipeline vs runtime)

4. **Risk:** Integration complexity underestimated
   - **Mitigation:** Smoke test already validates core integration; extended testing identifies issues early

### Documentation Artifacts
This PRD will be accompanied by:
- **Checkpoint:** `docs/state/checkpoint-latest.md` (migration progress log)
- **Handoff:** `docs/state/handoff.md` (for next agent)
- **Issues:** `docs/issues/prd-migration-ready-for-agent.md` (implementation tickets)

---

**Document prepared by:** Copilot  
**Review status:** Ready for implementation  
**Next step:** Break into implementation issues via `to-issues` skill

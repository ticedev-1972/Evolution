### Mode
MIGRATION MODE

### Diagnosis
Repository contains an old XNA 3.0 C# game (Code\Evolution.sln) that references StillDesign.PhysX.Net and XNA APIs. The solution targets legacy frameworks and will not build or run on a modern MonoGame + Bullet stack without migration. Current status: not yet built in this session.

### Action
Perform immediate migration to MonoGame and Bullet Physics following the repository's Copilot instructions. Prioritize restoring a working build and stable runtime loop (Initialize → LoadContent → Update → Draw) with physics replaced by Bullet equivalents.

### Changes
Planned high-level changes (to be implemented as discrete todos below):
- Replace Microsoft.Xna.Framework references with MonoGame equivalents in all projects.
- Remove StillDesign.PhysX.Net usages and replace with Bullet bindings (e.g., BulletSharp) mapping RigidBody, Scene, and Joints to Bullet counterparts.
- Update project/solution files to target a compatible .NET SDK/runtime and reference MonoGame and Bullet NuGet packages.
- Add minimal scaffolding to ensure Game.Initialize, LoadContent, Update, Draw run without crashes (stub content pipeline if necessary).
- Retain game loop and gameplay logic; only adapt API calls and types for compatibility.

### Status
Build not yet attempted. Next action: run a solution build to capture current compile/runtime state.

---

# Prioritized TODOs (next migration steps)

1. Update solution configuration and target framework (high priority, 1-2d)
   - Change project files to target .NET 6/8 (or framework supported by MonoGame templates available in environment).
   - Ensure solution builds with MSBuild/dotnet.

2. Add MonoGame and Bullet bindings (high priority, 1d)
   - Add MonoGame.Framework.DesktopGL (or appropriate) via NuGet to projects that reference XNA.
   - Add BulletSharp (or alternative) NuGet package and create a PhysicsWorld wrapper.

3. Replace XNA references (high priority, 2-3d)
   - In all source files, replace using Microsoft.Xna.Framework; and related types (Game, GraphicsDeviceManager, SpriteBatch, Texture2D, GameTime) with MonoGame equivalents.
   - Preserve Game lifecycle methods (Initialize, LoadContent, Update, Draw) and timing (GameTime.ElapsedGameTime).

4. Replace PhysX usage with Bullet (high priority, 3-5d)
   - Introduce a compatibility layer that maps PhysX Actor/RigidBody/Scene calls to BulletRigidBody/CollisionWorld steps.
   - Port configuration for mass, friction, restitution, damping, and constraints.

5. Fix content pipeline and assets (medium priority, 2-4d)
   - If original XNB assets are present, convert or re-import into MonoGame content pipeline.
   - Create minimal placeholder assets if originals are unavailable to allow the game to run.

6. Resolve remaining compilation errors (medium priority, ongoing)
   - Iterate build-fix cycles until compilation succeeds.

7. Runtime stability verification (high priority after build)
   - Ensure Game.Initialize runs, then Update, then Draw without crashes.
   - Verify Bullet physics steps and object behavior.

8. Gameplay validation and tuning (low priority)
   - Adjust physics parameters to match original behavior where necessary.

9. Final cleanup (low priority)
   - Remove any remaining XNA or PhysX references, update docs, and add migration notes.

---

# Notes
- If critical information (target MonoGame version or .NET runtime) is not available, switch to QUESTION MODE to ask for clarification before proceeding with invasive changes.
- This plan follows the repository's Copilot instructions: immediate migration (no temporary fallback) and preserving game loop structure.

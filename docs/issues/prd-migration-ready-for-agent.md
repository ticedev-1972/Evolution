Title: Migrate Evolution from XNA/PhysX to MonoGame/Bullet
Labels: ready-for-agent, migration, mono-game

Summary:
This issue tracks the migration of the Evolution project from XNA 3.0 + StillDesign.PhysX to MonoGame + a Bullet physics binding. The full Product Requirements Document (PRD) is in docs/prd.md.

Key artifacts:
- PRD: docs/prd.md
- Checkpoint: docs/state/checkpoint-latest.md
- Handoff: docs/state/handoff.md
- Current shim: Code/Engine/PhysXShim.cs

Next steps (high priority):
1. Run the game locally (dotnet run) to surface runtime gaps.
2. Expand PhysXShim incrementally for missing runtime calls observed.
3. Add Bullet binding (recommendation: BulletSharpPInvoke) and implement adapter mapping shim calls to Bullet runtime.
4. Migrate assets via MonoGame Pipeline Tool (mgcb) and restore Content references.

Acceptance criteria:
- Project builds on .NET 10
- Game launches and runs Update+Draw without crashing
- Physics simulation active and stable via Bullet adapter

Co-authored-by: Copilot <223556219+Copilot@users.noreply.github.com>

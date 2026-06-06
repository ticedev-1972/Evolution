# Bullet Physics Integration Rules (MonoGame 3D Migration)

This repository uses Bullet Physics (via C# bindings such as BulletSharp) as the replacement for legacy XNA PhysX (StillDesign.PhysX.Net).

Physics is a **critical gameplay system** and must be migrated carefully without altering game behavior.

---

# PRIMARY PRINCIPLE

> Physics behavior must remain as close as possible to the original PhysX-based simulation.

Do NOT treat this as a redesign.

---

# ENGINE CONTEXT

- Legacy: XNA 3.0 + PhysX (StillDesign.PhysX.Net 0.10.2.0)
- Target: MonoGame + Bullet Physics
- Physics is tightly coupled to game timing and update loop

---

# ALLOWED USAGE OF BULLET PHYSICS

You MAY use Bullet Physics for:

- Rigid body simulation
- Collision detection (AABB, mesh, convex hull)
- Constraints / joints (equivalent to PhysX joints)
- Triggers / ghost objects
- Gravity and force simulation

---

# FORBIDDEN ACTIONS

You MUST NOT:

- Change gameplay rules during migration
- Modify physics timestep behavior without explicit need
- Replace physics with simplified placeholder logic
- Refactor rendering or game architecture as part of physics migration
- Change coordinate system conventions unless required by engine binding

---

# TIMESTEP RULE (CRITICAL)

Physics simulation must remain stable and deterministic.

- Physics step must align with GameTime-based update loop
- Do NOT introduce arbitrary fixed timestep changes unless already present in legacy code
- Preserve existing update frequency behavior from XNA

---

# MIGRATION STRATEGY (IMPORTANT)

When replacing PhysX systems:

## Step 1 — Identify equivalence
Map PhysX concepts to Bullet equivalents:

- RigidDynamic → RigidBody
- StaticActor → Static RigidBody
- Shape → CollisionShape
- Scene → DynamicsWorld
- Joint → Constraint

## Step 2 — Preserve behavior first
- Match mass, friction, restitution values as closely as possible
- Preserve object initial positions and velocities exactly

## Step 3 — Incremental replacement
- Replace physics objects one subsystem at a time
- Validate game still runs after each subsystem migration

---

# INTEGRATION RULES

## Physics ↔ Game Loop

- Physics step MUST occur inside Game.Update()
- Rendering MUST NOT affect physics state
- Physics MUST NOT depend on Draw()

---

## Object Synchronization Rule

- Physics engine is the source of truth for transforms
- Rendering only reads physics transforms
- Do NOT create dual authoritative movement systems

---

## Collision Handling

- Preserve original collision intent (blocking vs trigger)
- Do not convert collisions into gameplay changes
- Do not “fix” level design issues during migration

---

# DEBUGGING PRIORITY

When issues occur:

1. Verify physics world initialization
2. Verify rigid body registration
3. Verify timestep consistency
4. Verify collision shape correctness
5. Verify transform synchronization to rendering

---

# SUCCESS CRITERIA

Migration is successful when:

- Objects fall, collide, and respond similarly to original PhysX behavior
- No unexpected tunneling or separation changes
- Game loop stability is preserved
- No gameplay logic has been modified

---

# CORE PRINCIPLE

> “Match behavior first. Improve architecture later.”
using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
#if USE_BULLET
using BulletSharp;
using BulletSharp.Math;
#endif

namespace EnginePhysics
{
    // Minimal Bullet adapter providing an entrypoint to the Bullet runtime.
    // This maps compile-time Actor shim instances to Bullet RigidBody objects.
    public class BulletAdapter : IDisposable
    {
#if USE_BULLET
        // Compile-time BulletSharp adapter
        private DefaultCollisionConfiguration _collisionConfig;
        private CollisionDispatcher _dispatcher;
        private DbvtBroadphase _broadphase;
        private SequentialImpulseConstraintSolver _solver;
        private DiscreteDynamicsWorld _world;

        private readonly Dictionary<StillDesign.PhysX.Actor, RigidBody> _map = new();

        public void Initialize(Microsoft.Xna.Framework.Vector3 gravity)
        {
            try
            {
                _collisionConfig = new DefaultCollisionConfiguration();
                _dispatcher = new CollisionDispatcher(_collisionConfig);
                _broadphase = new DbvtBroadphase();
                _solver = new SequentialImpulseConstraintSolver();
                _world = new DiscreteDynamicsWorld(_dispatcher, _broadphase, _solver, _collisionConfig);

                _world.Gravity = new BulletSharp.Math.Vector3(gravity.X, gravity.Y, gravity.Z);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("[BulletAdapter] Initialize exception: " + ex);
                _world = null;
            }
        }

        public void StepSimulation(float dt)
        {
            if (_world == null) return;
            _world.StepSimulation(dt);
            SyncBodiesToActors();
        }

        public void RegisterActor(StillDesign.PhysX.Actor actor)
        {
            if (_world == null || _map.ContainsKey(actor)) return;

            // simple sphere placeholder
            CollisionShape shape = new SphereShape(1f);
            var mass = Math.Max(0f, actor.Mass);
            var localInertia = BulletSharp.Math.Vector3.Zero;
            if (mass > 0f)
            {
                localInertia = new BulletSharp.Math.Vector3(0f, 0f, 0f);
                shape.CalculateLocalInertia(mass, out localInertia);
            }

            var startTransform = BulletSharp.Math.Matrix.Translation(actor.GlobalPosition.X, actor.GlobalPosition.Y, actor.GlobalPosition.Z);
            var motionState = new DefaultMotionState(startTransform);
            var rbInfo = new RigidBodyConstructionInfo(mass, motionState, shape, localInertia);
            var body = new RigidBody(rbInfo);

            _world.AddRigidBody(body);
            _map[actor] = body;
        }

        public void ApplyForce(StillDesign.PhysX.Actor actor, Microsoft.Xna.Framework.Vector3 force)
        {
            if (!_map.TryGetValue(actor, out var body)) return;
            body.ApplyCentralForce(new BulletSharp.Math.Vector3(force.X, force.Y, force.Z));
        }

        private void SyncBodiesToActors()
        {
            foreach (var kv in _map)
            {
                var actor = kv.Key;
                var body = kv.Value;
                var transform = body.WorldTransform;
                float x = transform.M41;
                float y = transform.M42;
                float z = transform.M43;
                actor.GlobalPosition = new Microsoft.Xna.Framework.Vector3(x, y, z);
                actor.GlobalPose = Microsoft.Xna.Framework.Matrix.CreateTranslation(actor.GlobalPosition);
            }
        }

#else
        // Fallback no-op implementation when Bullet is not enabled at compile time.
        public void Initialize(Microsoft.Xna.Framework.Vector3 gravity) { }
        public void StepSimulation(float dt) { }
        public void RegisterActor(StillDesign.PhysX.Actor actor) { }
        public void ApplyForce(StillDesign.PhysX.Actor actor, Microsoft.Xna.Framework.Vector3 force) { }
#endif

        public void Dispose()
        {
#if USE_BULLET
            if (_world != null)
            {
                foreach (var body in _map.Values)
                {
                    _world.RemoveRigidBody(body);
                    body.MotionState?.Dispose();
                    body.Dispose();
                }
                _map.Clear();

                _world.Dispose();
                _solver.Dispose();
                _broadphase.Dispose();
                _dispatcher.Dispose();
                _collisionConfig.Dispose();

                _world = null;
            }
#endif
        }
    }
}








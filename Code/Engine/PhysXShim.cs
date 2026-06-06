using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace StillDesign.PhysX
{
    public enum SimulationType { Software }

    public enum PhysicsParameter { VisualizationScale, VisualizeCollisionShapes, VisualizeClothMesh, VisualizeJointLocalAxes, VisualizeJointLimits, VisualizeFluidPosition, VisualizeFluidEmitters, VisualizeForceFields, VisualizeSoftBodyMesh }
    public enum SimulationStatus { RigidBodyFinished }

    public class CoreDescription { }
    public class SceneDescription { public SimulationType SimulationType; public Vector3 Gravity; public bool GroundPlaneEnabled; }

    public class UserOutputStream { public virtual void Print(string message) { } public virtual AssertResponse ReportAssertionViolation(string message, string file, int lineNumber) { return AssertResponse.Continue; } public virtual void ReportError(ErrorCode errorCode, string message, string file, int lineNumber) { } }
    public enum AssertResponse { Continue = 0, Abort = 1 }
    public enum ErrorCode { Unknown = 0 }
    public class HardwareVersion { }
    public class RemoteDebuggerType { public void Connect(string address) { } }
    public class FoundationType { public RemoteDebuggerType RemoteDebugger { get; } = new RemoteDebuggerType(); }

    public class Core { public static HardwareVersion HardwareVersion => new HardwareVersion(); public FoundationType Foundation { get; } = new FoundationType(); public Core(CoreDescription desc, UserOutputStream output) { } public void SetParameter(PhysicsParameter param, double value) { } public void SetParameter(PhysicsParameter param, bool value) { } public Scene CreateScene(SceneDescription desc) { return new Scene(); } }

    // Contact/Trigger/Notify shims
    public enum ContactPairFlag { None = 0, All = -1 }
    public enum TriggerFlag { Enter = 1, Leave = 2, Stay = 4 }
    public class ContactPair { public Actor ActorA; public Actor ActorB; }
    public abstract class UserContactReport { public virtual void OnContactNotify(ContactPair pair, ContactPairFlag flags) { } }
    public abstract class UserNotify { public virtual bool OnSleep(Actor[] actors) { return true; } public virtual bool OnJointBreak(float f, Joint j) { return true; } public virtual bool OnWake(Actor[] actors) { return true; } }
    public abstract class UserTriggerReport { public virtual void OnTrigger(Shape triggerShape, Shape otherShape, TriggerFlag status) { } }

    public class Joint { }
    public class Shape { public Actor Actor { get; set; } }

    public abstract class Controller { public Actor Actor { get; } = new Actor(); }
    public class ControllerDescription { }
    public class CapsuleControllerDescription : ControllerDescription { public CapsuleControllerDescription(float radius, float height) { } }
    public class CapsuleController : Controller { }
    public class ControllerManager { private Scene _s; public ControllerManager(Scene s) { _s = s; } public Controller CreateController(ControllerDescription desc) { return new CapsuleController(); } }

    public class Scene
    {
        private List<Actor> _actors = new List<Actor>();
        public Actor[] Actors => _actors.ToArray();
        public UserContactReport UserContactReport { get; set; }
        public UserNotify UserNotify { get; set; }
        public UserTriggerReport UserTriggerReport { get; set; }

        public Actor CreateActor(ActorDescription desc)
        {
            var a = new Actor();
            if (desc.GlobalPose != null) a.GlobalPose = desc.GlobalPose.Value;
            if (desc.BodyDescription != null) a.Mass = desc.BodyDescription.Mass;
            _actors.Add(a);
            return a;
        }

        // Simple internal physics integrator to provide runtime behavior until a Bullet adapter is implemented
        public void Simulate(float dt)
        {
            if (dt <= 0f) return;
            foreach (var a in _actors)
            {
                if (a.Mass <= 0f) continue; // static objects

                // acceleration = gravity + accumulatedForce / mass
                var accel = this.Gravity + (a.AccumulatedForce / Math.Max(1e-6f, a.Mass));

                // integrate velocity
                a.Velocity += accel * dt;

                // simple linear damping
                a.Velocity *= Math.Max(0f, 1f - a.LinearDamping * dt);

                // integrate position
                a.GlobalPosition += a.Velocity * dt;

                // update GlobalPose to match position (no rotation emulation yet)
                var m = Matrix.CreateTranslation(a.GlobalPosition);
                a.GlobalPose = m;

                // clear forces
                a.AccumulatedForce = Vector3.Zero;
            }
        }

        public void FlushStream() { }
        public void FetchResults(SimulationStatus status, bool block) { }
        public DebugRenderable GetDebugRenderable() => new DebugRenderable();
        public void SetActorPairFlags(Actor a, Actor b, ContactPairFlag flags) { }
        public ControllerManager CreateControllerManager() => new ControllerManager(this);
        public void ShutdownWorkerThreads() { }
        public Vector3 Gravity { get; set; } = Vector3.Zero;
        public void Dispose() { }
    }

    public class DebugRenderable { public int PointCount => 0; public int LineCount => 0; public int TriangleCount => 0; public DebugPoint[] GetDebugPoints() => Array.Empty<DebugPoint>(); public DebugLine[] GetDebugLines() => Array.Empty<DebugLine>(); public DebugTriangle[] GetDebugTriangles() => Array.Empty<DebugTriangle>(); }
    public struct DebugPoint : IVertexType { public Vector3 Position; public Color Color; public VertexDeclaration VertexDeclaration => VertexPositionColor.VertexDeclaration; }
    public struct DebugLine { public Vector3 Point0, Point1; public int Color; }
    public struct DebugTriangle { public Vector3 Point0, Point1, Point2; public int Color; }

    public class BodyDescription { public float Mass = 0f; public BodyDescription() { } public BodyDescription(float mass) { Mass = mass; } }
    public class ShapeDescription { }
    public class SphereShapeDescription : ShapeDescription { public float Radius; public SphereShapeDescription(float r) { Radius = r; } }
    public class BoxShapeDescription : ShapeDescription { public float X, Y, Z; public BoxShapeDescription(float x, float y, float z) { X = x; Y = y; Z = z; } }

    public struct Pose { public Vector3 Position; public Vector3 Forward; public Vector3 Up; public Vector3 Right; public static Pose Identity => new Pose { Position = Vector3.Zero, Forward = Vector3.Forward, Up = Vector3.Up, Right = Vector3.Right }; }

    public class ActorDescription { public Matrix? GlobalPose; public BodyDescription BodyDescription; public List<ShapeDescription> Shapes = new List<ShapeDescription>(); }
    public enum ForceMode { SmoothImpulse, SmoothVelocityChange, Force }

    public class Actor
    {
        public string Name { get; set; } = string.Empty;
        public float LinearDamping { get; set; }
        public float AngularDamping { get; set; }
        public float SleepLinearVelocity { get; set; }
        public float Mass { get; set; }

        private Pose _pose = Pose.Identity;
        // Backwards-compatible Matrix-style GlobalPose used throughout original code
        public Matrix GlobalPose { get => Matrix.CreateTranslation(_pose.Position); set { var p = _pose; p.Position = value.Translation; _pose = p; } }
        public Vector3 GlobalPosition { get => _pose.Position; set { var p = _pose; p.Position = value; _pose = p; } }

        // simple physics state used by the internal integrator
        public Vector3 Velocity { get; set; } = Vector3.Zero;
        public Vector3 AccumulatedForce { get; set; } = Vector3.Zero;

        public Orientation GlobalOrientation { get; } = new Orientation();
        public void Dispose() { }
        public void AddForce(Vector3 f, ForceMode mode) { AccumulatedForce += f; }
        public void AddLocalTorque(Vector3 t, ForceMode mode) { /* no-op for now */ }
    }

    public class Orientation { public Vector3 Forward => Vector3.Forward; public Vector3 Backward => Vector3.Backward; public Vector3 Left => Vector3.Left; public Vector3 Right => Vector3.Right; public Vector3 Up => Vector3.Up; public Vector3 Down => Vector3.Down; }
}

using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace StillDesign.PhysX
{
    public enum SimulationType { Software }

    public enum PhysicsParameter
    {
        VisualizationScale,
        VisualizeCollisionShapes,
        VisualizeClothMesh,
        VisualizeJointLocalAxes,
        VisualizeJointLimits,
        VisualizeFluidPosition,
        VisualizeFluidEmitters,
        VisualizeForceFields,
        VisualizeSoftBodyMesh
    }

    public enum SimulationStatus { RigidBodyFinished }

    public class CoreDescription { }
    public class SceneDescription { public SimulationType SimulationType; public Vector3 Gravity; public bool GroundPlaneEnabled; }

    public class UserOutputStream
    {
        public virtual void Print(string message) { }
        public virtual AssertResponse ReportAssertionViolation(string message, string file, int lineNumber) { return AssertResponse.Continue; }
        public virtual void ReportError(ErrorCode errorCode, string message, string file, int lineNumber) { }
    }

    public enum AssertResponse { Continue = 0, Abort = 1 }
    public enum ErrorCode { Unknown = 0 }

    public class HardwareVersion { }

    public class RemoteDebuggerType { public void Connect(string address) { /* no-op for now */ } }
    public class FoundationType { public RemoteDebuggerType RemoteDebugger { get; } = new RemoteDebuggerType(); }

    public class Core
    {
        public static HardwareVersion HardwareVersion => new HardwareVersion();
        public FoundationType Foundation { get; } = new FoundationType();

        public Core(CoreDescription desc, UserOutputStream output) { /* initialize adapter or bridge to Bullet here */ }

        public void SetParameter(PhysicsParameter param, double value) { /* no-op */ }
        public void SetParameter(PhysicsParameter param, bool value) { /* no-op */ }

        public Scene CreateScene(SceneDescription desc) { return new Scene(); }
    }

    public class Scene
    {
        private List<Actor> _actors = new List<Actor>();

        public Actor CreateActor(ActorDescription desc)
        {
            var a = new Actor();
            if (desc.GlobalPose != null)
            {
                Matrix m = desc.GlobalPose.Value;
                a.GlobalPose = new Pose { Position = m.Translation, Forward = Vector3.Normalize(m.Forward), Up = Vector3.Normalize(m.Up), Right = Vector3.Normalize(m.Right) };
            }
            if (desc.BodyDescription != null) a.Mass = desc.BodyDescription.Mass;
            _actors.Add(a);
            return a;
        }

        public void Simulate(float dt) { /* no-op physics step */ }
        public void FlushStream() { }
        public void FetchResults(SimulationStatus status, bool block) { }

        public DebugRenderable GetDebugRenderable() { return new DebugRenderable(); }
    }

    public class DebugRenderable
    {
        public int PointCount => 0;
        public int LineCount => 0;
        public int TriangleCount => 0;
        public DebugPoint[] GetDebugPoints() => Array.Empty<DebugPoint>();
        public DebugLine[] GetDebugLines() => Array.Empty<DebugLine>();
        public DebugTriangle[] GetDebugTriangles() => Array.Empty<DebugTriangle>();
    }

    public struct DebugPoint : IVertexType { public Vector3 Position; public Color Color; public VertexDeclaration VertexDeclaration => VertexPositionColor.VertexDeclaration; }
    public struct DebugLine { public Vector3 Point0, Point1; public int Color; }
    public struct DebugTriangle { public Vector3 Point0, Point1, Point2; public int Color; }

    public class BodyDescription { public float Mass = 0f; public BodyDescription() { } public BodyDescription(float mass) { Mass = mass; } }
    public class ShapeDescription { }
    public class SphereShapeDescription : ShapeDescription { public float Radius; public SphereShapeDescription(float r) { Radius = r; } }
    public class BoxShapeDescription : ShapeDescription { public float X, Y, Z; public BoxShapeDescription(float x, float y, float z) { X = x; Y = y; Z = z; } }

    public struct Pose
    {
        public Vector3 Position;
        public Vector3 Forward;
        public Vector3 Up;
        public Vector3 Right;
n        public static Pose Identity => new Pose { Position = Vector3.Zero, Forward = Vector3.Forward, Up = Vector3.Up, Right = Vector3.Right };
    }

    public class ActorDescription
    {
        public Matrix? GlobalPose;
        public BodyDescription BodyDescription;
        public List<ShapeDescription> Shapes = new List<ShapeDescription>();
    }

    public enum ForceMode { SmoothImpulse }

    public class Actor
    {
        public string Name { get; set; }
        public float LinearDamping { get; set; }
        public float AngularDamping { get; set; }
        public float SleepLinearVelocity { get; set; }
        public float Mass { get; set; }
n        private Pose _pose = Pose.Identity;
        // Backwards-compatible Matrix-style GlobalPose used throughout original code
        public Matrix GlobalPose { get => Matrix.CreateTranslation(_pose.Position); set { var p = _pose; p.Position = value.Translation; _pose = p; } }
        public Vector3 GlobalPosition { get => _pose.Position; set { var p = _pose; p.Position = value; _pose = p; } }
n        public Orientation GlobalOrientation { get; } = new Orientation();
n        public void AddForce(Vector3 f, ForceMode mode) { /* no-op */ }
        public void AddLocalTorque(Vector3 t, ForceMode mode) { /* no-op */ }
    }
    }

    public class Orientation
    {
        public Vector3 Forward => Vector3.Forward;
        public Vector3 Backward => Vector3.Backward;
        public Vector3 Left => Vector3.Left;
        public Vector3 Right => Vector3.Right;
        public Vector3 Up => Vector3.Up;
        public Vector3 Down => Vector3.Down;
    }
}

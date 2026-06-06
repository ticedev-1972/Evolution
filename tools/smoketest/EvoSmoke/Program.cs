using System;
using Microsoft.Xna.Framework;
using EnginePhysics;
using StillDesign.PhysX;

class Program {
    static int Main() {
        try {
            var adapter = new BulletAdapter();
            adapter.Initialize(new Vector3(0, -9.81f, 0));

            var a1 = new Actor();
            a1.Mass = 1f;
            a1.GlobalPosition = new Vector3(0, 5, 0);

            var a2 = new Actor();
            a2.Mass = 1f;
            a2.GlobalPosition = new Vector3(0, 10, 0);

            adapter.RegisterActor(a1);
            adapter.RegisterActor(a2);

            for (int i = 0; i < 60; i++) {
                adapter.StepSimulation(1f / 60f);
            }

            Console.WriteLine($"Actor1 pos: {a1.GlobalPosition.X},{a1.GlobalPosition.Y},{a1.GlobalPosition.Z}");
            Console.WriteLine($"Actor2 pos: {a2.GlobalPosition.X},{a2.GlobalPosition.Y},{a2.GlobalPosition.Z}");

            adapter.Dispose();
            return 0;
        } catch (Exception ex) {
            Console.Error.WriteLine(ex.ToString());
            return 2;
        }
    }
}

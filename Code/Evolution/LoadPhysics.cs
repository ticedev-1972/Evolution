using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;

using StillDesign;
using StillDesign.PhysX;

namespace EvolutionDX
{
    /// <summary>
    /// This is the main type for your game
    /// </summary>
    public partial class Environment
    {
        /// <summary>Simple examples of all the PhysX bits running together</summary>
        public void LoadEnvironment()
        {
            // The ground plane (if created) should be the first actor                               
            _groundActor = _scene.Actors[0];
            _groundActor.Name = "Default Ground Plane";

            // a bunch of floats for the box where life spawns initially
            float _spawnMinX, _spawnMaxX, _spawnMinY, _spawnMaxY, _spawnMinZ, _spawnMaxZ, _spawnRndX, _spawnRndY, _spawnRndZ;
            _spawnMinX = EvoUtil.GetSetting(Setting.SpawnMinX, -25f);
            _spawnMaxX = EvoUtil.GetSetting(Setting.SpawnMaxX, 25f);
            _spawnMinY = EvoUtil.GetSetting(Setting.SpawnMinY, 50f);
            _spawnMaxY = EvoUtil.GetSetting(Setting.SpawnMaxY, 100f);
            _spawnMinZ = EvoUtil.GetSetting(Setting.SpawnMinZ, -25f);
            _spawnMaxZ = EvoUtil.GetSetting(Setting.SpawnMaxZ, 25f);

            #region Reports
            // Contact report
            // When the capsule actor hits the ground make it bounce by using the conact report

            BoxShapeDescription boxShapeDesc = new BoxShapeDescription(8f, 3f, 3f);

            for (int x = 0; x < _maxActors; x++)
            {
                _spawnRndX = EvoUtil.GetRandomFloat(_spawnMinX, _spawnMaxX);
                _spawnRndY = EvoUtil.GetRandomFloat(_spawnMinY, _spawnMaxY);
                _spawnRndZ = EvoUtil.GetRandomFloat(_spawnMinZ, _spawnMaxZ);

                ActorDescription actorDesc = new ActorDescription()
                {
                    GlobalPose = Matrix.CreateTranslation(_spawnRndX, _spawnRndY, _spawnRndZ),
                    BodyDescription = new BodyDescription(10.0f)
                };
                actorDesc.Shapes.Add(boxShapeDesc);
                EvolutionActor[x] = new Cell(_evolution, _myModel, x);
                EvolutionActorSorted[x] = EvolutionActor[x];
                EvolutionActorTemp[x] = EvolutionActor[x];
                EvolutionActor[x].PhysxActor = _scene.CreateActor(actorDesc);
                EvolutionActor[x].PhysxActor.Name = "cell " + x;
                EvolutionActor[x].PhysxActor.LinearDamping = 0.5f;
                EvolutionActor[x].PhysxActor.AngularDamping = 0.5f;
                EvolutionActor[x].PhysxActor.SleepLinearVelocity = 0.5f;

                // register with Bullet adapter if present
                _engine.Adapter?.RegisterActor(EvolutionActor[x].PhysxActor);

                // ground contact
                _scene.SetActorPairFlags(EvolutionActor[x].PhysxActor, _groundActor, ContactPairFlag.All);

                // switch on contact reports with the ground
                //_scene.UserContactReport = new ContactReport(this._evolution);
            }



            _scene.UserNotify = new Notify(_evolution);
            #endregion


            ControllerManager manager = _scene.CreateControllerManager();

            CapsuleControllerDescription boxControllerDesc = new CapsuleControllerDescription(4, 3);

            CapsuleController boxController = manager.CreateController(boxControllerDesc) as CapsuleController;

            boxController.Actor.Name = "BoxController";
        }
    }



    public class ContactReport : UserContactReport
    {
        private Evolution _demo;

        private List<ContactReportPair> _contactPairs;

        public ContactReport(Evolution demo)
        {
            _demo = demo;

            // Associate the pairs with a function
            _contactPairs = new List<ContactReportPair>();
            for (int x = 0; x < _demo.Environment.ActorCount; x++)
            {
                _contactPairs.Add(new ContactReportPair(_demo.Environment.EvolutionActor[x].PhysxActor, _demo.Environment.GroundActor, new ContactCallback(CapsuleAndGroundPlaneContact)));
            }
        }

        // PhysX calls OnContactNotify is the base class which you then provide the implementation for
        public override void OnContactNotify(ContactPair contactInformation, ContactPairFlag events)
        {
            Actor a = contactInformation.ActorA;
            Actor b = contactInformation.ActorB;

            // This shouldn't be O(n)
            foreach (ContactReportPair pair in _contactPairs)
            {
                if ((pair.A == a || pair.A == b) && (pair.B == a || pair.B == b))
                {
                    pair.Callback(a, b, events);
                }
            }
        }

        private void CapsuleAndGroundPlaneContact(Actor a, Actor b, ContactPairFlag events)
        {
            // The capsule hit the ground, add some bounce
            // Can be done with materials, but this just an example to demonstrate contact report
            /*
            if (a.Name == "Default Ground Plane") b.AddForce(new Vector3(0, 1, 0), ForceMode.SmoothVelocityChange);
            else a.AddForce(new Vector3(0, 1, 0), ForceMode.SmoothVelocityChange);
             */
        }
    }

    public class ContactReportPair
    {
        private Actor _a, _b;
        private ContactCallback _callback;

        public ContactReportPair(Actor a, Actor b, ContactCallback callback)
        {
            _a = a;
            _b = b;
            _callback = callback;
        }

        public Actor A
        {
            get
            {
                return _a;
            }
        }
        public Actor B
        {
            get
            {
                return _b;
            }
        }
        public ContactCallback Callback
        {
            get
            {
                return _callback;
            }
        }
    }

    public class Notify : UserNotify
    {
        public Notify(Evolution demo)
        {

        }

        public override bool OnSleep(Actor[] actors)
        {
            foreach (Actor actor in actors)
            {
               Console.WriteLine("Actor '{0}' Went to Sleep at {1}", actor.Name == null ? String.Empty : actor.Name, DateTime.Now.ToShortTimeString());
            }

            return true;
        }

        public override bool OnJointBreak(float breakingForce, Joint brokenJoint)
        {
            return true;
        }

        public override bool OnWake(Actor[] actors)
        {
            return true;
        }
    }

    public class TriggerReport : UserTriggerReport
    {
        public TriggerReport(Evolution demo)
        {

        }

        public override void OnTrigger(Shape triggerShape, Shape otherShape, TriggerFlag status)
        {
            // A trigger occured, just report the names the actors of the shapes that contacted
            Console.WriteLine(String.Format("'{0}' and '{1}' Triggered with Type '{2}'", triggerShape.Actor.Name, otherShape.Actor.Name, status));
        }
    }



}
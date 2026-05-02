using System;
using System.Threading;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.GamerServices;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using Microsoft.Xna.Framework.Net;
using Microsoft.Xna.Framework.Storage;
using StillDesign;
using StillDesign.PhysX;


namespace EvolutionDX
{

    [Serializable]
    public partial class Environment
    {

        private Evolution _evolution;
        private ContentManager _content;

        private Actor _groundActor;
        private int _maxActors;
        int numberofitemsdivisor = 6;
        int minimumsleep = 0;
        object sortlock = new object();

        bool running = true;

        private Effect pointLightMeshEffect;
        private Effect baseEffect;
        private PointLight[] lights;
        private int numLights;
        private int maxLights;
        private Matrix lightMeshWorld;
        private Model pointLightMesh;


        public IEvolutionActor[] EvolutionActor;
        public IEvolutionActor[] EvolutionActorSorted;
        public IEvolutionActor[] EvolutionActorTemp;
        private Model _myModel;
        public Engine _engine;
        private Scene _scene;
        private Core _core;
        private Matrix _srcMatrix;
        private bool _drawPhysx;
        private bool _moveCells;

        public Environment(Evolution evolution)
        {
            _evolution = evolution;
            _engine = new Engine(_evolution);
            _content = _evolution.Content;
        }

        public void Initialize()
        {
            _engine.Initalize();
            _core = _engine.Core;
            _scene = _engine.Scene;
            _engine.DeviceManager.PreferMultiSampling = true;
            _engine.DeviceManager.ApplyChanges();

            _srcMatrix = Matrix.CreateScale(0.1f, 0.1f, 0.1f);
            _maxActors = EvoUtil.GetSetting(Setting.MaxActors, 300);
            _drawPhysx = EvoUtil.GetSetting(Setting.DrawPhysx, false);
            _moveCells = EvoUtil.GetSetting(Setting.MoveCells, true);
            EvolutionActor = new Cell[_maxActors];
            EvolutionActorSorted = new Cell[_maxActors];
            EvolutionActorTemp = new Cell[_maxActors];
        }

        public void LoadContent()
        {
            _myModel = _content.Load<Model>(@"cell");
            _scene.Gravity = Vector3.Zero;

            baseEffect = _content.Load<Effect>("MaterialShader30");
            lights = new PointLight[8];

            maxLights = 8;
            numLights = 7;
            baseEffect.Parameters["numLights"].SetValue(numLights);

            GenerateRandomLights();

            pointLightMeshEffect = _content.Load<Effect>("PointLightMesh");
            pointLightMesh = _content.Load<Model>("SphereLowPoly");

            LoadEnvironment();
            StartSorting();
        }

        public void GenerateRandomLights()
        {
            for (int i = 0; i < lights.Length; i++)
            {
                //generate a "circle" of lights
                float theta = MathHelper.TwoPi * ((float)(i / 2) / (float)lights.Length)
                    + (MathHelper.Pi * i);
                Vector4 position = new Vector4(
                    8f * (float)Math.Sin(theta), 100, 8f * (float)Math.Cos(theta), 1.0f);


                //////////////////////////////////////////////////////////////
                // Example 1.4                                              //
                //                                                          //
                // The lights paramter is an arrray of light structures.    //
                // Each light structure coresponds to an individual light,  //
                // so an element in the array is associated with the new    //
                // PointLight instance.                                     //
                //////////////////////////////////////////////////////////////
                lights[i] = new PointLight(
                    position, baseEffect.Parameters["lights"].Elements[i]);

                //randomize the color, range, and power of the lights
                lights[i].Range =EvoUtil .GetRandomFloat ( 25f , 35f);
                lights[i].Falloff = EvoUtil.GetRandomFloat(2f, 6f);
                lights[i].Color = new Color(new Vector3(EvoUtil.GetRandomFloat(),EvoUtil.GetRandomFloat(),EvoUtil.GetRandomFloat()));
                    

              
            }

            // always set light 0 to pure white as a reference point
            lights[0].Color = Color.White;

        }


        public void UnloadContent()
        {
            for (int x = 0; x < _maxActors; x++)
            {
                EvolutionActor[x].Dispose();
            }
            _content.Dispose();
            _scene.Dispose();
        }

        public void Update(GameTime gameTime)
        {
            /*
             * push em around...*/
            if (_moveCells)
            {
                int _index = EvoUtil.GetRandomInt(_maxActors - 1);
                EvolutionActor[_index].PhysxActor.AddForce(
                    new Vector3(
                        EvoUtil.GetRandomFloat(-1000f, 1000f),
                        EvoUtil.GetRandomFloat(-1000f, 1000f),
                        EvoUtil.GetRandomFloat(-1000f, 1000f)),
                    ForceMode.Force);
            }
            // TODO: Add your update logic here

            KeyboardState kbState = Keyboard.GetState();

            // handle input for adding lights to the scene
            if  (kbState.IsKeyDown(Keys.Add))
            {
                numLights = ((numLights) % (maxLights)) + 1;
                baseEffect.Parameters["numLights"].SetValue(numLights);
            }


            // handle input for removing lights from the scene
            if (kbState.IsKeyDown(Keys.Subtract))
            {
                numLights = (numLights - 1);
                if (numLights < 1) numLights = maxLights;
                baseEffect.Parameters["numLights"].SetValue(numLights);
            }

            _engine.Update(gameTime);
        }


        //List<int> checklist=new List<int> ();

        public void Draw(GameTime gameTime)
        {
            //checklist.Clear();
            if (_drawPhysx ) _engine.Draw();

            DrawLights();
            lock (sortlock)
            {
                for (int x = 0; x < _maxActors; x++)
                {
                    EvolutionActor[x].DrawDistance = Vector3.Distance(EvolutionActor[x].PhysxActor.GlobalPosition, _engine.Camera.Position);
                    EvolutionActorSorted[x].Draw(gameTime);
                    //if (checklist.Contains(_actorsBackToFront[x].Index)) throw new ExecutionEngineException();
                    //checklist.Add(_actorsBackToFront[x].Index);
                }
            }
        }


        public void DrawLights()
        {
            ModelMesh mesh = pointLightMesh.Meshes[0];
            ModelMeshPart meshPart = mesh.MeshParts[0];

            
            _engine.DeviceManager.GraphicsDevice .Vertices[0].SetSource(
                 mesh.VertexBuffer, meshPart.StreamOffset, meshPart.VertexStride);
            _engine.DeviceManager.GraphicsDevice.VertexDeclaration = meshPart.VertexDeclaration;
            _engine.DeviceManager.GraphicsDevice.Indices = mesh.IndexBuffer;


            pointLightMeshEffect.Begin(SaveStateMode.None);
            pointLightMeshEffect.CurrentTechnique.Passes[0].Begin();


            for (int i = 0; i < numLights; i++)
            {
                lightMeshWorld.M41 = lights[i].Position.X;
                lightMeshWorld.M42 = lights[i].Position.Y;
                lightMeshWorld.M43 = lights[i].Position.Z;

                pointLightMeshEffect.Parameters["world"].SetValue(lightMeshWorld);
                pointLightMeshEffect.Parameters["lightColor"].SetValue(
                    lights[i].Color.ToVector4());
                pointLightMeshEffect.CommitChanges();

                _engine.DeviceManager.GraphicsDevice.DrawIndexedPrimitives(
                    PrimitiveType.TriangleList, meshPart.BaseVertex, 0,
                    meshPart.NumVertices, meshPart.StartIndex, meshPart.PrimitiveCount);

            }
            pointLightMeshEffect.CurrentTechnique.Passes[0].End();
            pointLightMeshEffect.End();
        }

        public void Exit()
        {
            running = false;
            _scene.ShutdownWorkerThreads();
        }

        #region Properties

        public Actor GroundActor
        {
            get
            {
                return _groundActor;
            }
        }

        #endregion

        public int ActorCount
        {
            get { return _maxActors; }
        }


        public void StartSorting()
        {
            Thread sorter = new Thread(SortLoop);
            sorter.IsBackground = true;
            sorter.Start();
        }

        void SortLoop()
        {
            string traceText = "Sort pass... ";
            int sleep = 200;
            int swapcount;
            //Thread.Sleep(100);
            IEvolutionActor titem;
            while (running)
            {
                swapcount = 0;

                for (int i = 0; i < _maxActors - 1; i++)
                {
                    if (EvolutionActorTemp[i].DrawDistance < EvolutionActorTemp[i + 1].DrawDistance)
                    {
                        swapcount++;
                        titem = EvolutionActorTemp[i];
                        EvolutionActorTemp[i] = EvolutionActorTemp[i + 1];
                        EvolutionActorTemp[i + 1] = titem;
                    }
                }

                sleep += ((_maxActors / numberofitemsdivisor) - swapcount);
                if (sleep < minimumsleep) sleep = minimumsleep;
                
                //System.Diagnostics.Trace.WriteLine(traceText + sleep);
                                
                lock (sortlock)
                {
                    IEvolutionActor[] titems = EvolutionActorSorted;
                    EvolutionActorSorted = EvolutionActorTemp;
                    EvolutionActorTemp = titems;
                }
                Thread.Sleep(sleep);
            }
        }
    }
}

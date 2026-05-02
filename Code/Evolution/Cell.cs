using System;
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
    public class Cell : IEvolutionActor, System.IDisposable
    {
        public int _index;
        private float _distance;

        private Evolution _evolution;
        private Model _model;
        private Actor _physxactor;
        private Matrix _sourcematrix;
        private Engine _engine;

        public Cell(Evolution evolution, Model model, int index)
        {
            _index = index;
            _evolution = evolution;
            _engine = _evolution.Environment._engine;
            _model = model;
            _sourcematrix = Matrix.CreateScale(0.1f, 0.1f, 0.1f);            
        }

        public int Index
        {
            get { return _index; }
        }

        public Actor PhysxActor
        {
            get { return _physxactor; }
            set { _physxactor = value; }
        }

        public float DrawDistance
        {
            get { return _distance; }
            set { _distance = value; }
        }

        public void Draw(GameTime gameTime)
        {

            Matrix[] transforms = new Matrix[_model.Bones.Count];
            _model.CopyAbsoluteBoneTransformsTo(transforms);

            for (int x = _model.Meshes.Count - 1; x >= 0; x--)
            {
                ModelMesh mesh = _model.Meshes[x];

               
                foreach (BasicEffect effect in mesh.Effects)
                {
                    effect.EnableDefaultLighting();
                    effect.World = _sourcematrix * transforms[mesh.ParentBone.Index] * _physxactor.GlobalPose;
                    effect.View = _engine.Camera.View;
                    effect.Projection = _engine.Camera.Projection;
                    effect.EmissiveColor = new Vector3(0.4f, 0.5f, 0.3f);
                    effect.DiffuseColor = new Vector3(0.3f, 0.6f, 0.4f);
                }
                
 
               // Matrix _world = _sourcematrix * transforms[mesh.ParentBone.Index] * _physxactor.GlobalPose;
               // _evolution._material.DrawModelWithMaterial(mesh, ref _world);
               mesh.Draw();
            }
            // _myModel.Meshes[1].Draw();

        }

        public void Dispose()
        {
            PhysxActor.Dispose();
        }

        void AddForce(Vector3 force, ForceMode forceMode)
        {
            _physxactor.AddForce(force, forceMode);
        }

        /*
          public void DrawPass1(GameTime gameTime)
          {
              Matrix[] transforms = new Matrix[_myModel.Bones.Count];
              _myModel.CopyAbsoluteBoneTransformsTo(transforms);

              ModelMesh mesh = _myModel.Meshes[0];
              {
                  foreach (BasicEffect effect in mesh.Effects)
                  {
                      effect.EnableDefaultLighting();
                      effect.World = _srcMatrix * transforms[mesh.ParentBone.Index] * _myModelActor.GlobalPose;
                      effect.View = _engine.Camera.View;
                      effect.Projection = _engine.Camera.Projection;
                      effect.DiffuseColor = new Vector3(0.3f, 0.5f, 0.3f);
                  }
                  //mesh.Draw();
              }
              _myModel.Meshes[0].Draw();
          }
        */

        public Actor ContactReportActor
        {
            get
            {
                return _physxactor;
            }
        }
    }
}

using System;
using System.Collections.Generic;

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

using StillDesign.PhysX;

namespace StillDesign
{
	public class Camera
	{
		#region Variables
		private Engine _engine;

		private Matrix _view, _projection;

        Vector3 position;

        Actor _cameraPhysx;

		private float _cameraPitch, _cameraYaw, _cameraRoll;
		#endregion

        internal Camera(Engine engine)
        {
            _engine = engine;

            _view = Matrix.CreateLookAt(new Vector3(0, 20, 90), new Vector3(0, 20, 0), new Vector3(0, 1, 0));
            _projection = Matrix.CreatePerspectiveFieldOfView(MathHelper.PiOver4, _engine.Game.GraphicsDevice.Viewport.AspectRatio, 0.5f, 10000.0f);


            SphereShapeDescription boxShapeDesc = new SphereShapeDescription(3);
            //BoxShapeDescription boxShapeDesc = new BoxShapeDescription(4f, 4f, 4f);
            ActorDescription actorDesc = new ActorDescription()
            {
                GlobalPose = Matrix.CreateTranslation(0f, 100f, 0f),
                BodyDescription = new BodyDescription(100.0f)
            };

            actorDesc.Shapes.Add(boxShapeDesc);            
            _cameraPhysx = _engine.Scene.CreateActor(actorDesc);
            _cameraPhysx.Name = "Camera";
            _cameraPhysx.LinearDamping = 0.5f;
            _cameraPhysx.AngularDamping = 2f;
            _cameraPhysx.SleepLinearVelocity = 3f;


            CenterCursor();
        }

		
		public void Update( GameTime elapsedTime )
		{
			GameWindow window = _engine.Game.Window;           

			Vector2 cursorPosition = new Vector2( Mouse.GetState().X, Mouse.GetState().Y );
			Vector2 mouseCenter = new Vector2( window.ClientBounds.Width / 2, window.ClientBounds.Height / 2 );
			Vector2 delta = cursorPosition - mouseCenter;
			Vector2 deltaDampened = delta * 0.05f;
			CenterCursor();


            MouseState mstates = Mouse.GetState();

			// Should perhaps extract the yaw and pitch from the current direction of the camera
			
            _cameraPitch -= deltaDampened.Y;

            if (mstates.RightButton == ButtonState.Pressed) _cameraRoll -= deltaDampened.X;
            else _cameraYaw -= deltaDampened.X;

			//

			//Vector3 forward = Matrix.Invert( this.View ).Forward;
			position = Matrix.Invert( this.View ).Translation;

            if (_cameraYaw != 0f && _cameraPitch != 0f)
            {
                
                //Matrix cameraRotation = Matrix.CreateFromYawPitchRoll(_cameraYaw, _cameraPitch, 0.0f);
                //Vector3 newForward = Vector3.TransformNormal(Vector3.Forward, cameraRotation);


                _cameraPhysx.AddLocalTorque(new Vector3(_cameraPitch, _cameraYaw, _cameraRoll) / 10f, ForceMode.SmoothImpulse);
            }

			float elapsed = (float)( elapsedTime.ElapsedGameTime.TotalMilliseconds / 1000.0 ); // Elapsed time since last frame in seconds
			const float speed = 20.0f; // 20 distance units per second
			float distance = speed * elapsed; // d = vt

            // The amount of movement * the direction of movement, then rotate that along the direction we are looking
			Vector3 translateDirection = Vector3.Zero;
            
			KeyboardState states = Keyboard.GetState();

            float factor = 10f;

			if( states.IsKeyDown( Keys.W ) ) // Forwards
				//translateDirection += Vector3.TransformNormal( Vector3.Forward, cameraRotation );
                _cameraPhysx.AddForce(Vector3.Normalize(_cameraPhysx.GlobalOrientation.Forward) * factor, ForceMode.SmoothImpulse);

			if( states.IsKeyDown( Keys.S ) ) // Backwards
				//translateDirection += Vector3.TransformNormal( Vector3.Backward, cameraRotation );
                _cameraPhysx.AddForce(Vector3.Normalize(_cameraPhysx.GlobalOrientation.Backward) * factor, ForceMode.SmoothImpulse);

			if( states.IsKeyDown( Keys.A ) ) // Left
				//translateDirection += Vector3.TransformNormal( Vector3.Left, cameraRotation );
                _cameraPhysx.AddForce(Vector3.Normalize(_cameraPhysx.GlobalOrientation.Left) * factor, ForceMode.SmoothImpulse);

			if( states.IsKeyDown( Keys.D ) ) // Right
				//translateDirection += Vector3.TransformNormal( Vector3.Right, cameraRotation );
                _cameraPhysx.AddForce(Vector3.Normalize(_cameraPhysx.GlobalOrientation.Right) * factor, ForceMode.SmoothImpulse);

            if (states.IsKeyDown(Keys.LeftShift)) // Right
                //translateDirection += Vector3.TransformNormal(Vector3.Up, cameraRotation);
                _cameraPhysx.AddForce(Vector3.Normalize(_cameraPhysx.GlobalOrientation.Up) * factor, ForceMode.SmoothImpulse);

            if (states.IsKeyDown(Keys.LeftControl)) // Right
                //translateDirection += Vector3.TransformNormal(Vector3.Down, cameraRotation);
                _cameraPhysx.AddForce(Vector3.Normalize(_cameraPhysx.GlobalOrientation.Down) * factor, ForceMode.SmoothImpulse);


			Vector3 newPosition = position;
			if( translateDirection.LengthSquared() > 0 )
				newPosition += Vector3.Normalize( translateDirection ) * distance;

			//_view = Matrix.CreateLookAt( newPosition, newPosition + newForward, Vector3.Up );

            _view = Matrix.CreateLookAt(_cameraPhysx.GlobalPosition,_cameraPhysx.GlobalPosition+ _cameraPhysx.GlobalPose.Forward, _cameraPhysx.GlobalPose.Up);
		}

		private void CenterCursor()
		{
            
			GameWindow window = _engine.Game.Window;

			Mouse.SetPosition( window.ClientBounds.Width / 2, window.ClientBounds.Height / 2 );
             
		}

		#region Properties
		public Matrix View
		{
			get
			{
				return _view;
			}
		}
		public Matrix Projection
		{
			get
			{
				return _projection;
			}
		}

        public Vector3 Position
        {
            get
            {
                return position;
            }
        }

		#endregion
	}
}
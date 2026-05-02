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

    public delegate void ContactCallback(Actor a, Actor b, ContactPairFlag events);

    /// <summary>
    /// This is the main type for your game
    /// </summary>    
    public partial class Evolution : Microsoft.Xna.Framework.Game
    {
        #region Variables


        //private readonly Engine _engine;
        Environment _environment;
        //Effect _postshader;
        RenderTarget2D _negativetarg;
        SpriteBatch _sprite;
        DepthStencilBuffer _custombuffer, _defaultbuffer;
   public     Material _material;
         Effect _effect;

        #endregion


        public Evolution()
        {         
            Content.RootDirectory = "Content";
            _environment = new Environment(this);
        }

        public Environment Environment
        {
            get { return _environment; }
            set { _environment = value; }
        }



        /// <summary>
        /// Allows the game to perform any initialization it needs to before starting to run.
        /// This is where it can query for any required services and load any non-graphic
        /// related content.  Calling base.Initialize will enumerate through any components
        /// and initialize them as well.
        /// </summary>
        protected override void Initialize()
        {
            _environment.Initialize();
            base.Initialize();

            _sprite = new SpriteBatch(this.GraphicsDevice);
            _negativetarg = new RenderTarget2D(this.GraphicsDevice, 1024, 1024, 0, SurfaceFormat.Color);
            // only need to create this once per device reset, so in LoadContent()
            _custombuffer = new DepthStencilBuffer(this.GraphicsDevice, 1024, 1024, DepthFormat.Depth24Stencil8, MultiSampleType.None, 0);

            // store a reference to the default (implicit) buffer so we can set it back later
            _defaultbuffer = this.GraphicsDevice.DepthStencilBuffer;
            _effect = Content .Load <Effect >("MaterialShader30");

            _material = new Material(this.Content, GraphicsDevice, _effect);
        }

        /// <summary>
        /// LoadContent will be called once per game and is the place to load
        /// all of your content.
        /// </summary>
        protected override void LoadContent()
        {
            base.LoadContent();

            // TODO: use this.Content to load your game content here
            _environment.LoadContent();

            //_postshader = Content.Load<Effect>(@"FX\Negative");

        }




        /// <summary>
        /// UnloadContent will be called once per game and is the place to unload
        /// all content.
        /// </summary>
        protected override void UnloadContent()
        {
            // TODO: Unload any non ContentManager content here      
            _environment.UnloadContent();
            _custombuffer.Dispose();
        }

       


        protected override void OnExiting(object sender, EventArgs args)
        {
            _environment.Exit();
            base.OnExiting(sender, args);
        }


        /// <summary>
        /// Allows the game to run logic such as updating the world,
        /// checking for collisions, gathering input, and playing audio.
        /// </summary>
        /// <param name="gameTime">Provides a snapshot of timing values.</param>
        protected override void Update(GameTime gameTime)
        {
            base.Update(gameTime);
            // Allows the game to exit
            KeyboardState keyboardState = Keyboard.GetState();

            if (keyboardState.IsKeyDown(Keys.Escape))
            {
                this.Exit();
            }

            KeyboardState states = Keyboard.GetState();
            if (states.IsKeyDown(Keys.F9))
            {
                _negativetarg.GetTexture().Save("test.png", ImageFileFormat.Png);
            }
            _environment.Update(gameTime);
        }





        /// <summary>
        /// This is called when the game should draw itself.
        /// </summary>
        /// <param name="gameTime">Provides a snapshot of timing values.</param>
        protected override void Draw(GameTime gameTime)
        {
            // set up our custom buffer on the device     
            /*
            this.GraphicsDevice.DepthStencilBuffer = _custombuffer;
            this.GraphicsDevice.SetRenderTarget(0, _negativetarg);
            */

            this.GraphicsDevice.Clear(Color.Olive);

            
            this.GraphicsDevice.RenderState.DepthBufferEnable = true;
            this.GraphicsDevice.RenderState.CullMode = CullMode.None;
            this.GraphicsDevice.RenderState.AlphaBlendEnable = true;
            this.GraphicsDevice.RenderState.BlendFunction = BlendFunction.Add;
            //this.GraphicsDevice.RenderState.BlendFactor = Color.Gray;
            this.GraphicsDevice.RenderState.SourceBlend = Blend.SourceAlpha;
            this.GraphicsDevice.RenderState.DestinationBlend = Blend.InverseSourceAlpha;
            

            _environment.Draw(gameTime);

            /*
            this.GraphicsDevice.RenderState.DepthBufferEnable = false;
            this.GraphicsDevice.RenderState.SourceBlend = Blend.SourceAlpha;
            this.GraphicsDevice.RenderState.DestinationBlend = Blend.One;            
            _environment.DrawPass1(gameTime);
            */

            base.Draw(gameTime);

            /*
            this.GraphicsDevice.DepthStencilBuffer = _defaultbuffer;
            this.GraphicsDevice.SetRenderTarget(0, null);
            this.GraphicsDevice.Clear(Color.DarkSeaGreen);


            _sprite.Begin(SpriteBlendMode.None, SpriteSortMode.Immediate, SaveStateMode.None);

            _postshader.Begin();
            EffectPass pass = _postshader.CurrentTechnique.Passes[0];
            pass.Begin();

            _sprite.Draw(_negativetarg.GetTexture(), new Rectangle(0, 0, 800, 600), Color.White);
            _sprite.End();

            pass.End();
            _postshader.End();
            
             */ 

        }
    }

}

using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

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
        // DepthStencilBuffer shimbed; using DepthStencilState in MonoGame instead
   public     Material _material;
         Effect _effect;

        #endregion


        public Evolution()
        {         
            Content.RootDirectory = "Content";
            _environment = new Environment(this);
            this.Exiting += OnExiting;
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
            _negativetarg = new RenderTarget2D(this.GraphicsDevice, 1024, 1024, false, SurfaceFormat.Color, DepthFormat.Depth24, 0, RenderTargetUsage.DiscardContents);
            // DepthStencilBuffer replaced by DepthStencilState in MonoGame; no explicit custom buffer created here.
            // store a reference to the default DepthStencilState so it can be restored if needed
            // (MonoGame uses DepthStencilState instead of DepthStencilBuffer)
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
        }

       


        private void OnExiting(object sender, EventArgs args)
        {
            _environment.Exit();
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
                using (var fs = File.OpenWrite("test.png"))
            {
                _negativetarg.SaveAsPng(fs, _negativetarg.Width, _negativetarg.Height);
            }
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

            
            // Set common render states using MonoGame APIs
            this.GraphicsDevice.DepthStencilState = DepthStencilState.Default;
            this.GraphicsDevice.RasterizerState = new RasterizerState { CullMode = CullMode.None };
            this.GraphicsDevice.BlendState = BlendState.AlphaBlend;
            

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

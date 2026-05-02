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
    public interface IEvolutionActor
    {
        int Index { get; }
        void Draw(GameTime gameTime);
        void Dispose();
        Actor PhysxActor { get; set; }
        float DrawDistance { get; set; }
    }
}

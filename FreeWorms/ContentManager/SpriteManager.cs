

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Gamelib.Image;
using WormsMonoGame.Animation;

namespace FreeWorms.ContentManager
{
   public class SpriteManager
    {

        
        public List<Sprite> Sprites;
        public List<Frame> Frames;
        public List<Particle> Particles;

      public SpriteManager()
        {

            Sprites = new List<Sprite>();
            Frames = new List<Frame>();
            Particles = new List<Particle>();
        }



    }


}

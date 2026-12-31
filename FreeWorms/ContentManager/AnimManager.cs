using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Gamelib.Image;
using WormsMonoGame;
using WormsMonoGame.Animation;


namespace FreeWorms.ContentManager
{
    public static class AnimManager
    {

        public static Animation[] Animations;
        public static DIRManager DirManager;


        public static void Config(DIRManager dirManager)
        {

            DirManager = dirManager;

            Animations = new Animation[10];


        }

        public static void Init(Microsoft.Xna.Framework.Content.ContentManager content)
        {
            var WormIdle = content.Load<Texture2D>("Sprites\\widle");
            Animations[0] = new Animation("Idle",new WormsMonoGame.Sprite(
                new SpriteDef("", "WormIdle",24, 1, 100, "")), false);

            var WormWalk = content.Load<Texture2D>("Sprites\\wwalk");
            Animations[1] = new Animation("Idle", new WormsMonoGame.Sprite(
                new SpriteDef("", "WormWalk", 24, 6, 100, "")), false);

        }
    }

}

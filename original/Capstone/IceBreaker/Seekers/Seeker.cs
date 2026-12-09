using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using IceBreaker.Seekers;
using LevelGridLibrary;

namespace IceBreaker
{
    public abstract class Seeker : GameObject
    {
        private static Model seekerModel;
        private static Texture2D seekerTexture;
        public const float MAX_SPEED = 0.035f;
        private Vector3 home;

        public Seeker( Vector3 location ) : base( location, seekerModel )
        {
            home = location;
        }

        public static void SetModel(Model model)
        {
            seekerModel = model;
        }

        public static void SetTexture(Texture2D texture)
        {
            seekerTexture = texture;
        }

        public abstract SeekerType Type
        {
            get;
        }

        public void Kill()
        {
            this.location = home;
        }

        // this may not really be used anymore... see Update(Level)
        public new void Update()
        {
            base.Update();

            Level level = null;

            Think(level);
        }

        /// <summary>
        /// Returns the movement that the Seeker would like to move in
        /// </summary>
        /// <param name="level"></param>
        /// <returns></returns>
        public Vector3 Update(Level level)
        {
            return Think(level);
        }

        public abstract Vector3 Think(Level level);
        
    }
}

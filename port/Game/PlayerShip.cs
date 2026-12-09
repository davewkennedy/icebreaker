using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework.Graphics;

namespace IceBreaker
{
    public class PlayerShip : GameObject
    {
        protected bool alive;
        protected List<Bullet> bullets;
        private static Model staticModel;
        private static Texture2D staticTexture;

        public static void SetModel(Model model)
        {
            staticModel = model;
        }

        public static void SetTexture(Texture2D texture)
        {
            staticTexture = texture;
        }

        public PlayerShip(Microsoft.Xna.Framework.Vector3 location)
            : base(location, staticModel)
        {
            alive = true;
            this.Texture = staticTexture;
            bullets = new List<Bullet>();
        }

        public PlayerShip()
            : base(new Microsoft.Xna.Framework.Vector3(0, 0, 0), staticModel)
        {
            alive = true;
            this.Texture = staticTexture;
            bullets = new List<Bullet>();
        }

        public void Fired( Bullet bullet )
        {
            bullets.Add(bullet);
        }

        public bool Owns(Bullet bullet)
        {
            return bullets.Contains( bullet );
        }

        public void Kill()
        {
            alive = false;
        }

        public bool IsAlive()
        {
            return alive;
        }
    }
}

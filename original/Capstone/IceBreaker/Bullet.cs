using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace IceBreaker
{
    public class Bullet : GameObject
    {
        protected static Model staticModel;
        protected Vector3 velocity;
        protected DateTime lastMovementPerformed;
        protected long totalTimeThatThisBulletHasBeenAlive;
        
        /// <summary>
        /// The initial location of the bullet
        /// </summary>
        protected Vector3 origin;


        internal static void SetModel(Microsoft.Xna.Framework.Graphics.Model model)
        {
            staticModel = model;
        }


        public Bullet(Vector3 location, Vector3 velocity )
            : base(location,staticModel)
        {
            totalTimeThatThisBulletHasBeenAlive = 0;
            origin = location;
            lastMovementPerformed = DateTime.Now;
            this.velocity = velocity;
            boundingSphere = new BoundingSphere(new Vector3(0, 0, 0), 0.3f);
        }

        public bool IsAlive()
        {
            return totalTimeThatThisBulletHasBeenAlive < 10000;
        }

        public Vector3 Movement
        {
            get
            {
                int timePassedSinceLastMovement = (DateTime.Now - lastMovementPerformed).Milliseconds;
                totalTimeThatThisBulletHasBeenAlive += timePassedSinceLastMovement;
                lastMovementPerformed = DateTime.Now;

                return new Vector3( velocity.X * timePassedSinceLastMovement, velocity.Y * timePassedSinceLastMovement, velocity.Z * timePassedSinceLastMovement );
            }
        }


        public void Move()
        {
            int timePassedSinceLastMovement = (DateTime.Now - lastMovementPerformed).Milliseconds;
            lastMovementPerformed = DateTime.Now;
            location.X += velocity.X * timePassedSinceLastMovement;
            location.Y += velocity.Y * timePassedSinceLastMovement;
            location.Z += velocity.Z * timePassedSinceLastMovement;
        }


    }
}

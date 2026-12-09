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
        protected double totalTimeThatThisBulletHasBeenAlive;   // port: was long (whole ms); exact now
        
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
                // Port (2026-12): exact elapsed time. 2008 used the whole-millisecond PART
                // ((now - last).Milliseconds), which rounds to 0 when the physics loop runs
                // faster than once per millisecond, as it does on modern CPUs.
                DateTime now = DateTime.Now;
                float timePassedSinceLastMovement = (float)(now - lastMovementPerformed).TotalMilliseconds;
                totalTimeThatThisBulletHasBeenAlive += timePassedSinceLastMovement;
                lastMovementPerformed = now;

                return new Vector3( velocity.X * timePassedSinceLastMovement, velocity.Y * timePassedSinceLastMovement, velocity.Z * timePassedSinceLastMovement );
            }
        }


        public void Move()
        {
            DateTime now = DateTime.Now;   // port: exact elapsed time (see Movement)
            float timePassedSinceLastMovement = (float)(now - lastMovementPerformed).TotalMilliseconds;
            lastMovementPerformed = now;
            location.X += velocity.X * timePassedSinceLastMovement;
            location.Y += velocity.Y * timePassedSinceLastMovement;
            location.Z += velocity.Z * timePassedSinceLastMovement;
        }


    }
}

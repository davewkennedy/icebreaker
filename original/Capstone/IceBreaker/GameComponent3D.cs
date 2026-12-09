using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework;

namespace IceBreaker
{
    public abstract class GameComponent3D : GameComponent
    {
        public abstract BoundingSphere[] Spheres
        {
            get;
        }

        public override bool Intersects(Ray ray, Point location)
        {
            foreach (BoundingSphere sphere in Spheres)
            {
                if (ray.Intersects(sphere) != null)
                    return true;
            }

            return false;
        }
    }
}

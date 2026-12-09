using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework;

namespace IceBreaker
{
    public abstract class GameComponent2D : GameComponent
    {
        public abstract Rectangle BoundingRectangle
        {
            get;
        }

        public override bool Intersects(Ray ray, Point location)
        {
            return (BoundingRectangle.Contains(location));
        }
    }
}

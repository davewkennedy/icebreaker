using System;
using System.Collections.Generic;
using System.Text;

namespace IceBreaker.Engine.Geometry
{
    public interface Shape
    {
        Circle GetBoundingCircle();
        bool Intersects( Shape shape );
    }
}

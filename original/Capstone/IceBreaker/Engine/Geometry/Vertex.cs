using System;
using System.Collections.Generic;
using System.Text;

namespace IceBreaker.Engine.Geometry
{
    public class Vertex
    {
        protected float x;
        protected float y;

        public Vertex()
        {
            this.x = 0.0f;
            this.y = 0.0f;
        }

        public Vertex(float x, float y)
        {
            this.x = x;
            this.y = y;
        }

        public float X
        {
            get
            {
                return x;
            }
            set
            {
                x = value;
            }
        }

        public float Y
        {
            get
            {
                return y;
            }
            set
            {
                y = value;
            }
        }


        public float DistanceTo( Vertex otherPoint )
        {
            double distanceX, distanceY, distanceSquaredX, distanceSquaredY;

            distanceX = otherPoint.X - this.X;
            distanceY = otherPoint.Y - this.Y;

            distanceSquaredX = distanceX * distanceX;
            distanceSquaredY = distanceY * distanceY;

            return (float)Math.Sqrt( distanceSquaredX + distanceSquaredY );
        }

        public Vertex MidpointTo( Vertex otherPoint )
        {
            return new Vertex( (X + otherPoint.X)/2, (Y + otherPoint.Y)/2 );
        }


        public override string ToString()
        {
            return "(" + X + "," + Y + ")";
        }
    }
}

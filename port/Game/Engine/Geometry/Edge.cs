using System;
using System.Collections.Generic;
using System.Text;

namespace IceBreaker.Engine.Geometry
{
    public class Edge
    {
        protected Vertex start;
        protected Vertex end;

        protected float slope;
        protected float y_Intersect;

        public Edge( float slope, float yIntersect )
        {
            this.slope = slope;
            y_Intersect = yIntersect;

            start = new Vertex(-549755748352.0f, y_Intersect - (549755748352.0f * slope));
            end = new Vertex(549755748352.0f, y_Intersect + (549755748352.0f * slope));
        }

        public Edge(Vertex first, Vertex second)
        {
            start = first;
            end = second;

            if (second.X - first.X > .001f || first.X - second.X > .001f)
            {
                slope = (second.Y - first.Y) / (second.X - first.X);
            }
            else
            {
                slope = float.PositiveInfinity;
            }

            y_Intersect = second.Y - (slope * second.X);
        }

        public float Slope
        {
            get
            {
                return slope;
            }
        }

        public float YIntercept
        {
            get
            {
                return y_Intersect;
            }
        }

        public float Length
        {
            get
            {
                return end.DistanceTo(start);
            }
        }


        public Vertex Start
        {
            get
            {
                return new Vertex(start.X, start.Y);
            }
        }

        public Vertex End
        {
            get
            {
                return new Vertex(end.X, end.Y);
            }
        }


        public bool IsParallelTo(Edge otherEdge)
        {
            bool parallel = false;

            parallel = ((slope - otherEdge.slope) < .001f && (otherEdge.slope - slope) < .001f)
                        || ((slope == float.NaN || slope == float.NegativeInfinity || slope == float.PositiveInfinity)
                                    && (otherEdge.slope == float.NaN || otherEdge.slope == float.NegativeInfinity || otherEdge.slope == float.PositiveInfinity));

            return parallel;
        }

        public float DistanceToVertex(Vertex vertex)
        {
            Edge perpendicularEdge;
            Vertex intersectionWithPerpendicular;
            float y0, perpendicular;
            
            perpendicular = -1.0f / slope;

            y0 = vertex.Y - (perpendicular * vertex.X);

            perpendicularEdge = new Edge(perpendicular, y0);

            intersectionWithPerpendicular = this.Intersection(perpendicularEdge);

            if (intersectionWithPerpendicular == null)
                return Math.Min(start.DistanceTo(vertex), end.DistanceTo(vertex));
            else
                return intersectionWithPerpendicular.DistanceTo(vertex);
        }


        public Vertex GetMidpoint()
        {
            return new Vertex( (start.X + end.X)/2, (start.Y + end.Y)/2);
        }


        public Vertex Intersection(Edge otherEdge)
        {
            float x, y;

            if (IsParallelTo(otherEdge))
            {
                if (start.X != otherEdge.start.X)
                    return null;
                else
                    return new Vertex(start.X, 0.0f);
            }

            if ((y_Intersect - otherEdge.y_Intersect) < .001f && (otherEdge.y_Intersect - y_Intersect) < .001f)
                return new Vertex(0.0f, y_Intersect);

            if (IsParallelTo(otherEdge))
                return null;

            x = (y_Intersect-otherEdge.y_Intersect) / (otherEdge.slope - slope);

            y = (x * slope) + y_Intersect;

            //test if it's in the x-range of both edges
            if (((start.X - x) * (x - end.X)) < 0 || ((otherEdge.start.X - x) * (x - otherEdge.end.X)) < 0)
                return null;

            //test if it's in the y-range of both edges
            if (((start.Y - y) * (y - end.Y)) < 0 || ((otherEdge.start.Y - y) * (y - otherEdge.end.Y)) < 0)
                return null;

            return new Vertex( x, y );
        }


        public string ToStringWithPoints()
        {
            return "[(" + start.X + "," + start.Y + ") : (" + end.X + "," + end.Y + ")]";
        }

        public override string ToString()
        {
            return "/" + ToStringWithPoints() + slope + "x + " + y_Intersect + "/";
            //return slope + "x + " + y_Intersect;
        }
    }
}

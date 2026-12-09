using System;
using System.Collections.Generic;
using System.Text;

namespace IceBreaker.Engine.Geometry
{
    //In this class I learned that C# doesn't really do polymorphic methods
    public class Circle : Shape
    {
        protected float radius;
        protected Vertex center;

        public Circle()
        {
            radius = 1.0f;
            center = new Vertex();
        }

        public Circle( Vertex center, float radius )
        {
            this.radius = radius;
            this.center = center;
        }

        public float Radius
        {
            get
            {
                return radius;
            }
        }

        public Vertex Center
        {
            get
            {
                return new Vertex(center.X, center.Y);
            }
        }

        public Circle GetBoundingCircle()
        {
            return new Circle(center, radius);
        }


        public bool Contains(Vertex vertex)
        {
            return vertex.DistanceTo(center) <= radius;
        }

        public bool Intersects(Circle circle)
        {
            float intersectDistance;
            float distanceBetweenCenters;

            intersectDistance = radius + circle.radius;

            distanceBetweenCenters = center.DistanceTo(circle.center);

            return distanceBetweenCenters < intersectDistance;
        }


        public bool Intersects(Polygon polygon)
        {
            int closestVertexIndex = 0;
            float minDistance = float.MaxValue;
            Edge closestEdge1, closestEdge2;

            //if there is no polygon, there is no intersection
            if (polygon.Vertices.Length < 2)
                return false;

            //quick check to see if it's even close
            if (!polygon.GetBoundingCircle().Intersects(this))
                return false;

            //look for the closes vertex
            for (int i = 0; i < polygon.Vertices.Length; i++)
            {
                Vertex vertex = polygon.Vertices[i];

                if (vertex.DistanceTo(center) < minDistance)
                    closestVertexIndex = i;

                if (minDistance < radius)
                    return true;
            }

            //get the closest two edges to this circle (I think you probably only need one edge...)
            if (closestVertexIndex != 0)
                closestEdge1 = new Edge(polygon.Vertices[closestVertexIndex], polygon.Vertices[closestVertexIndex - 1]);
            else
                closestEdge1 = new Edge(polygon.Vertices[closestVertexIndex], polygon.Vertices[polygon.Vertices.Length]);

            if (closestVertexIndex < polygon.Vertices.Length - 1 )
                closestEdge2 = new Edge(polygon.Vertices[closestVertexIndex], polygon.Vertices[closestVertexIndex + 1]);
            else
                closestEdge2 = new Edge(polygon.Vertices[closestVertexIndex], polygon.Vertices[0]);

            //if the radius is greater than the distance to the edge, part of the edge must lie inside.  Else, no dice.
            return (closestEdge1.DistanceToVertex(center) <= radius) || (closestEdge2.DistanceToVertex(center) <= radius);
        }

        public bool Intersects(Shape shape)
        {
            if (shape is Polygon)
                return Intersects((Polygon)shape);
            else if (shape is Circle)
                return Intersects((Circle)shape);

            return shape.Intersects( this );
        }

        public override string ToString()
        {
            return "" + center + " : " + radius;
        }











/*
        protected bool OldIntersects(Polygon polygon)
        {
            int closestVertexIndex = 0;
            float minDistance = float.MaxValue;
            Edge closestEdge1, closestEdge2;
            Vertex intersection1, intersection2;
            Edge perpendicularRadius1, perpendicularRadius2;


            if (polygon.Vertices.Length < 2)
                return false;

            for (int i = 0; i < polygon.Vertices.Length; i++)
            {
                Vertex vertex = polygon.Vertices[i];

                if (vertex.DistanceTo(center) < minDistance)
                    closestVertexIndex = i;

                if (minDistance < radius)
                    return true;
            }

            //get the closest two edges to this circle
            closestEdge1 = new Edge(polygon.Vertices[closestVertexIndex], polygon.Vertices[(closestVertexIndex + 1) % polygon.Vertices.Length]);
            closestEdge2 = new Edge(polygon.Vertices[closestVertexIndex], polygon.Vertices[(closestVertexIndex - 1 + polygon.Vertices.Length) % polygon.Vertices.Length]);


            perpendicularRadius1 = closestEdge1.CreatePerpendicularEdge(center);
            perpendicularRadius2 = closestEdge2.CreatePerpendicularEdge(center);

            intersection1 = perpendicularRadius1.Intersection(closestEdge1);
            intersection2 = perpendicularRadius2.Intersection(closestEdge2);

            Console.WriteLine("intersection 1: " + intersection1);
            Console.WriteLine("intersection 2: " + intersection2);

            if (intersection1 != null)
                perpendicularRadius1 = new Edge(intersection1, center);

            if (intersection2 != null)
                perpendicularRadius2 = new Edge(intersection2, center);

            if (perpendicularRadius1 != null && perpendicularRadius1.Length < radius)
                return true;

            //I don't think this can happen if the first one doesn't intersect
            if (perpendicularRadius2 != null && perpendicularRadius2.Length < radius)
                return true;

            return false;
        }
 */
    }
}

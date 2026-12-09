using System;
using System.Collections.Generic;
using System.Text;

namespace IceBreaker.Engine.Geometry
{
    //Storing the edges would yield a huge boost to performance
    //Store edges first time they use the property to get them

    public class Polygon : Shape
    {
        Circle boundingCircle;
        List<Vertex> vertices;        

        public Polygon( List<Vertex> vertices )
        {
            float radius;
            Vertex centroid;

            this.vertices = vertices;

            centroid = ComputeCentroid();
            radius = ComputeRadius( centroid );         
            boundingCircle = new Circle( centroid, radius );
        }

        public Vertex[] Vertices
        {
            get
            {
                Vertex[] verticesClone = new Vertex[vertices.Count];
                vertices.CopyTo( verticesClone );
                return verticesClone;
            }
        }


        public Circle GetBoundingCircle()
        {
            return new Circle( boundingCircle.Center, boundingCircle.Radius );
        }


        public bool Intersects(Shape shape)
        {
            return shape.Intersects( this );
        }

        public bool Intersects(Polygon polygon)
        {
            bool collisionFound;
            Edge centroidToCentroid;
            List<Edge> myEdges;
            List<Edge> theirEdges;
            List<Edge> myPotentialEdges;
            List<Edge> theirPotentialEdges;


            if ( !boundingCircle.Intersects( polygon.boundingCircle ) )
                return false;

            centroidToCentroid = new Edge(boundingCircle.Center, polygon.boundingCircle.Center);

            myEdges = new List<Edge>();
            myEdges.Add(new Edge(vertices[0], vertices[vertices.Count - 1]));

            for (int i = 0; i + 1 < vertices.Count; i++)
                myEdges.Add(new Edge(vertices[i], vertices[i + 1]));

            theirEdges = new List<Edge>();
            theirEdges.Add(new Edge(polygon.vertices[0], polygon.vertices[polygon.vertices.Count - 1]));

            for (int i = 0; i + 1 < polygon.vertices.Count; i++)
                theirEdges.Add(new Edge(polygon.vertices[i], polygon.vertices[i + 1]));


            //assume we found one unless we don't
            collisionFound = true;

            foreach (Edge myEdge in myEdges)
            {

                //if ours intersects, we have to check theirs
                //if not, then their polygon's centroid is inside our polygon
                if (myEdge.Intersection(centroidToCentroid) != null)
                {
                    //We know ours intersects, if theirs intersects then neither polygon contains the other
                    //If theirs doesn't intersect, then one polygon's (our?) centroid is inside the other
                    foreach (Edge theirEdge in theirEdges)
                    {
                        if ( theirEdge.Intersection( centroidToCentroid ) != null )
                        {
                            collisionFound = false;
                            break;
                        }
                    }
                    break;
                }
            }

            if (collisionFound)
                return true;


            //At this point, the edges must intersect in order for the polygons to intersect.
            //This is because we know that at least part of each polygon is outside the other.
            //We just need to know if it is only part of if it is the whole thing



            //a prerequisite for their edge being able to intersect with one of our edges is that
            //at least one of their points on that edge must be inside our bounding sphere
            //The vice versa is true.

            //PS They are in this order, because I assume that the one that is moving will be 'this'
            //  and the one that is static will be 'polygon'.  Usually moving objects are smaller than stationary ones.
            //It is more likely the smaller object (this) will have a vertex inside the larger object (polygon)
            //Thus, we test that case first.


            //test to see if our edges intersect with theirs; if so they collide
            myPotentialEdges = new List<Edge>();

            foreach (Edge myEdge in myEdges)
            {
                if (polygon.boundingCircle.Contains(myEdge.Start) || polygon.boundingCircle.Contains(myEdge.End))
                    myPotentialEdges.Add(myEdge);
            }

            foreach (Edge myPotentialEdge in myPotentialEdges)
            {
                foreach (Edge theirEdge in theirEdges)
                {
                    if (myPotentialEdge.Intersection(theirEdge) != null)
                        return true;
                }
            }


            //test to see if their edges intersect with ours; if so, they collide
            theirPotentialEdges = new List<Edge>();

            foreach (Edge theirEdge in theirEdges)
            {
                if (boundingCircle.Contains(theirEdge.Start) || boundingCircle.Contains(theirEdge.End))
                    theirPotentialEdges.Add(theirEdge);
            }


            foreach (Edge theirPotentialEdge in theirPotentialEdges)
            {
                foreach (Edge myEdge in myEdges)
                {
                    if (theirPotentialEdge.Intersection(myEdge) != null)
                        return true;
                }
            }
  
            //At this point, the polygons do not intersect.  The line between the centers crosses
            //edges of both polygons, meaning it can exit this polygon and not be in that polygon ( and vice versa )
            //That means that one must not contain the other

            //If neither contains the other and the polygons do not have intersecting edges, they must not collide
            return false;
        }

        public bool Intersects(Circle circle)
        {
            return circle.Intersects( this );
        }

        public Vertex Centroid
        {
            get
            {
                return boundingCircle.Center;
            }
        }

        protected float ComputeRadius( Vertex centroid )
        {
            float maximumDistance = 0.0f;

            foreach (Vertex vertex in vertices)
            {
                float distance = vertex.DistanceTo( centroid );

                maximumDistance = ( distance > maximumDistance ) ? distance : maximumDistance;
            }

            return maximumDistance;
        }


        protected Vertex ComputeCentroid()
        {
            float perimeterDistance = 0.0f;
            Vertex centroidSum = new Vertex();
            List<float> edgeLengths = new List<float>();
            List<Vertex> midpoints = new List<Vertex>();

            //<><>
            if (vertices.Count == 0)
                return new Vertex( 0.0f, 0.0f );

            for ( int i = 0; i < vertices.Count; i++ )
            {
                edgeLengths.Add( vertices[i].DistanceTo( vertices[(i+1)%vertices.Count]) );
                midpoints.Add( vertices[i].MidpointTo( vertices[(i+1)%vertices.Count] ) );
            }

            for (int i = 0; i < midpoints.Count; i++)
            {
                perimeterDistance += edgeLengths[i];
                centroidSum.X += midpoints[i].X * edgeLengths[i];
                centroidSum.Y += midpoints[i].Y * edgeLengths[i];
            }

            centroidSum.X /= perimeterDistance;
            centroidSum.Y /= perimeterDistance;

            return centroidSum;
        }


/*
        public bool Intersects(Polygon polygon)
        {
            Vertex a, b;
            List<Edge> myEdges;
            List<Edge> otherEdges;
            List<Edge> potentialEdges;
            List<Vertex> potentialVertices;

            if ( !boundingCircle.Intersects( polygon.boundingCircle ) )
                return false;

            myEdges = new List<Edge>();
            otherEdges = new List<Edge>();
            potentialEdges = new List<Edge>();
            potentialVertices = polygon.vertices;


            if (boundingCircle.Contains(potentialVertices[0]) && boundingCircle.Contains(potentialVertices[potentialVertices.Count - 1]))
                potentialEdges.Add(new Edge(potentialVertices[0], potentialVertices[potentialVertices.Count - 1]));

            otherEdges.Add(new Edge(potentialVertices[0], potentialVertices[potentialVertices.Count - 1]));

            //This loop could be more efficient
            for (int i = 0; i + 1 < potentialVertices.Count; i++)
            {
                a = potentialVertices[i];
                b = potentialVertices[i + 1];

                if (boundingCircle.Contains(a) || boundingCircle.Contains(b))
                    potentialEdges.Add(new Edge(a, b));

                otherEdges.Add( new Edge( a, b ) );
            }

            myEdges.Add(new Edge(vertices[0], vertices[vertices.Count - 1]));

            for (int i = 0; i + 1 < vertices.Count; i++)
                myEdges.Add( new Edge(vertices[i], vertices[i + 1]) );


            Vertex intersectionTemp;

            //if any of the potential edges intersect with any of this polygons edges, they intersect.
            foreach (Edge potentialEdge in potentialEdges)
                foreach (Edge edge in myEdges)
                    if ((intersectionTemp=edge.Intersection(potentialEdge)) != null)
                    {
                        Console.WriteLine(edge + " and " + potentialEdge + " intersect at " + intersectionTemp );
                        return true;
                    }


            //This could be a whole lot more efficient too.
            bool thisPolygonIntersects = false;
            bool otherPolygonIntersects = false;
            Edge centroidToCentroid = new Edge( Centroid, polygon.Centroid );
    
            foreach ( Edge otherEdge in otherEdges )
            {
                otherPolygonIntersects = centroidToCentroid.Intersection( otherEdge ) != null;

                if ( otherPolygonIntersects )
                    break;
            }

            if ( !otherPolygonIntersects )
                return false;

            foreach ( Edge myEdge in myEdges )
            {
                thisPolygonIntersects = null != centroidToCentroid.Intersection( myEdge );

                if ( thisPolygonIntersects )
                    break;
            }

            return thisPolygonIntersects;
        }
*/


    }

}
using System;
using System.Collections.Generic;
using System.Text;

namespace IceBreaker.Engine.Geometry
{
    public class OrNode : AndOrNode
    {
        protected AndOrNode leftChild;
        protected AndOrNode rightChild;
        protected Circle boundingCircle;

        public OrNode(AndOrNode leftChild, AndOrNode rightChild)
        {
            Edge temp;
            float radius;
            Vertex center;

            if (leftChild == null || rightChild == null)
                throw new NullReferenceException("children of an OrNode cannot be null");

            this.leftChild = leftChild;
            this.rightChild = rightChild;

            temp = new Edge(leftChild.GetBoundingCircle().Center, leftChild.GetBoundingCircle().Center);
            radius = temp.Length + leftChild.GetBoundingCircle().Radius + rightChild.GetBoundingCircle().Radius;
            radius = Math.Max( radius, leftChild.GetBoundingCircle().Radius * 2 );
            radius = Math.Max( radius, rightChild.GetBoundingCircle().Radius * 2 );
            center = temp.GetMidpoint();
            boundingCircle = new Circle(center, radius);
        }

        public Circle GetBoundingCircle()
        {
            return boundingCircle;
        }

        public bool Intersects(Shape shape)
        {
            return leftChild.Intersects(shape) || rightChild.Intersects(shape);
        }
    }
}

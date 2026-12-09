using System;
using System.Collections.Generic;
using System.Text;

namespace IceBreaker.Engine.Geometry
{
    public class AndNotNode : AndOrNode
    {
        protected AndOrNode leftChild;
        protected AndOrNode rightChild;
        protected Circle boundingCircle;

        public AndNotNode(AndOrNode leftChild, AndOrNode rightChild)
        {
            if (leftChild == null || rightChild == null)
                throw new NullReferenceException("children of an AndNotNode cannot be null");

            this.leftChild = leftChild;
            this.rightChild = rightChild;

            if (!leftChild.Intersects(rightChild))
                boundingCircle = leftChild.GetBoundingCircle();
            else if ( !leftChild.GetBoundingCircle().Contains( rightChild.GetBoundingCircle().Center )
                    && !rightChild.GetBoundingCircle().Contains( leftChild.GetBoundingCircle().Center ) )
                    boundingCircle = leftChild.GetBoundingCircle();
            else//for now, don't optimize with clipping, but this is where you'd do it
                    boundingCircle = leftChild.GetBoundingCircle();            
        }

        public Circle GetBoundingCircle()
        {
            return boundingCircle;
        }

        public bool Intersects(Shape shape)
        {
            return leftChild.Intersects(shape) && !rightChild.Intersects(shape);
        }
    }
}

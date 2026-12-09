using System;
using System.Collections.Generic;
using System.Text;

namespace IceBreaker.Engine.Geometry
{
    public class LeafNode : AndOrNode
    {
        protected Shape leaf;
        protected Circle boundingCircle;

        public LeafNode(Shape leaf)
        {
            if ( leaf == null )
                throw new NullReferenceException("A LeafNode's shape cannot be null");

            this.leaf = leaf;
            boundingCircle = leaf.GetBoundingCircle();
        }

        public Circle GetBoundingCircle()
        {
            return boundingCircle;
        }

        public bool Intersects(Shape shape)
        {
            return leaf.Intersects(shape);
        }
    }
}

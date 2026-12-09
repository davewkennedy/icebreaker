using System;
using System.Collections.Generic;
using System.Text;

namespace IceBreaker.Engine.Geometry
{

    public class ComplexShape : Shape
    {
        AndOrNode andOrTree;

        public ComplexShape(Shape shape)
        {
            andOrTree = new LeafNode(shape);
        }


        public void And(Shape shape)
        {
            LeafNode node = new LeafNode(shape);

            andOrTree = new AndNode(andOrTree, node);
        }


        public void Or(Shape shape)
        {
            LeafNode node = new LeafNode(shape);

            andOrTree = new OrNode(andOrTree, node);
        }


        public void AndNot(Shape shape)
        {
            LeafNode node = new LeafNode(shape);

            andOrTree = new AndNotNode(andOrTree, node);
        }


        public Circle GetBoundingCircle()
        {
            return andOrTree.GetBoundingCircle();
        }


        public bool Intersects(Shape shape)
        {
            return andOrTree.Intersects( shape );
        }
    }
}

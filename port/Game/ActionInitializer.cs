using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework;

namespace IceBreaker
{
    public interface ActionInitializer
    {
        void AddActionListener(ActionListener listener);

        void MouseOver(Point location);

        void PerformClick(Point location);        
    }
}

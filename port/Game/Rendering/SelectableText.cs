using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace IceBreaker.Rendering
{
    public class SelectableText : GlowingLabel, ActionInitializer
    {
        public SelectableText(string text, Vector2 location, SpriteFont font)
            : base(text, location, font)
        {
        }

        #region ActionInitializer Members
        List<ActionListener> listeners = new List<ActionListener>();

        public void AddActionListener(ActionListener listener)
        {
            listeners.Add(listener);
        }

        public void MouseOver(Point point)
        {
            // Can ignore this
        }

        public void PerformClick(Point point)
        {
            foreach (ActionListener listener in listeners)
            {
                listener.ActionPerformed();
            }
        }

        #endregion
    }
}

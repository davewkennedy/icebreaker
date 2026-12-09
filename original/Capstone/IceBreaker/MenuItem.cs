using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using IceBreaker.Rendering;

namespace IceBreaker
{
    public class MenuItem : GameObject, ActionInitializer
    {
        private List<ActionListener> listeners = new List<ActionListener>();
        private GlowingLabel label;

        public MenuItem(Vector3 location, Model model)
            : base(location, model)
        {
        }

        public MenuItem(Vector3 location, Model model, GlowingLabel label) 
            : this(location, model)
        {
            this.label = label;
            int offset = 30;
            Vector2 p = VectorConverter.GetDefaultVectorConverter().
                ConvertVector3ToVector2(this.Location);
            p.X -= label.Font.MeasureString(label.Text).X / 2;
            p.Y -= label.Font.MeasureString(label.Text).Y / 2;
            p.Y += offset;

            label.Location = p;
        }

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

        public override void Update()
        {
            if (Selected)
            {
                this.Angle += 0.05f;
                if(label != null) label.Selected = true;
            }
            else
                if(label != null) label.Selected = false;

            if(label != null) label.Update();
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            base.Draw(spriteBatch);

            if(label != null) label.Draw(spriteBatch);
        }
    }
}

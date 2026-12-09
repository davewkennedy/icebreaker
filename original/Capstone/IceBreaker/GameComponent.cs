using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;

namespace IceBreaker
{
    public abstract class GameComponent : IUpdatable, IDrawable
    {
        private bool isSelected = false;
        private bool isSelectable = false;

        public bool Selected
        {
            get
            {
                return isSelected;
            }
            set
            {
                isSelected = value;
            }
        }

        public bool Selectable
        {
            get
            {
                return isSelectable;
            }
            set
            {
                isSelectable = value;
            }
        }

        #region IUpdatable Members

        public abstract void Update();

        #endregion

        #region IDrawable Members

        public abstract void Draw(SpriteBatch spriteBatch);

        #endregion

        public abstract bool Intersects(Ray ray, Point location);
    }
}

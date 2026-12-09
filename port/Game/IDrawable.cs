using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework.Graphics;

namespace IceBreaker
{
    public interface IDrawable
    {
        void Draw(SpriteBatch spriteBatch);
    }
}

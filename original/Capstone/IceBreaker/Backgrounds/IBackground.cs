using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace IceBreaker.Backgrounds
{
    /// <summary>
    /// An interface that all backgrounds should implement
    /// </summary>
    public interface IBackground : IUpdatable, IDrawable
    {
        /// <summary>
        /// Loads the content of for the background, given a content manager, and
        /// should also assign the sprite batch for drawing.
        /// </summary>
        void LoadContent(ContentManager content);
    }
}

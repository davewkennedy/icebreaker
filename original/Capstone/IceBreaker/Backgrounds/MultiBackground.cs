using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace IceBreaker.Backgrounds
{
    /// <summary>
    /// A background that is a collection of other smaller backgrounds
    /// </summary>
    class MultiBackground : IBackground
    {
        /// <summary>
        /// The contained backgrounds
        /// </summary>
        private List<IBackground> children;

        /// <summary>
        /// Creates a new MultiBackground with no children
        /// </summary>
        public MultiBackground()
        {
            children = new List<IBackground>();
        }



        /// <summary>
        /// Adds a new background to the collection
        /// </summary>
        /// <param name="background"></param>
        public void AddBackground(IBackground background)
        {
            children.Add(background);
        }

        #region IBackground Members

        /// <summary>
        /// Loads the content of the child backgrounds
        /// </summary>
        /// <param name="content"></param>
        /// <param name="spriteBatch"></param>
        public void LoadContent(ContentManager content)
        {
            foreach(IBackground background in children)
            {
                background.LoadContent(content);
            }
        }

        /// <summary>
        /// Updates each of the backgrounds
        /// </summary>
        public void Update()
        {
            foreach (IBackground background in children)
            {
                background.Update();
            }
        }

        /// <summary>
        /// Draws all of the backgrounds
        /// </summary>
        public void Draw(SpriteBatch spriteBatch)
        {
            foreach (IBackground background in children)
            {
                background.Draw(spriteBatch);
            }
        }

        #endregion
    }
}

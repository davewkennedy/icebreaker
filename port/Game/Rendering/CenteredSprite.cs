using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace IceBreaker.Rendering
{
    //<><><>
    //This whole class
    class CenteredSprite : GameComponent2D
    {
        private Vector2 location;
        private Texture2D texture;

        public CenteredSprite(Vector2 location, Texture2D texture)
        {
            Vector2 size = new Vector2(texture.Width, texture.Height);
            this.location = location - size / 2;
            this.texture = texture;
        }

        public override Microsoft.Xna.Framework.Rectangle BoundingRectangle
        {
            get 
            {
                // Shouldn't intersect anything...
                return new Rectangle(-10, -10, 0, 0);
            }
        }

        public override void Update()
        {
            // doesn't need to do anything yet
        }

        public override void Draw(Microsoft.Xna.Framework.Graphics.SpriteBatch spriteBatch)
        {
            spriteBatch.Begin(SpriteBlendMode.AlphaBlend, SpriteSortMode.Immediate, SaveStateMode.SaveState);
            spriteBatch.Draw(texture, location, Color.White);
            spriteBatch.EndRestore();
        }
    }
}

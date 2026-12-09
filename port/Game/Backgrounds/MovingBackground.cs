using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;

namespace IceBreaker.Backgrounds
{
    /// <summary>
    /// Implements a background where one giant picture is drawn across the screen
    /// and moves vertically, tiling as needed.  Make sure that the texture
    /// you use can wrap nicely.
    /// </summary>
    public class MovingBackground : IBackground
    {
        protected static int FRAME = 0;

        protected int currentFrame = 0;

        /// <summary>
        /// The path of the image to load when it is time
        /// </summary>
        protected string imagePath;

        /// <summary>
        /// the texture to render as the background
        /// </summary>
        protected Texture2D texture;

        /// <summary>
        /// The speed that the background is moving
        /// </summary>
        protected float speed;

        /// <summary>
        /// The location of the background at the current point in time
        /// </summary>
        protected float location;

        /// <summary>
        /// the tint color of the background
        /// </summary>
        protected Color color;

        /// <summary>
        /// What type of effect ot use on the background
        /// </summary>
        protected SpriteEffects effect;

        /// <summary>
        /// Creates a new moving background with supplied parameters
        /// </summary>
        public MovingBackground(Color color, string imagePath, 
            float speed, SpriteEffects effect)
        {
            this.effect = effect;
            this.color = color;
            this.speed = speed;
            this.imagePath = imagePath;
        }


        #region IBackground Members

        /// <summary>
        /// Loads the content for this background
        /// </summary>
        public void LoadContent(ContentManager content)
        {
            texture = content.Load<Texture2D>(imagePath);
        }

        /// <summary>
        /// Updates the background by moving it a little
        /// </summary>
        public void Update()
        {
            FRAME++;     

            location += (speed) * (FRAME - currentFrame);
            currentFrame = FRAME;

            while (location > GameParameters.SCREEN_WIDTH)
                location -= GameParameters.SCREEN_WIDTH;
        }

        /// <summary>
        /// Draws the background in its current state
        /// </summary>
        public void Draw(SpriteBatch spriteBatch)
        {
            Rectangle sourceRectangle = new Rectangle(0, 0, texture.Width, texture.Height);

            spriteBatch.Begin(SpriteBlendMode.Additive, SpriteSortMode.Immediate, SaveStateMode.SaveState);

            spriteBatch.Draw(texture, new Rectangle((int)location, 0, GameParameters.SCREEN_WIDTH, GameParameters.SCREEN_HEIGHT), sourceRectangle, color, 0, Vector2.Zero, effect, 1);
            spriteBatch.Draw(texture, new Rectangle((int)location - GameParameters.SCREEN_WIDTH, 0, GameParameters.SCREEN_WIDTH, GameParameters.SCREEN_HEIGHT), sourceRectangle, color, 0, Vector2.Zero, effect, 1);

            spriteBatch.EndRestore();
        }
        #endregion
    }
}

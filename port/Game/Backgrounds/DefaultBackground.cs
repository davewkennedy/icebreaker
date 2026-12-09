using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework;

namespace IceBreaker.Backgrounds
{
    /// <summary>
    /// A first draft of the background.  It is not currently used, but
    /// may be used eventually.
    /// </summary>
    public class DefaultBackground : IBackground
    {
        /// <summary>
        /// The image to use for the particles
        /// </summary>
        private Texture2D image;

        /// <summary>
        /// The path to load for the image
        /// </summary>
        private String texturePath;

        /// <summary>
        /// The color to tint the background
        /// </summary>
        private Color color;
        
        /// <summary>
        /// The locations of all of the particles
        /// </summary>
        private Vector2[] locations;

        /// <summary>
        /// The velocities of all of the particles
        /// </summary>
        private Vector2[] velocities;

        /// <summary>
        /// The rotation angles of all of the particles
        /// </summary>
        private float[] angles;

        /// <summary>
        /// the angular velocities of all of the particles
        /// </summary>
        private float[] angularVelocities;

        /// <summary>
        /// The total number of particles
        /// </summary>
        private int amount;

        /// <summary>
        /// The default amount of particles, if no other value is assigned
        /// </summary>
        private int DEFAULT_AMOUNT = 100;
        
        /// <summary>
        /// A random number generator for this class
        /// </summary>
        private Random random;

        /// <summary>
        /// Creates a new default background with a given tint color and texture
        /// </summary>
        /// <param name="color">the tint color for the background</param>
        /// <param name="texturePath">the texture to use</param>
        public DefaultBackground(Color color, string texturePath)
        {
            this.color = color;
            this.texturePath = texturePath;

            random = new Random();
            amount = DEFAULT_AMOUNT;
            locations = new Vector2[amount];
            velocities = new Vector2[amount];
            angles = new float[amount];
            angularVelocities = new float[amount];

            for (int index = 0; index < amount; index++)
            {
                locations[index] = GetRandomLocation();
                velocities[index] = GetRandomVelocity();
                angles[index] = 0;
                angularVelocities[index] = GetRandomAngularVelocity();
            }
        }

        /// <summary>
        /// Creates a new random angular velocity
        /// </summary>
        private float GetRandomAngularVelocity()
        {
            float variation = 0.01f;
            return MathHelper.Lerp(-variation, variation, (float)random.NextDouble());
        }

        /// <summary>
        /// Creates a new random location on the screen
        /// </summary>
        /// <returns></returns>
        private Vector2 GetRandomLocation()
        {
            return new Vector2(
                MathHelper.Lerp(0, GameParameters.SCREEN_WIDTH, (float)random.NextDouble()),
                MathHelper.Lerp(0, GameParameters.SCREEN_HEIGHT, (float)random.NextDouble()));
        }

        /// <summary>
        /// Creates a new random velocity
        /// </summary>
        /// <returns></returns>
        private Vector2 GetRandomVelocity()
        {
            float maxVariation = GameParameters.SCREEN_WIDTH / 1000f;
            return new Vector2(
                GameParameters.SCREEN_WIDTH / 1000f + MathHelper.Lerp(-maxVariation, maxVariation, (float)random.NextDouble()),
                MathHelper.Lerp(-maxVariation, maxVariation, (float)random.NextDouble()));
        }

        /// <summary>
        /// Loads the background's content
        /// </summary>
        public void LoadContent(ContentManager content)
        {
            image = content.Load<Texture2D>(texturePath);
        }

        /// <summary>
        /// Updates the background
        /// </summary>
        public void Update()
        {
            for (int index = 0; index < locations.Length; index++)
            {
                locations[index] += velocities[index];
                angles[index] += angularVelocities[index];
            }

            for (int index = 0; index < locations.Length; index++)
            {
                if (locations[index].X > GameParameters.SCREEN_WIDTH + 256)
                {
                    locations[index] = GetRandomLocation();
                    locations[index].X = -200;
                }
            }
        }

        /// <summary>
        /// Draws the background
        /// </summary>
        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Begin(SpriteBlendMode.Additive, SpriteSortMode.Immediate, SaveStateMode.SaveState);

            for(int index = 0; index < locations.Length; index++)
                spriteBatch.Draw(image, locations[index], new Rectangle(0, 0, 256, 256), color, angles[index], new Vector2(128, 128), 1, SpriteEffects.None, 1);

            spriteBatch.EndRestore();
        }
    }
}

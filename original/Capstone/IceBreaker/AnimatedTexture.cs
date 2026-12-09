using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace IceBreaker
{
    public class AnimatedTexture
    {
        protected int rate = 1;             // Each <rate> updates, the texture switches
        protected int currentTexture = 0;   // The current texture that is used by the model
        protected int updateCounter = 0;    // A counter that increments each update.  Used for rate
        protected int textureCount = 1;     // The number of textures that are being cycles through
        protected Texture2D[] textures;     // The array of textures

        /// <summary>
        /// Initialized to hold 1 texture.
        /// </summary>
        public AnimatedTexture() : this(1) { }

        /// <summary>
        /// Initialized to a variable number of textures that refreshes every update.
        /// </summary>
        /// <param name="count">Number of Textures to be used in the animation.</param>
        public AnimatedTexture(int count) : this(count, 1) { }

        /// <summary>
        /// Initialized to a variable number of textures and a variable refresh rate.
        /// </summary>
        /// <param name="count">Number of Textures to be used in the animation.</param>
        /// <param name="rate">The per update rate of changing to the next texture.  If you don't want it to update and be just one tile, use the default constructor or set this parameter to be 0.</param>
        public AnimatedTexture(int count, int rate)
        {
            this.textureCount = count;
            this.Rate = rate;
            textures = new Texture2D[textureCount];
        }

        /// <summary>
        /// Gets or sets the current texture.
        /// </summary>
        public int CurrentTexture
        {
            get
            {
                return currentTexture;
            }
            set
            {
                currentTexture = value % textureCount;
            }
        }

        /// <summary>
        /// Gets or sets the per update rate of changing to the next texture.
        /// </summary>
        public int Rate
        {
            get
            {
                return rate;
            }
            set
            {
                rate = value;
            }
        }

        /// <summary>
        /// Call this in the LoadContent method.  Loads the textures into the array.
        /// </summary>
        /// <param name="texturesFileName">File name of the texture to be used.  If there are multiple files to be loaded, the file names must end in a number from 1 to n, where n is the number of files to be loaded.  So if you are loading a 16 frame animation of flowing lava, you would pass the string "lava" and the files would be named lava1.png, lava2.png, ... , lava16.png.</param>
        /// <param name="Content">The ContentManager object.  Default name for this that you would pass is "Content".</param>
        public void Load(string texturesFileName, ContentManager Content)
        {
            if (textureCount == 1)
            {
                textures[0] = Content.Load<Texture2D>(texturesFileName);
            }
            else
            {
                for (int index = 0; index < textureCount; index++)
                {
                    string temp = texturesFileName + (index + 1).ToString();
                    textures[index] = Content.Load<Texture2D>(temp);
                }
            }
        }

        /// <summary>
        /// Call this in the Update method.  Updates the texture to be used.
        /// </summary>
        public void Update()
        {
            if (rate != 0)
            {
                updateCounter++;
                if (updateCounter % rate == 0)
                {
                    currentTexture++;
                    if (currentTexture > textureCount - 1)
                    {
                        currentTexture = 0;
                    }
                }
            }
        }

        /// <summary>
        /// Call this in the Draw method of the object (and set TextureEnabled = true). Returns the current texture of the animation.
        /// </summary>
        /// <returns>Current texture to be used for the model.</returns>
        public Texture2D GetCurrentTexture()
        {
            return textures[CurrentTexture];
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;

namespace IceBreaker.Rendering
{
    public class GlowingLabel : GameComponent2D
    {
        protected string text;
        protected Color glowingColor = Color.White;
        protected Color offColor = Color.Gray;
        protected Vector2 location;
        protected SpriteFont font;
        protected int fadeFrames = 20;
        protected int currentFrame = 0;

        public GlowingLabel(string text, Vector2 location, SpriteFont font)
        {
            this.text = text;
            this.location = location;
            this.font = font;
        }

        public GlowingLabel(string text, Vector2 location, SpriteFont font, Color glowingColor, Color offColor)
        {
            this.text = text;
            this.glowingColor = glowingColor;
            this.offColor = offColor;
            this.location = location;
            this.font = font;
        }

        protected Color Interpolate(float ratio)
        {
            return new Color(
                (byte)(offColor.R + (glowingColor.R - offColor.R) * ratio),
                (byte)(offColor.G + (glowingColor.G - offColor.G) * ratio),
                (byte)(offColor.B + (glowingColor.B - offColor.B) * ratio));
        }

        public Vector2 Location
        {
            get
            {
                return location;
            }
            set
            {
                location = value;
            }
        }

        public string Text
        {
            get
            {
                return text;
            }
            set
            {
                text = value;
            }
        }

        public SpriteFont Font
        {
            get
            {
                return font;
            }
            set
            {
                font = value;
            }
        }

        public Color GlowingColor
        {
            get
            {
                return glowingColor;
            }
            set
            {
                glowingColor = value;
            }
        }

        public Color OffColor
        {
            get
            {
                return offColor;
            }
            set
            {
                offColor = value;
            }
        }

        public override void Update()
        {
            if (this.Selected && currentFrame < fadeFrames)
                currentFrame++;
            if (!this.Selected && currentFrame > 0)
                currentFrame--;
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Begin(SpriteBlendMode.AlphaBlend, SpriteSortMode.Immediate, SaveStateMode.SaveState);
            spriteBatch.DrawString(font, text, location, Interpolate((float)currentFrame / fadeFrames));
            spriteBatch.EndRestore();
        }

        public override Rectangle BoundingRectangle
        {
            get 
            {
                Vector2 size = font.MeasureString(text);
                return new Rectangle(
                    (int)location.X, 
                    (int)location.Y, 
                    (int)size.X, 
                    (int)size.Y);
            }
        }
    }
}

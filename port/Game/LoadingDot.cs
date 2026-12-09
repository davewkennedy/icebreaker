using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;

namespace IceBreaker
{
    public class LoadingDot
    {
        protected Texture2D active;
        protected Texture2D inactive;
        protected int rows = 4;
        protected int columns = 4;
        protected int height = 128;
        protected int width = 128;
        protected int maxFrame = 15;
        protected bool isActive = false;
        protected int dotNumber;
        protected Point location;
        protected Vector2 position;
        protected int frameOffset;

        public LoadingDot(Texture2D active, Texture2D inactive, int dotNumber, int totalNumberOfDots)
        {
            this.active = active;
            this.inactive = inactive;
            this.dotNumber = dotNumber;
            frameOffset = -2 * dotNumber;
            location = new Point(0,0);
            position = new Vector2(dotNumber * ((GameParameters.SCREEN_WIDTH-100) / totalNumberOfDots) + 50,
                GameParameters.SCREEN_HEIGHT - 64 );
        }


        protected Rectangle ThisFrame(int row, int column)
        {
            return new Rectangle(column * width, row * height, width, height);
        }


        public void Draw(SpriteBatch spriteBatch, int frameNumber)
        {
            
            frameNumber += frameOffset;
            if (frameNumber < 0)
            {

                frameNumber = (2 * maxFrame) - frameNumber;

            }

            if (frameNumber > (2*maxFrame))
            {

                frameNumber = frameNumber - (2*maxFrame);

                
            }
            while (frameNumber > maxFrame)
            {
                frameNumber -= maxFrame;
            }

            Point location;
            if(isActive)
                location = new Point(frameNumber/columns, frameNumber % columns);
            else
                location = new Point(0,0);

            Rectangle Frame = ThisFrame(location.X, location.Y);
            if (isActive)
                spriteBatch.Draw(active, position, Frame, Color.White, 0.0f, new Vector2(0,0), 0.5f, SpriteEffects.None, 0.0f);
            else
                spriteBatch.Draw(inactive, position, Frame, Color.White, 0.0f, new Vector2(0, 0), 0.5f, SpriteEffects.None, 0.0f);
        }

        public bool Active
        {
            get
            {
                return isActive;
            }
            set
            {
                isActive = value;
            }
        }



    }
}

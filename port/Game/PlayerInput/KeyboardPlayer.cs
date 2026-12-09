using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework;

namespace IceBreaker.PlayerInput
{
    public class KeyboardPlayer : IPlayer
    {
        KeyboardState previousState;
        KeyboardState currentState;
        private float speed = 0;
        private float rotation = 0;

        #region IPlayer Members

        public void Update()
        {
            previousState = currentState;
            currentState = Keyboard.GetState();
            bool down = currentState.IsKeyDown(Keys.Down);
            bool up = currentState.IsKeyDown(Keys.Up);
            bool left = currentState.IsKeyDown(Keys.Left);
            bool right = currentState.IsKeyDown(Keys.Right);

            if (down && up)
            {
                speed = 0;
            }
            else if (left && right)
            {
                speed = 0;
            }
            else if (left && down)
            {
                speed = 1;
                rotation = MathHelper.ToRadians(-45 + 90);
            }
            else if (left && up)
            {
                speed = 1;
                rotation = MathHelper.ToRadians(-135 + 90);
            }
            else if (right && up)
            {
                speed = 1;
                rotation = MathHelper.ToRadians(135 + 90);
            }
            else if (right && down)
            {
                speed = 1;
                rotation = MathHelper.ToRadians(135);
            }
            else if (left)
            {
                speed = 1;
                rotation = MathHelper.ToRadians(0);
            }
            else if (right)
            {
                speed = 1;
                rotation = MathHelper.ToRadians(90 + 90);
            }
            else if (up)
            {
                speed = 1;
                rotation = MathHelper.ToRadians(180 + 90);
            }
            else if (down)
            {
                speed = 1;
                rotation = MathHelper.ToRadians(0 + 90);
            }
            else
            {
                speed = 0;
            }
        }

        public float Rotation
        {
            get 
            {
                return rotation;
            }
        }

        public float Speed
        {
            get 
            {
                return speed;
            }
        }

        public bool IsFiring
        {
            get 
            {
                if(currentState.IsKeyDown(Keys.Space)) return true;
                if (currentState.IsKeyDown(Keys.LeftControl)) return true;
                if (currentState.IsKeyDown(Keys.RightControl)) return true;
                if (currentState.IsKeyDown(Keys.Enter)) return true;
                return false;
            }
        }

        #endregion
    }
}

using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework;

namespace IceBreaker.PlayerInput
{
    class XBoxPlayer : IPlayer
    {
        PlayerIndex index;
        double angle;
        GamePadState currentState;
        GamePadState oldState;

        public XBoxPlayer(PlayerIndex index)
        {
            this.index = index;
        }

        #region IPlayer Members

        public void Update()
        {
            oldState = currentState;
            currentState = GamePad.GetState(index);

            if (currentState.ThumbSticks.Left.X == 0 && currentState.ThumbSticks.Left.Y == 0)
            {
                // do nothing for now....
            }
            else if (currentState.ThumbSticks.Left.X != 0)
            {
                angle = Math.Atan(currentState.ThumbSticks.Left.Y / currentState.ThumbSticks.Left.X);
                if (currentState.ThumbSticks.Left.X > 0)
                    angle += Math.PI;
            }
            else
            {
                if (currentState.ThumbSticks.Left.Y > 0)
                    angle = -Math.PI / 2;
                else
                    angle = Math.PI / 2;
            }

            if (oldState.Buttons.Y == ButtonState.Released &&
                currentState.Buttons.Y == ButtonState.Pressed)
            {
                AdvancedConsole.CycleView();
            }
        }

        public float Rotation
        {
            get 
            {
                return (float)angle;
            }
        }

        public float Speed
        {
            get 
            {
                return  new Vector2(currentState.ThumbSticks.Left.X, currentState.ThumbSticks.Left.Y).Length();
            }
        }

        public bool IsFiring
        {
            get 
            {
                if (currentState.Buttons.A == ButtonState.Pressed) return true;
                if (currentState.Triggers.Right > 0.2f) return true;
                return false;
            }
        }

        #endregion
    }
}

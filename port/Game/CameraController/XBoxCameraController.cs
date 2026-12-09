using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace IceBreaker.CameraController
{
    class XBoxCameraController : ICameraController
    {
        private PlayerIndex playerIndex;
        private float theta = 0;
        private float phi = MathHelper.ToRadians(45);
        private float distance = 15;

        public XBoxCameraController(PlayerIndex playerIndex)
        {
            this.playerIndex = playerIndex;
        }

        #region ICameraController Members

        public float Theta
        {
            get 
            {
                return theta;
            }
        }

        public float Phi
        {
            get 
            {
                return phi;
            }
        }

        public float Distance
        {
            get 
            {
                return distance;
            }
        }

        public void Update()
        {
            GamePadState state = GamePad.GetState(playerIndex);

            theta += state.ThumbSticks.Right.X * 0.03f;
            phi += state.ThumbSticks.Right.Y * -0.03f;

            if (state.Buttons.LeftShoulder == ButtonState.Pressed)
                distance -= 0.1f;
            if (state.Buttons.RightShoulder == ButtonState.Pressed)
                distance += 0.1f;

            float bufferDistance = 0.05f;
            phi = MathHelper.Clamp(phi, bufferDistance, MathHelper.PiOver2 - bufferDistance);
            distance = MathHelper.Clamp(distance, 1, 30);
        }

        #endregion
    }
}

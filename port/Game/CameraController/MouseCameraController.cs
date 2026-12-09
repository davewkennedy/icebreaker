using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace IceBreaker.CameraController
{
#if !XBOX
    public class MouseCameraController : ICameraController
    {
        private Point startLocation;
        private Point distanceStartLocation;
        private float theta = 0;
        private float phi = MathHelper.ToRadians(45);
        private MouseState oldState = VirtualScreen.GetMouseState();
        private float distance = 5;
        private float maxTheta = 0.01f;
        private float maxPhi = 0.01f;
        private float maxDistance = 0.1f;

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
            MouseState currentState = VirtualScreen.GetMouseState();

            if (currentState.LeftButton == ButtonState.Pressed &&
                oldState.LeftButton == ButtonState.Released)
            {
                startLocation = new Point(currentState.X, currentState.Y);
            }

            if (currentState.RightButton == ButtonState.Pressed &&
                oldState.RightButton == ButtonState.Released)
            {
                distanceStartLocation = new Point(currentState.X, currentState.Y);
            }

            if (currentState.LeftButton == ButtonState.Pressed)
            {
                int deltaX = currentState.X - startLocation.X;
                int deltaY = currentState.Y - startLocation.Y;

                theta -= MathHelper.Clamp(deltaX * 0.0001f, -maxTheta, maxTheta);
                phi += MathHelper.Clamp(deltaY * 0.00005f, -maxPhi, maxPhi);

                phi = MathHelper.Clamp(phi, MathHelper.ToRadians(2), MathHelper.ToRadians(85));
                while (theta < 0)
                    theta += (float)(Math.PI * 2);
                while (theta > Math.PI * 2)
                    theta -= (float)(Math.PI * 2);
            }

            if (currentState.RightButton == ButtonState.Pressed)
            {
                // Port fix: measure from where the right-drag began (2008 used startLocation,
                // the last left-click, so zoom jumped when a right-drag started).
                int deltaY = currentState.Y - distanceStartLocation.Y;

                distance += MathHelper.Clamp(deltaY * 0.005f, -maxDistance, maxDistance);

                distance = MathHelper.Clamp(distance, 3, 50);
            }
            
            oldState = currentState;
        }

        #endregion
    }
#endif
}

using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework;

namespace IceBreaker.CameraController
{
    class RobotCameraController : ICameraController
    {
        private const float MIN_DISTANCE = 3;
        private const float MAX_DISTANCE = 30;
        private const float MIN_PHI = 0.1f;
        private const float MAX_PHI = (float)(Math.PI) / 2 - 0.1f;
        private const float MIN_DELTA_DISTANCE = -0.001f;
        private const float MAX_DELTA_DISTANCE = 0.001f;
        private const float MIN_DELTA_PHI = -0.001f;
        private const float MAX_DELTA_PHI = 0.001f;
        private const float MIN_DELTA_THETA = -0.005f;
        private const float MAX_DELTA_THETA = 0.005f;


        private Random random = new Random();
        private float distance = 15;
        private float theta = 0;
        private float phi = MathHelper.ToRadians(45);
        private int jobTimer = 0;

        private float deltaDistance = 0;
        private float deltaPhi = 0;
        private float deltaTheta = 0;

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
            distance += deltaDistance;
            distance = MathHelper.Clamp(distance, MIN_DISTANCE, MAX_DISTANCE);

            phi += deltaPhi;
            phi = MathHelper.Clamp(phi, MIN_PHI, MAX_PHI);

            theta += deltaTheta;
            // no need to clamp... it can loop

            jobTimer--;

            if (jobTimer <= 0)
            {
                distance = MathHelper.Lerp(MIN_DISTANCE, MAX_DISTANCE, (float)random.NextDouble());
                theta = MathHelper.Lerp(0, MathHelper.TwoPi, (float)random.NextDouble());
                phi = MathHelper.Lerp(MIN_PHI, MAX_PHI, (float)random.NextDouble());

                deltaDistance = MathHelper.Lerp(MIN_DELTA_DISTANCE, MAX_DELTA_DISTANCE, (float)random.NextDouble());
                deltaPhi = MathHelper.Lerp(MIN_DELTA_PHI, MAX_DELTA_PHI, (float)random.NextDouble());
                deltaTheta = MathHelper.Lerp(MIN_DELTA_THETA, MAX_DELTA_THETA, (float)random.NextDouble());

                jobTimer = 800;
            }
        }

        #endregion
    }
}

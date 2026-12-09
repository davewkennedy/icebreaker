using System;
using System.Collections.Generic;
using System.Text;

namespace IceBreaker.PlayerInput
{
    public class AIPlayer : IPlayer
    {
        static Random random = new Random();
        int jobTimer = 0;
        float angle = 0;
        float deltaAngle = 0;
        float speed = 0;
        bool firing = false;

        public AIPlayer()
        {
        }

        #region IPlayer Members

        public void Update()
        {
            angle += deltaAngle;

            if (jobTimer <= 0)
            {
                switch (random.Next(7))
                {
                    case 0:
                    case 1:
                        AssignJobAsFire();
                        break;
                    case 2:
                        AssignJobAsRotateLeft();
                        break;
                    case 3:
                        AssignJobAsRotateRight();
                        break;
                    case 4:
                    case 5:
                    case 6:
                        AssignJobAsMoveForward();
                        break;
                }
            }

            jobTimer--;
        }

        private void AssignJobAsMoveForward()
        {
            jobTimer = random.Next(60) + 60;
            speed = 1;
            deltaAngle = 0;
            firing = false;
        }

        private void AssignJobAsRotateRight()
        {
            jobTimer = random.Next(60);
            speed = 0;
            deltaAngle = 0.04f;
            firing = false;
        }

        private void AssignJobAsRotateLeft()
        {
            jobTimer = random.Next(60);
            speed = 0;
            deltaAngle = -0.04f;
            firing = false;
        }

        private void AssignJobAsFire()
        {
            jobTimer = 1;
            speed = 0;
            deltaAngle = 0.00f;
            firing = true;
        }

        public float Rotation
        {
            get 
            {
                return angle;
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
                return  firing;
            }
        }

        #endregion
    }
}

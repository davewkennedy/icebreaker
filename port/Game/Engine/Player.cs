using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework;

namespace IceBreaker.Engine
{
    public class Player
    {
        protected int score;
        protected int lives;

        protected DateTime nextFireTime;

        public Player()
        {
            score = 0;
            lives = 1;

            nextFireTime = DateTime.Now.AddMilliseconds(-300);
        }


        public int Score
        {
            get
            {
                return score;
            }
        }


        public int Lives
        {
            get
            {
                return lives;
            }
        }


        public void FiredBullet()
        {
            nextFireTime = DateTime.Now.AddMilliseconds(300);
        }

        public bool Kill()
        {
            lives--;

            return lives > 0;
        }

        public void AddPoints(int amount)
        {
            score += amount;
        }

        public void RemovePoints(int amount)
        {
            score -= amount;
        }

        public bool AbleToFire()
        {
            return DateTime.Now > nextFireTime;
        }
    }
}

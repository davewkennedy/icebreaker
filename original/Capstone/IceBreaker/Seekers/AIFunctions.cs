using System;
using System.Collections.Generic;
using System.Text;
using LevelGridLibrary;
using Microsoft.Xna.Framework;

namespace IceBreaker.Seekers
{
    public class AIFunctions
    {
        public static float GetAngleToNearestPlayer(Seeker seeker, Level level)
        {
            Vector3 relativeLocation = new Vector3();
            float currentBest = float.MaxValue;

            foreach (PlayerShip ship in level.PlayerShips)
            {
                if (!ship.IsAlive())
                    continue;

                if ((seeker.Location - ship.Location).LengthSquared() < currentBest)
                {
                    relativeLocation = seeker.Location - ship.Location;
                    currentBest = relativeLocation.LengthSquared();
                }
            }

            float angle = (float)Math.Atan(relativeLocation.X / relativeLocation.Z);
            if (relativeLocation.Z < 0)
                angle += MathHelper.Pi;
            angle += MathHelper.Pi;
            return angle;
        }

        public static Vector3 MoveInDirection(float angle)
        {
            Vector3 movement = new Vector3(
                (float)(Seeker.MAX_SPEED * Math.Sin(angle)),
                0,
                (float)(Seeker.MAX_SPEED * Math.Cos(angle)));

            return movement;
        }
    }
}

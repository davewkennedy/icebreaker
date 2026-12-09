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

            // Port fix: the 2008 code was Atan(X / Z), plus Pi when Z < 0, plus Pi. With no
            // living ship, relativeLocation stays zero and 0/0 is NaN, which made every
            // seeker's position NaN (and hung the MonoGame collision loop). Atan2 gives the
            // same angle for every other input and 0 for the zero vector.
            float angle = (float)Math.Atan2(relativeLocation.X, relativeLocation.Z);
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

using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework;
using LevelGridLibrary;

namespace IceBreaker.Seekers
{
    class Cyanide : Seeker
    {
        public Cyanide(Vector3 location)
            : base(location)
        {
        }

        public override SeekerType Type
        {
            get
            {
                return SeekerType.CYANIDE;
            }
        }

        public override Vector3 Think(Level level)
        {
            float angle = AIFunctions.GetAngleToNearestPlayer(this, level);
            return AIFunctions.MoveInDirection(angle);
        }
    }
}

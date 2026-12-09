using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework;
using LevelGridLibrary;

namespace IceBreaker.Seekers
{
    class Yeller : Seeker
    {
        public Yeller(Vector3 location)
            : base(location)
        {
        }

        public override SeekerType Type
        {
            get
            {
                return SeekerType.YELLER;
            }
        }

        public override Vector3 Think(Level level)
        {
            float angle = AIFunctions.GetAngleToNearestPlayer(this, level);
            return AIFunctions.MoveInDirection(angle);
        }

 
    }
}

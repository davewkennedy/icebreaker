using System;
using System.Collections.Generic;
using System.Text;

namespace IceBreaker.PlayerInput
{
    public interface IPlayer
    {
        void Update();

        float Rotation
        {
            get;
        }

        float Speed
        {
            get;
        }

        bool IsFiring
        {
            get;
        }
    }
}

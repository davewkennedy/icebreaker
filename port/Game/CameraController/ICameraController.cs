using System;
using System.Collections.Generic;
using System.Text;

namespace IceBreaker.CameraController
{
    public interface ICameraController
    {
        float Theta
        {
            get;
        }

        float Phi
        {
            get;
        }

        float Distance
        {
            get;
        }

        void Update();
    }
}

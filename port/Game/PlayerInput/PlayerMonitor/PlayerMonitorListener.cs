using System;
using System.Collections.Generic;
using System.Text;

namespace IceBreaker.PlayerInput
{
    public interface PlayerMonitorListener
    {
        void PlayerMonitorChanged(PlayerMonitor monitor);
    }
}

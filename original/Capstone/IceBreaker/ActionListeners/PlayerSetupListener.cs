using System;
using System.Collections.Generic;
using System.Text;
using IceBreaker.PlayerInput;
using IceBreaker.Rendering;

namespace IceBreaker.ActionListeners
{
    public class PlayerSetupListener : PlayerMonitorListener
    {
        ThreeStateButton onePlayer;
        ThreeStateButton twoPlayers;
        ThreeStateButton threePlayers;
        ThreeStateButton fourPlayers;

        public PlayerSetupListener(
            PlayerMonitor monitor,
            ThreeStateButton onePlayer,
            ThreeStateButton twoPlayers,
            ThreeStateButton threePlayers,
            ThreeStateButton fourPlayers)
        {
            this.onePlayer = onePlayer;
            this.twoPlayers = twoPlayers;
            this.threePlayers = threePlayers;
            this.fourPlayers = fourPlayers;

            monitor.AddPlayerMonitorListener(this);
            this.PlayerMonitorChanged(monitor);
        }

        #region PlayerMonitorListener Members

        public void PlayerMonitorChanged(PlayerMonitor monitor)
        {
            onePlayer.State = MenuButtonState.DISABLED;
            twoPlayers.State = MenuButtonState.DISABLED;
            threePlayers.State = MenuButtonState.DISABLED;
            fourPlayers.State = MenuButtonState.DISABLED;

            switch (monitor.TotalPlayers)
            {
                case 0:
                    break;
                case 1:
                    onePlayer.State = MenuButtonState.ENABLED;
                    break;
                case 2:
                    onePlayer.State = MenuButtonState.ENABLED;
                    twoPlayers.State = MenuButtonState.ENABLED;
                    break;
                case 3:
                    onePlayer.State = MenuButtonState.ENABLED;
                    twoPlayers.State = MenuButtonState.ENABLED;
                    threePlayers.State = MenuButtonState.ENABLED;
                    break;
                case 4:
                    onePlayer.State = MenuButtonState.ENABLED;
                    twoPlayers.State = MenuButtonState.ENABLED;
                    threePlayers.State = MenuButtonState.ENABLED;
                    fourPlayers.State = MenuButtonState.ENABLED;
                    break;
                default:
                    break;
            }
        }

        #endregion
    }
}

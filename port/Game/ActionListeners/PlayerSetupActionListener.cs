using System;
using System.Collections.Generic;
using System.Text;

namespace IceBreaker
{
    class PlayerSetupActionListener : ActionListener
    {
        IceBreaker mainGame;

        public PlayerSetupActionListener(IceBreaker mainGame)
        {
            this.mainGame = mainGame;
        }

        #region ActionListener Members

        public void ActionPerformed()
        {
            mainGame.GameState = GameState.PLAYER_SETUP;
        }

        #endregion
    }
}

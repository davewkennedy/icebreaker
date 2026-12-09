using System;
using System.Collections.Generic;
using System.Text;

namespace IceBreaker
{
    class CreditsActionListener : ActionListener
    {
        IceBreaker mainGame;

        public CreditsActionListener(IceBreaker mainGame)
        {
            this.mainGame = mainGame;
        }

        #region ActionListener Members

        public void ActionPerformed()
        {
            mainGame.GameState = GameState.CREDITS;
        }

        #endregion
    }
}

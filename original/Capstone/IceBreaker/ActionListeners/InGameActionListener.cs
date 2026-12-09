using System;
using System.Collections.Generic;
using System.Text;

namespace IceBreaker
{
    class InGameActionListener : ActionListener
    {
        IceBreaker mainGame;

        public InGameActionListener(IceBreaker mainGame)
        {
            this.mainGame = mainGame;
        }

        #region ActionListener Members

        public void ActionPerformed()
        {
            mainGame.GameState = GameState.IN_GAME;
        }

        #endregion
    }
}

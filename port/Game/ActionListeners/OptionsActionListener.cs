using System;
using System.Collections.Generic;
using System.Text;

namespace IceBreaker
{
    class OptionsActionListener : ActionListener
    {
        IceBreaker mainGame;

        public OptionsActionListener(IceBreaker mainGame)
        {
            this.mainGame = mainGame;
        }

        #region ActionListener Members

        public void ActionPerformed()
        {
            mainGame.GameState = GameState.MAIN_MENU;//Options don't work right now, so just stay in menu
        }

        #endregion
    }
}

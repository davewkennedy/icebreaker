using System;
using System.Collections.Generic;
using System.Text;

namespace IceBreaker.ActionListeners
{
    public class MainMenuActionListener : ActionListener
    {
        IceBreaker mainGame;

        public MainMenuActionListener(IceBreaker mainGame)
        {
            this.mainGame = mainGame;
        }

        #region ActionListener Members

        public void ActionPerformed()
        {
            mainGame.GameState = GameState.MAIN_MENU;
        }

        #endregion
    }
}

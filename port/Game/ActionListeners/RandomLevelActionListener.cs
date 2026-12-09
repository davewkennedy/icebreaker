using System;
using System.Collections.Generic;
using System.Text;

namespace IceBreaker
{
    class RandomLevelActionListener : ActionListener
    {
        IceBreaker mainGame;

        public RandomLevelActionListener(IceBreaker mainGame)
        {
            this.mainGame = mainGame;
        }

        #region ActionListener Members

        public void ActionPerformed()
        {
            mainGame.SetLevel(-1);
            mainGame.GameState = GameState.PLAYER_SETUP;
        }

        #endregion
    }
}

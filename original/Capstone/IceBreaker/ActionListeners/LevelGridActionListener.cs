using System;
using System.Collections.Generic;
using System.Text;

namespace IceBreaker
{
    class LevelGridActionListener : ActionListener
    {
        IceBreaker mainGame;

        public LevelGridActionListener(IceBreaker mainGame)
        {
            this.mainGame = mainGame;
        }

        #region ActionListener Members

        public void ActionPerformed()
        {
                mainGame.GameState = GameState.LEVEL_GRID;
        }

        #endregion
    }
}

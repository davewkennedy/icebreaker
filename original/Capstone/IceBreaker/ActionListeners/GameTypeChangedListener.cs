using System;
using System.Collections.Generic;
using System.Text;

namespace IceBreaker
{
    class GameTypeChangedListener : ActionListener
    {
        IceBreaker mainGame;
        GameState nextState;
        GameType type;

        public GameTypeChangedListener(IceBreaker mainGame, GameType type, GameState nextState)
        {
            this.mainGame = mainGame;
            this.nextState = nextState;
            this.type = type;
        }

        #region ActionListener Members

        public void ActionPerformed()
        {
            mainGame.GameType = type;
            mainGame.GameState = nextState;
        }

        #endregion
    }
}

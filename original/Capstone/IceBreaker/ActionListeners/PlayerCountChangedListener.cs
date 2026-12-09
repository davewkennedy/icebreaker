using System;
using System.Collections.Generic;
using System.Text;

namespace IceBreaker
{
    class PlayerCountChangedListener : ActionListener
    {
        IceBreaker mainGame;
        GameState nextState;
        int count;

        public PlayerCountChangedListener(IceBreaker mainGame, int count, GameState nextState)
        {
            Console.WriteLine(count + "*");
            this.mainGame = mainGame;
            this.nextState = nextState;
            this.count = count;
        }

        #region ActionListener Members

        public void ActionPerformed()
        {
            Console.WriteLine("Setting players: " + count);
            mainGame.TotalPlayers = count;
            mainGame.GameState = nextState;
        }

        #endregion
    }
}

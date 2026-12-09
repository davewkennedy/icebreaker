using System;
using System.Collections.Generic;
using System.Text;
using IceBreaker.PlayerInput;

namespace IceBreaker
{
    class DemoActionListener : ActionListener
    {
        private Random random;
        private IceBreaker mainGame;

        public DemoActionListener(IceBreaker mainGame)
        {
            random = new Random();
            this.mainGame = mainGame;
        }

        #region ActionListener Members

        public void ActionPerformed()
        {
            int maxPlayers = 1;
            int totalLevels = 150;

            int totalPlayers = random.Next(maxPlayers) + 1;
            IPlayer[] players = new IPlayer[totalPlayers];

            for (int index = 0; index < players.Length; index++)
                players[index] = new AIPlayer();

            mainGame.GameState = GameState.DEMO_MODE;
            mainGame.SetLevel(random.Next(totalLevels), players);

        }

        #endregion
    }
}

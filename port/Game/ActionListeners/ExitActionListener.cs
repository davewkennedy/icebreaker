using System;
using System.Collections.Generic;
using System.Text;

namespace IceBreaker
{
    class ExitActionListener : ActionListener
    {
        IceBreaker mainGame;

        public ExitActionListener(IceBreaker mainGame)
        {
            this.mainGame = mainGame;
        }

        #region ActionListener Members

        public void ActionPerformed()
        {
            mainGame.PerformExit();
        }

        #endregion
    }
}

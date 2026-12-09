using System;
using System.Collections.Generic;
using System.Text;
using IceBreaker.Rendering;

namespace IceBreaker
{
    class LevelSelectedActionListener : ActionListener
    {
        IceBreaker mainGame;
        LevelGridRenderer levelGridRenderer;

        public LevelSelectedActionListener(IceBreaker mainGame, LevelGridRenderer levelGridRenderer)
        {
            this.levelGridRenderer = levelGridRenderer;
            this.mainGame = mainGame;
        }

        #region ActionListener Members

        public void ActionPerformed()
        {
            mainGame.GameState = GameState.LEVEL_PREVIEW;
            mainGame.SetLevel(levelGridRenderer.SelectedLevel);
        }

        #endregion
    }
}

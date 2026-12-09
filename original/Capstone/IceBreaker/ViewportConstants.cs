using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework.Graphics;

namespace IceBreaker
{
    public static class ViewportConstants
    {
        public static Viewport GetViewport(int totalPlayers, int playerNumber)
        {
            if (totalPlayers == 1)
            {
                Viewport viewport = new Viewport();
                viewport.X = 0;
                viewport.Y = 0;
                viewport.Width = GameParameters.SCREEN_WIDTH;
                viewport.Height = GameParameters.SCREEN_HEIGHT;
                return viewport;
            }
            if (totalPlayers == 2)
            {
                if (playerNumber == 0)
                {
                    Viewport viewport = new Viewport();
                    viewport.X = 0;
                    viewport.Y = 0;
                    viewport.Width = GameParameters.SCREEN_WIDTH;
                    viewport.Height = GameParameters.SCREEN_HEIGHT / 2;
                    return viewport;
                }
                if (playerNumber == 1)
                {
                    Viewport viewport = new Viewport();
                    viewport.X = 0;
                    viewport.Y = GameParameters.SCREEN_HEIGHT / 2;
                    viewport.Width = GameParameters.SCREEN_WIDTH;
                    viewport.Height = GameParameters.SCREEN_HEIGHT / 2;
                    return viewport;
                }
            }
            if (totalPlayers == 3)
            {
                if (playerNumber == 0)
                {
                    Viewport viewport = new Viewport();
                    viewport.X = 0;
                    viewport.Y = 0;
                    viewport.Width = GameParameters.SCREEN_WIDTH ;
                    viewport.Height = GameParameters.SCREEN_HEIGHT / 2;
                    return viewport;
                }
                if (playerNumber == 1)
                {
                    Viewport viewport = new Viewport();
                    viewport.X = GameParameters.SCREEN_WIDTH / 2;
                    viewport.Y = 0;
                    viewport.Width = GameParameters.SCREEN_WIDTH / 2;
                    viewport.Height = GameParameters.SCREEN_HEIGHT / 2;
                    return viewport;
                }
                if (playerNumber == 2)
                {
                    Viewport viewport = new Viewport();
                    viewport.X = 0;
                    viewport.Y = GameParameters.SCREEN_HEIGHT / 2;
                    viewport.Width = GameParameters.SCREEN_WIDTH / 2;
                    viewport.Height = GameParameters.SCREEN_HEIGHT / 2;
                    return viewport;
                }
            }

            if (totalPlayers == 4)
            {
                if (playerNumber == 0)
                {
                    Viewport viewport = new Viewport();
                    viewport.X = 0;
                    viewport.Y = 0;
                    viewport.Width = GameParameters.SCREEN_WIDTH / 2;
                    viewport.Height = GameParameters.SCREEN_HEIGHT / 2;
                    return viewport;
                }
                if (playerNumber == 1)
                {
                    Viewport viewport = new Viewport();
                    viewport.X = GameParameters.SCREEN_WIDTH / 2;
                    viewport.Y = 0;
                    viewport.Width = GameParameters.SCREEN_WIDTH / 2;
                    viewport.Height = GameParameters.SCREEN_HEIGHT / 2;
                    return viewport;
                }
                if (playerNumber == 2)
                {
                    Viewport viewport = new Viewport();
                    viewport.X = 0;
                    viewport.Y = GameParameters.SCREEN_HEIGHT / 2;
                    viewport.Width = GameParameters.SCREEN_WIDTH / 2;
                    viewport.Height = GameParameters.SCREEN_HEIGHT / 2;
                    return viewport;
                }
                if (playerNumber == 3)
                {
                    Viewport viewport = new Viewport();
                    viewport.X = GameParameters.SCREEN_WIDTH / 2;
                    viewport.Y = GameParameters.SCREEN_HEIGHT / 2;
                    viewport.Width = GameParameters.SCREEN_WIDTH / 2;
                    viewport.Height = GameParameters.SCREEN_HEIGHT / 2;
                    return viewport;
                }
            }

            return new Viewport();
        }
        
    }
}

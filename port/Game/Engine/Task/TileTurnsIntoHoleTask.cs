using System;
using System.Collections.Generic;
using System.Text;
using LevelGridLibrary;

namespace IceBreaker.Engine.Task
{
    public class TurnTileIntoHoleTask : ServerTask
    {
        protected int tile;

        public TurnTileIntoHoleTask(int tileIndex)
        {
            tile = tileIndex;
        }


        public ServerTaskType Type
        {
            get
            {
                return ServerTaskType.TILE_TURNS_INTO_HOLE;
            }
        }

        public int Tile
        {
            get
            {
                return tile;
            }
        }
    }
}

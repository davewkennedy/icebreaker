using System;
using System.Collections.Generic;
using System.Text;
using LevelGridLibrary;

namespace IceBreaker.Engine.Task
{
    public class PyramidDamagedTask : ServerTask
    {
        protected int tile;

        public PyramidDamagedTask(int tileIndex)
        {
            tile = tileIndex;
        }


        public ServerTaskType Type
        {
            get
            {
                return ServerTaskType.PYRAMID_DAMAGED;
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

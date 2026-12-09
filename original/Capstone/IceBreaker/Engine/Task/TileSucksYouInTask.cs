using System;
using System.Collections.Generic;
using System.Text;
using LevelGridLibrary;

namespace IceBreaker.Engine.Task
{
    public class TileSucksYouInTask : ServerTask
    {
        protected int tile;
        protected int terrainType;

        public TileSucksYouInTask(int tileIndex, TerrainType terrain)
        {
            tile = tileIndex;
            terrainType = TerrainTypeConverter.getValue( terrain );
        }


        public ServerTaskType Type
        {
            get
            {
                return ServerTaskType.TILE_SUCKS_YOU_IN;
            }
        }

        public int Tile
        {
            get
            {
                return tile;
            }
        }

        public int TerrainType
        {
            get
            {
                return terrainType;
            }
        }
    }
}

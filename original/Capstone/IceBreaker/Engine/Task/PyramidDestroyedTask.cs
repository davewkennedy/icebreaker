using System;
using System.Collections.Generic;
using System.Text;
using LevelGridLibrary;

namespace IceBreaker.Engine.Task
{
    public class PyramidDestroyedTask : ServerTask
    {
        protected int tile;
        protected int objectType;
        protected GameObject ship;

        public PyramidDestroyedTask(int tileIndex, ObjectType obj, GameObject ship )
        {
            tile = tileIndex;
            objectType = ObjectTypeConverter.getValue(obj);
            this.ship = ship;            
        }


        public ServerTaskType Type
        {
            get
            {
                return ServerTaskType.PYRAMID_DESTROYED;
            }
        }

        public int Tile
        {
            get
            {
                return tile;
            }
        }

        public int ObjectType
        {
            get
            {
                return objectType;
            }
        }

        public GameObject Ship
        {
            get
            {
                return ship;
            }
        }
    }
}

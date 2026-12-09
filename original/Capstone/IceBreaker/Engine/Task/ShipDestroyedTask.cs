using System;
using System.Collections.Generic;
using System.Text;

namespace IceBreaker.Engine.Task
{
    public class ShipDestroyedTask : ServerTask
    {
        protected int index;
        protected PlayerShip ship;

        public ShipDestroyedTask(PlayerShip ship, int shipIndex)
        {
            this.ship = ship;
            this.index = shipIndex;
        }

        public int ShipIndex
        {
            get
            {
                return index;
            }
        }


        public PlayerShip Ship
        {
            get
            {
                return ship;
            }
        }

        public ServerTaskType Type
        {
            get
            {
                return ServerTaskType.SHIP_DESTROYED;
            }
        }
    }
}

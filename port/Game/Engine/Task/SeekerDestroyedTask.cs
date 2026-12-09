using System;
using System.Collections.Generic;
using System.Text;

namespace IceBreaker.Engine.Task
{
    public class SeekerDestroyedTask : ServerTask
    {
        protected int index;
        protected Seeker seeker;

        public SeekerDestroyedTask(Seeker seeker, int seekerIndex)
        {
            this.seeker = seeker;
            this.index = seekerIndex;
        }

        public int SeekerIndex
        {
            get
            {
                return index;
            }
        }


        public Seeker SeekerShip
        {
            get
            {
                return seeker;
            }
        }

        public ServerTaskType Type
        {
            get
            {
                return ServerTaskType.SEEKER_DESTROYED;
            }
        }
    }
}

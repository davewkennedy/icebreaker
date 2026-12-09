using System;
using System.Collections.Generic;
using System.Text;

namespace IceBreaker.Engine.Task
{
    public class NewMobileObjectTask : PhysicsTask
    {
        protected GameObject mobileObject;

        public NewMobileObjectTask(GameObject obj)
        {
            mobileObject = obj;
        }

        public PhysicsTaskType Type
        {
            get
            {
                return PhysicsTaskType.NEW_MOBILE_OBJECT;
            }
        }


        public GameObject Object
        {
            get
            {
                return mobileObject;
            }
        }
    }
}

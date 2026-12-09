using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework;

namespace IceBreaker.Engine.Task
{
    public class MoveGameObjectTask : PhysicsTask
    {
        protected Vector3 movement;
        protected GameObject mobileObject;

        public MoveGameObjectTask(GameObject obj, Vector3 movement)
        {
            mobileObject = obj;
            this.movement = movement;
        }

        public PhysicsTaskType Type
        {
            get
            {
                return PhysicsTaskType.MOVE_MOBILE_OBJECT;
            }
        }


        public GameObject Object
        {
            get
            {
                return mobileObject;
            }
        }


        public Vector3 Movement
        {
            get
            {
                return movement;
            }
        }

    }
}

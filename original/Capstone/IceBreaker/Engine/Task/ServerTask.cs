using System;
using System.Collections.Generic;
using System.Text;

namespace IceBreaker.Engine.Task
{
    public interface ServerTask
    {
        ServerTaskType Type
        {
            get;
        }
    }
}

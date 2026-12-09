using System;
using LevelGridLibrary;

/// <summary>
/// An Engine updates all of the game state and sends it to the User Interface.
/// </summary>
/// 

namespace IceBreaker.Engine
{
    public interface ClientEngine
    {
        void Exit();

        void Fire();

        void ChangeDirection(byte direction);

        void ChangeSpeed(byte value);

        Level getLevel();

        //void Register(EngineListener listener);
    }
}
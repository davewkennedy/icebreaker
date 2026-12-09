using System;
using LevelGridLibrary;

/// <summary>
/// An Engine updates all of the game state and sends it to the User Interface.
/// </summary>
/// 

namespace IceBreaker.Engine
{
    public interface Engine
    {
        void Exit( int id );

        void Fire( int id );

        void ChangeDirection( int id, byte direction );

        void ChangeSpeed( int id, byte value );

        Level getLevel();

        void Register( ServerEngineListener listener);
    }
}
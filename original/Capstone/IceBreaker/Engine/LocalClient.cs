using System;
using LevelGridLibrary;
using Microsoft.Xna.Framework;
using System.Collections.Generic;

/// <summary>
/// This is on the client side.
/// </summary>
namespace IceBreaker.Engine
{
    public class LocalClient : ServerEngineListener
    {
        protected Level level;

        public LocalClient( /*Player player,*/ Level level, ServerEngine engine )
        {
            this.level = level;
            engine.Register( this );
        }

        public void StatUpdate(int lives, int points)
        {
        }

        public void TileUpdate(int index, int terrainType, int structure)
        {
        }

        public void ObjectStatusUpdate(int id, Vector3 position, Vector3 velocity, Vector3 direction, short action)
        {
        }

        public void ObjectInfoUpdate(int id, string name, short type)
        {
        }

        public void DestroyObject(int id)
        {
        }

        public void CreateObject(int id)
        {
        }

        public void ServerClosed()
        {
        }
    }
}
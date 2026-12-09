using System;
using Microsoft.Xna.Framework;
using System.Collections.Generic;

/// <summary>
/// Summary description for Class1
/// </summary>
namespace IceBreaker.Engine
{
    public interface ServerEngineListener
    {
        void ServerClosed();

       /*
        void StatUpdate(int lives, int points);

        void TileUpdate(int index, int terrainType, int structure);

        void ObjectStatusUpdate(int id, Vector3 position, Vector3 velocity, Vector3 direction, short action);

        void ObjectInfoUpdate(int id, string name, short type);

        void DestroyObject(int id);

        void CreateObject(int id);
       */
    }
}
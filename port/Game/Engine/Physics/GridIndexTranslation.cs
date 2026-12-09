using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework;

namespace IceBreaker.Engine.Physics
{
    /**
     * Sorry that this class is a mess.  There really aren't descriptive variable names that could be used.
     * However, it works.  If you would like a simpler function, RB has one that is much easier to understand
     * in the LevelRenderer(?) class.  It seems to work for all tiles, but I can't be sure.
     * 
     * This class' getIndex function was unit tested from -10 million to 10 million.  It worked.
     * Plus I know math anyway and I can prove that it works (barring a problem with offsets).
     */
    class GridIndexTranslation
    {

        static public int GetIndex2(Vector3 location)
        {
            Point gridPoint = GetRowAndColumn(location);

            if ( gridPoint.X < 0 || gridPoint.Y < 0 || gridPoint.X > 13 || gridPoint.Y > 13 )
                return -1;
            else
                return gridPoint.X * 14 + gridPoint.Y;
        }

        static public Point GetRowAndColumn(Vector3 location)
        {
            float cellSize = 2;
            float distance = (float)(cellSize * Math.Sqrt(2));
            float halfDistance = distance / 2f;

            int column = (int)(location.X / halfDistance);

            if (column % 2 == 0)
            {
                return new Point((int)(Math.Round(location.Z / distance)), (int)(location.X / halfDistance + (location.X > 0 ? 0.5f : -0.5f)));
            }
            else
            {
                return new Point((int)(Math.Round(location.Z / distance + 0.5f)), (int)(location.X / halfDistance + (location.X > 0 ? 0.5f : -0.5f)));
            }
        }

        static public Vector3 GetTileCenter(int index)
        {
            Vector3 location = GetLocation(index);

            //location.X = location.X + 1.412f;

            return location;
        }

        static public Vector3 GetLocation(int index)
        {
            float cellSize = 2;
            float distance = (float)(cellSize * Math.Sqrt(cellSize));
            int row = index / 14;
            int column = index % 14;

            Vector3 location = new Vector3();

            if (column % 2 == 0)
            {
                location.X = column * distance / 2;
                location.Z = row * distance;
            }
            else
            {
                location.X = distance / 2 + ((column - 1) * distance / 2);
                location.Z = distance / 2 + ((row - 1) * distance);
            }

            return location;
        }

        static public int GetIndex(Vector3 location)
        {
            Vector3 translated, gridLocation;

            translated = LocationTranslate(location);

            gridLocation = GetIndexFromTranslated(translated);

            return GridToIndex(gridLocation);
        }
        
        
        static private int GridToIndex(Vector3 gridLocation)
        {
            int gameGridIndex;
            Vector3 index = new Vector3();

            index.X = gridLocation.X;
            index.Y = gridLocation.Y;

            //not sure about the greater than
            if (index.X < 0 || index.X > 21)
                return -1;
            else if (index.X < 15)
            {
                int a = 14 - (int)index.X;
                index.Y -= a;

                //if (index.Y < 0 || index.Y > (2 * index.X) + 1))
                if (index.Y < 0)
                    return -1;

                int y0 = 14 * a;
                int b = (((int)index.Y + 1) / 2) * 14;

                gameGridIndex = y0 + (int)index.Y + b;
            }
            else
            {
                int a = (int)index.X - 15;
                int g = 21 - (int)index.X;
                index.Y -= a;

                if (index.Y < 0 || index.Y > (g * 2) + 1)
                    return -1;

                int y0 = (a * 2) + 1;
                int b = ((int)index.Y / 2) * 14;
                gameGridIndex = y0 + (int)index.Y + b;
            }
            if (gameGridIndex > 195)
                return -1;

            return gameGridIndex;
        }

        static private Vector3 GetIndexFromTranslated(Vector3 vector)
        {
            Vector3 index = new Vector3();
            Vector3 gridIndex = new Vector3();

            index.X = vector.X;
            index.Y = vector.Y;

            //0,0 is in tile 0.  However, tile 0 is not the top left of the tileset now
            //  because we changed coordinate systems
            index.X += (float)29;
            index.Y += (float)1;

            //These two are because negative numbers round towards 0 and not down.
            if (index.X < 0)
                index.X -= (float)2.0;

            if (index.Y < 0)
                index.Y -= (float)2.0;

            //Tiles are 2 units, so this converts it from unit:units to unit:tiles
            gridIndex.X = (float)((int)Math.Round(index.X) / 2);
            gridIndex.Y = (float)((int)Math.Round( index.Y ) / 2);

            return gridIndex;
        }


        static private Vector3 LocationTranslate(Vector3 original)
        {
            Vector3 newVector = new Vector3();

            newVector.Y = (float)((original.X + original.Z) / Math.Sqrt(2));
            newVector.X = (float)((original.X - original.Z) / Math.Sqrt(2));

            return newVector;
        }


    }
}

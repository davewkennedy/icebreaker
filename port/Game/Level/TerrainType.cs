using System;
using System.Collections.Generic;
using System.Text;

namespace LevelGridLibrary
{
    /// <summary>
    /// An enumeration of all of the different terrain types found in the game
    /// </summary>
    public enum TerrainType
    {
        DESERT_1 = 1,
        DESERT_2 = 2,
        DESERT_3 = 3,
        DESERT_4 = 4,
        DESERT_5 = 5,
        GRASSLAND_1 = 6,
        GRASSLAND_2 = 7,
        GRASSLAND_3 = 8,
        GRASSLAND_4 = 9,
        GRASSLAND_5 = 10,
        GRASSLAND_6 = 11,
        VOLCANIC_1 = 12,
        VOLCANIC_2 = 13,
        VOLCANIC_3 = 14,
        VOLCANIC_4 = 15,
        VOLCANIC_5 = 16,
        ICE_1 = 17,
        ICE_2 = 18,
        ICE_3 = 19,
        ICE_4 = 20,
        LAVA_1 = 21,
        LAVA_2 = 22,
        PIT_1 = 23,
        PIT_2 = 24,
        PIT_3 = 25,
        PIT_4 = 26,
        PIT_5 = 27,
        PIT_6 = 28,
        PIT_7 = 29,
        PIT_8 = 30,
        PIT_9 = 31,
        PIT_10 = 32,
        PIT_11 = 34,
        PIT_12 = 35,
        SLIME_1 = 36,
        SLIME_2 = 37,
        UNDERWATER_1 = 38,
        UNDERWATER_2 = 39,
        UNDERWATER_3 = 40,
        UNDERWATER_4 = 41,
        UNDERWATER_5 = 42,
        SWAMP_1 = 45,
        SWAMP_2 = 46,
        SWAMP_3 = 47,
        SWAMP_4 = 48,
        LAVA_ANIMATED = 49,
        SLIME_ANIMATED = 50,
        PIT_ANIMATED = 51
    }

    /// <summary>
    /// Converts between TerrainTypes and integer representations of them
    /// </summary>
    public class TerrainTypeConverter
    {
        public static Random random = new Random();

        public static TerrainType getType(int value)
        {
            return (TerrainType)value;
        }

        public static int getValue(TerrainType terrainType)
        {
            return (int)terrainType;
        }

        internal static TerrainType getRandomType()
        {
            int value = -1;
            while (value == -1)
            {
                value = random.Next(51) + 1;

                if (value == 33) value = -1;
                if (value == 43) value = -1;
                if (value == 44) value = -1;
            }

            
            return (TerrainType)(value);
        }

        internal static bool IsValid(TerrainType type)
        {
            if (type == TerrainType.PIT_1) return false;
            if (type == TerrainType.PIT_2) return false;
            if (type == TerrainType.PIT_3) return false;
            if (type == TerrainType.PIT_4) return false;
            if (type == TerrainType.PIT_5) return false;
            if (type == TerrainType.PIT_6) return false;
            if (type == TerrainType.PIT_7) return false;
            if (type == TerrainType.PIT_8) return false;
            if (type == TerrainType.PIT_9) return false;
            if (type == TerrainType.PIT_10) return false;
            if (type == TerrainType.PIT_11) return false;
            if (type == TerrainType.PIT_12) return false;
            if (type == TerrainType.LAVA_1) return false;
            if (type == TerrainType.LAVA_2) return false;
            if (type == TerrainType.LAVA_ANIMATED) return false;
            if (type == TerrainType.PIT_ANIMATED) return false;
            return true;
        }
    }
}

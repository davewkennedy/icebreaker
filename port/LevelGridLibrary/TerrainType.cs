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
        public static TerrainType getType(int value)
        {
            return (TerrainType)value;
        }

        public static int getValue(TerrainType terrainType)
        {
            return (int)terrainType;
        }
    }
}

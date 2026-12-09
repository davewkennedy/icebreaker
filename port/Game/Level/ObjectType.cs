using System;
using System.Collections.Generic;
using System.Text;

namespace LevelGridLibrary
{
    /// <summary>
    /// An enumeration for the different object types in the game.
    /// </summary>
    public enum ObjectType
    {
        NONE = 0,
        BLUE_PYRAMID = 1,
        RED_PYRAMID = 2,
        GREEN_PYRAMID = 3,
        PURPLE_PYRAMID = 4,
        ROCK_1 = 9,
        ROCK_2 = 10,
        ROCK_3 = 11,
        ROCK_4 = 12,
        ROCK_5 = 13,
        ROCK_6 = 14,
        ROCK_7 = 15,
        ROCK_8 = 16,
        ROCK_9 = 17,
        ROCK_10 = 18,
        ROCK_11 = 19,
        ROCK_12 = 20,
        RAINBOW_PYRAMID = 21,
        CONCRETE_PYRAMID = 22,
        PLAYER = 101,
        BULLET = 102
    }

    /// <summary>
    /// Converts between ObjectTypes an integer representations of them
    /// </summary>
    public class ObjectTypeConverter
    {
        public static Random random = new Random();

        public static ObjectType getType(int value)
        {
            return (ObjectType)value;
        }

        public static int getValue(ObjectType objectType)
        {
            return (int)objectType;
        }

        internal static ObjectType getRandomType()
        {
            int value = -1;
            while (value == -1)
            {
                value = random.Next(23);

                if (value == 5) value = -1;
                if (value == 6) value = -1;
                if (value == 7) value = -1;
                if (value == 8) value = -1;
            }


            return (ObjectType)(value);
        }
    }
}

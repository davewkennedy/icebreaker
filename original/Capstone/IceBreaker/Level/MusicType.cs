using System;
using System.Collections.Generic;
using System.Text;

namespace LevelGridLibrary
{
    /// <summary>
    /// An enumeration for the various types of music in the game.  The assigned values
    /// are the ones that are designated in the file format for background music.  There
    /// are a number of other music files contained in the Ice Breaker project, and these should
    /// be added to the end of the list, with different values
    /// </summary>
    public enum MusicType
    {
        PLATYPUS_JACK = 0,
        HOUDINI_MODE = 1,
        GEOMETRY_TEACHER = 2,
        NURGE_STASIS = 3,
        ELECTROSHOCK_THERAPY = 4,
        WE_WHO_WERE_BERGER = 5,
        ZOMBIE_FIREWALK = 6,
        LOW_PRESSURE = 7,
        SLIME_DUDE = 8,
        TICKER_TAPE = 9,
        ORANGUTAN_SHUFFLE = 10,
        CHUCK_RULES = 11,
        THE_OLD_AND_SEDATE = 12,
        THE_CURSE_OF_QM = 13,
        GROVER_ON_THE_CAN = 14,
        PRIME_DETOUR = 15,
        JOHNNY_THUNDER = 16,
        LONG_KNIVES = 17
    }

    /// <summary>
    /// Converts between integer values and MusicTypes.
    /// </summary>
    public class MusicTypeConverter
    {
        /// <summary>
        /// Returns a MusicType given an integer
        /// </summary>
        public static MusicType GetType(int value)
        {
            return (MusicType)value;
        }

        /// <summary>
        /// Returns an integer given a MusicType
        /// </summary>
        public static int getValue(MusicType musicType)
        {
            return (int)musicType;
        }
    }
}

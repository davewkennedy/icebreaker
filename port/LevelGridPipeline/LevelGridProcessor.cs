using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Content.Pipeline;
using Microsoft.Xna.Framework.Content.Pipeline.Graphics;
using Microsoft.Xna.Framework.Content.Pipeline.Processors;
using System.IO;

namespace LevelGridLibrary
{
    /// <summary>
    /// Does most of the hard work of processing a level grid file.  Takes an ImportedLevelGridData object
    /// that contains raw bytes, and converts it into an actual LevelGrid object.  This required reverse
    /// engineering a binary file format, which, if you've ever done before, you know is very difficult to do.
    /// But with a little (== a lot of) persistence, patience, and insanity, I was able to do it.
    /// 
    /// Actually, not all of it has been done.  As you'll see, there are a number of variables called
    /// 'magicNumber' and stuff that are numbers that I never figured out what they mean, but I think are
    /// more along the lines of checksums or CRCs and stuff, just to make sure a file hasn't been corrupted,
    /// or maybe to prevent people from reverse engineering the file format.
    /// </summary>
    [ContentProcessor(DisplayName = "LevelGrid Processor")]
    public class LevelGridProcessor : ContentProcessor<ImportedLevelGridData, LevelGrid>
    {
        /// <summary>
        /// Converts an ImportedLevelGridData object into a LevelGrid
        /// </summary>
        /// <param name="input">The ImportedLevelGridData object</param>
        /// <returns>A full fledged LevelGrid object</returns> 
        public override LevelGrid Process(ImportedLevelGridData input, ContentProcessorContext context)
        {
            // For reading all of the stuff in magic ways (e.g. reader.ReadInt32() ...)
            MemoryStream stream = new MemoryStream(input.Bytes);
            BinaryReader reader = new BinaryReader(stream);

            int magicNumber = reader.ReadInt16();       // The first 2 bytes were always 2, 0
            int magicNumber2 = reader.ReadInt16();      // The next six bytes were random.  Maybe a checksum
            int magicNumber3 = reader.ReadInt32();
            int totalLevels = reader.ReadByte();        // The next byte contained the total number of levels in the level set
            
            int magicNumber4 = reader.ReadInt32();      // 8 more bytes of ?
            int magicNumber5 = reader.ReadInt32();

            int[] levelDescriptionNumber1 = new int[totalLevels];
            int[] levelNameEndValue = new int[totalLevels];
            int[] levelDescriptionNumber3 = new int[totalLevels];
            string[] levelNames = new string[totalLevels];

            // For each level, read in the name values
            for (int level = 0; level < totalLevels; level++)
            {
                levelDescriptionNumber1[level] = reader.ReadInt16();    // 2 bytes of ?
                levelNameEndValue[level] = reader.ReadInt16();          // 2 bytes for end of title byte#
                levelDescriptionNumber3[level] = reader.ReadInt32();    // 4 bytes of ?
            }

            // For each level, read in the actual titles, based on information read previously
            for (int level = 0; level < totalLevels; level++)
            {
                int length;
                if (level == 0)
                    length = levelNameEndValue[level];
                else
                    length = levelNameEndValue[level] - levelNameEndValue[level - 1];

                char[] name = new char[length];

                for (int character = 0; character < length; character++)
                {
                    name[character] = (char)reader.ReadByte();
                }

                levelNames[level] = new String(name);
            }

            LevelGrid levelGrid = new LevelGrid();

            // For each level, read in the level and add it to the level grid
            for (int level = 0; level < totalLevels; level++)
            {
                LevelDescription newLevel = ReadLevel(levelNames[level], reader);

                levelGrid.AddLevel(newLevel);
            }

            // Return the level grid
            return levelGrid;
        }

        /// <summary>
        /// Reads in a level from the designated reader
        /// </summary>
        /// <param name="levelName">The name to assign the reader</param>
        /// <param name="reader">The reader that information will be in</param>
        /// <returns>A new level object</returns>
        private static LevelDescription ReadLevel(string levelName, BinaryReader reader)
        {
            // The first 6 bytes were ?
            short magicNumber = reader.ReadInt16();
            int magicNumber2 = reader.ReadInt32();

            // The next 196 bytes are the terrain type
            TerrainType[] terrain = new TerrainType[LevelDescription.TOTAL_TILES];

            for (int tile = 0; tile < LevelDescription.TOTAL_TILES; tile++)
            {
                terrain[tile] = TerrainTypeConverter.getType(reader.ReadByte());
            }

            // The next byte was the wasteland type
            TerrainType wastelandType = TerrainTypeConverter.getType(reader.ReadByte());

            // The next 196 bytes were the object type at each tile
            ObjectType[] objects = new ObjectType[LevelDescription.TOTAL_TILES];
            for (int tile = 0; tile < LevelDescription.TOTAL_TILES; tile++)
            {
                objects[tile] = ObjectTypeConverter.getType(reader.ReadByte());
            }

            // The next byte was the type of music to play as background music
            MusicType backgroundMusic = MusicTypeConverter.getType(reader.ReadByte());

            // The next four bytes are the number of seekers on each level of play
            int easySeekers = reader.ReadByte();
            int mediumSeekers = reader.ReadByte();  // additional seekers for medium difficulty
            int hardSeekers = reader.ReadByte();    // additional seekers for hard difficulty
            int insaneSeekers = reader.ReadByte();  // additional seekers for insane difficulty

            // The total number of seekers to read in
            int totalSeekers = easySeekers + mediumSeekers + hardSeekers + insaneSeekers;

            // Read in each seeker
            for (int seeker = 0; seeker < totalSeekers; seeker++)
            {
                int type = reader.ReadByte();
                int location1 = reader.ReadByte();
                int location2 = reader.ReadByte();
                int something = reader.ReadByte();
            }

            // Read in the description length
            short descriptionLength = reader.ReadInt16();
            char[] description = new char[descriptionLength];

            // Read in the description itself, based on the length
            for (int character = 0; character < descriptionLength; character++)
            {
                description[character] = (char)reader.ReadByte();
            }

            string descriptionText = new String(description);

            // Return the new level
            LevelDescription newLevel = new LevelDescription(
                levelName, 
                descriptionText, 
                backgroundMusic, 
                terrain, 
                objects, 
                wastelandType);

            return newLevel;
        }
    }
}
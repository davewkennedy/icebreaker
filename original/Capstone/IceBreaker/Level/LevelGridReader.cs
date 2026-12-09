using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework.Content;

namespace LevelGridLibrary
{
    /// <summary>
    /// Reads in a LevelGrid from a .xnb (content pipeline) file
    /// </summary>
    public class LevelGridReader : ContentTypeReader<LevelGrid>
    {
        /// <summary>
        /// Reads in a LevelGrid from a .xnb (content pipeline) file
        /// </summary>
        /// <returns>A LevelGrid object that was contained in the file</returns>
        protected override LevelGrid Read(ContentReader input, LevelGrid existingInstance)
        {
            // Read in the total number of levels in the file
            int levelCount = input.ReadInt32();
            LevelGrid levelGrid = new LevelGrid();            
            
            // For each level, read in all recorded attributes
            for(int level = 0; level < levelCount; level++)
            {
                string levelName = input.ReadString(); 
                string levelDescription = input.ReadString();
                MusicType backgroundMusic = MusicTypeConverter.GetType(input.ReadInt32());
                TerrainType wastelandType = TerrainTypeConverter.getType(input.ReadInt32());

                TerrainType[] terrain = new TerrainType[LevelDescription.TOTAL_TILES];

                for (int index = 0; index < LevelDescription.TOTAL_TILES; index++)
                {
                    terrain[index] = TerrainTypeConverter.getType(input.ReadInt32());
                }

                ObjectType[] objects = new ObjectType[LevelDescription.TOTAL_TILES];

                for (int index = 0; index < LevelDescription.TOTAL_TILES; index++)
                {
                    objects[index] = ObjectTypeConverter.getType(input.ReadInt32());
                }

                levelGrid.AddLevel(new LevelDescription(levelName, levelDescription, backgroundMusic, terrain, objects, wastelandType));
            }

            return levelGrid;
        }
    }
}

using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Content.Pipeline;
using Microsoft.Xna.Framework.Content.Pipeline.Graphics;
using Microsoft.Xna.Framework.Content.Pipeline.Processors;
using Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler;

namespace LevelGridLibrary
{
    /// <summary>
    /// Writes a LevelGrid object to a .xnb file
    /// </summary>
    [ContentTypeWriter]
    public class LevelGridWriter : ContentTypeWriter<LevelGrid>
    {
        /// <summary>
        /// Writes a LevelGrid object to a .xnb file
        /// </summary>
        protected override void Write(ContentWriter output, LevelGrid value)
        {
            // Output the total number of levels
            output.Write(value.Levels.Count);

            // Write out each necessary attribute of each level
            foreach (LevelDescription level in value.Levels)
            {
                output.Write(level.LevelName);
                output.Write(level.Description);
                output.Write(MusicTypeConverter.getValue(level.BackgroundMusic));
                output.Write(TerrainTypeConverter.getValue(level.WastelandType));

                for (int index = 0; index < LevelDescription.TOTAL_TILES; index++)
                {
                    output.Write(TerrainTypeConverter.getValue(level.Terrain[index]));
                }

                for (int index = 0; index < LevelDescription.TOTAL_TILES; index++)
                {
                    output.Write(ObjectTypeConverter.getValue(level.Objects[index]));
                }
            }
        }

        /// <summary>
        /// Specifies what to use to read this file back in
        /// </summary>
        public override string GetRuntimeReader(TargetPlatform targetPlatform)
        {
            return "LevelGridLibrary.LevelGridReader, Icebreaker";
        }
    }
}

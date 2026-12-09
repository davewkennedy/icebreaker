using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Content.Pipeline;
using Microsoft.Xna.Framework.Content.Pipeline.Graphics;
using System.IO;

namespace LevelGridLibrary
{
    /// <summary>
    /// An importer for level grids.
    /// </summary>
    [ContentImporter(".GRD", DisplayName = "Level Grid Importer", DefaultProcessor = "LevelGridProcessor")]
    public class LevelGridImporter : ContentImporter<ImportedLevelGridData>
    {
        /// <summary>
        /// Imports the information in a level grid file and returns an ImportedLevelGrid object
        /// </summary>
        /// <param name="filename">The file to read</param>
        /// <returns>An ImportedLevelGridData object that contains the information that was in
        /// the level grid file.</returns>
        public override ImportedLevelGridData Import(string filename, ContentImporterContext context)
        {
            byte[] bytes = File.ReadAllBytes(filename);

            return new ImportedLevelGridData(bytes);
        }
    }
}

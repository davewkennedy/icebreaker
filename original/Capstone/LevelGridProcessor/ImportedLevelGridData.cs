using System;
using System.Collections.Generic;
using System.Text;

namespace LevelGridLibrary
{
    /// <summary>
    /// level grid data that has been imported from the file, but not processed yet.
    /// </summary>
    public class ImportedLevelGridData
    {
        /// <summary>
        /// The bytes that were in the file.  The file format is binary, so it doesn't
        /// make much sense to do anything besides just store the bytes.
        /// </summary>
        private byte[] bytes;

        /// <summary>
        /// Creates a new ImportedLevelGridData containing the given bytes
        /// </summary>
        /// <param name="bytes">the bytes that were in the file</param>
        public ImportedLevelGridData(byte[] bytes)
        {
            this.bytes = bytes;
        }

        /// <summary>
        /// The bytes that were imported from the file
        /// </summary>
        public byte[] Bytes
        {
            get
            {
                return bytes;
            }
            set
            {
                bytes = value;
            }
        }
    }
}

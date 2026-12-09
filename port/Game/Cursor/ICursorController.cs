using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework;

namespace IceBreaker.Cursor
{
    /// <summary>
    /// The interface that all cursor controllers must implement. 
    /// </summary>
    public interface ICursorController
    {
        /// <summary>
        /// Update the controller with new information
        /// </summary>
        void Update();

        /// <summary>
        /// The location that the cursor controller thinks the cursor should be at
        /// </summary>
        Vector2 Location
        {
            get;
            set;
        }

        /// <summary>
        /// This will eventually completely replace the Location property.
        /// It states how much the cursor has moved.
        /// </summary>
        Vector2 LocationAdjustment
        {
            get;
        }

        /// <summary>
        /// Whether the primary button was just pressed
        /// </summary>
        bool PrimaryButtonPressed
        {
            get;
        }

        /// <summary>
        /// Whether the secondary button was just pressed
        /// </summary>
        bool SecondaryButtonPressed
        {
            get;
        }
    }
}

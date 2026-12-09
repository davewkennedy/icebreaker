using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework;

namespace IceBreaker.Cursor
{
#if !XBOX
    /// <summary>
    /// A cursor controller that responds to mouse input
    /// </summary>
    public class MouseController : ICursorController
    {
        /// <summary>
        /// The location of the mouse, which will carry directly over to the cursor's location
        /// </summary>
        private Point location;

        /// <summary>
        /// The previous state - used for checking if a button was just pressed
        /// </summary>
        private MouseState oldState;

        /// <summary>
        /// The current state
        /// </summary>
        private MouseState state;

        /// <summary>
        /// How much the mouse has moved in the last update
        /// </summary>
        private Vector2 adjustment;

        /// <summary>
        /// Create a new mouse controller with a given default location
        /// </summary>
        /// <param name="defaultLocation">The starting location of the mouse</param>
        public MouseController(Point defaultLocation)
        {
            location = defaultLocation;
            VirtualScreen.SetMousePosition(defaultLocation.X, defaultLocation.Y);
        }

        #region ICursorController Members

        /// <summary>
        /// Updates the mouse's input
        /// </summary>
        public void Update()
        {
            oldState = state;
            state = VirtualScreen.GetMouseState();
            Point oldLocation = location;
            location = new Point(state.X, state.Y);
            adjustment = new Vector2(location.X - oldLocation.X, location.Y - oldLocation.Y);
        }

        /// <summary>
        /// The location that this controller thinks the cursor should be at 
        /// </summary>
        public Vector2 Location
        {
            get
            {
                return new Vector2(location.X, location.Y);
            }
            set
            {
                location = new Point((int)value.X, (int)value.Y);
            }
        }

        public Vector2 LocationAdjustment
        {
            get
            {
                return adjustment;
            }
        }

        /// <summary>
        /// Whether the primary button was pressed
        /// </summary>
        public bool PrimaryButtonPressed
        {
            get
            {
                return (oldState.LeftButton == ButtonState.Released && state.LeftButton == ButtonState.Pressed);
            }
        }

        /// <summary>
        /// Whether the secondary button was pressed
        /// </summary>
        public bool SecondaryButtonPressed
        {
            get
            {
                return (oldState.RightButton == ButtonState.Released && state.RightButton == ButtonState.Pressed);
            }
        }
        #endregion

    }
#endif
}

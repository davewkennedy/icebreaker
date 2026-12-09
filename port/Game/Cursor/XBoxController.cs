using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace IceBreaker.Cursor
{
    /// <summary>
    /// A cursor controller for XBox controllers
    /// </summary>
    public class XBoxController : ICursorController
    {
        /// <summary>
        /// The player row to check when updating
        /// </summary>
        protected PlayerIndex playerIndex;

        /// <summary>
        /// The location that the XBox controller thinks the cursor should be at
        /// </summary>
        protected Vector2 location;

        /// <summary>
        /// How much the cursor should be moved by this controller in this update
        /// </summary>
        protected Vector2 offset;

        /// <summary>
        /// The speed that the XBox controller moves the cursor around at
        /// </summary>
        protected float speed;

        /// <summary>
        /// The previous state of the game pad - used for checking whether a button 
        /// was just pressed or not
        /// </summary>
        GamePadState oldState;

        /// <summary>
        /// The curret state of the game pad
        /// </summary>
        GamePadState state;

        /// <summary>
        /// Creates a new XBox cursor controller
        /// </summary>
        /// <param name="playerIndex">The player row to look at</param>
        /// <param name="defaultLocation">The default location of the cursor</param>
        /// <param name="speed">The speed that the XBox controller should move the cursor around at</param>
        public XBoxController(PlayerIndex playerIndex, Vector2 defaultLocation, float speed)
        {
            this.playerIndex = playerIndex;
            this.location = defaultLocation;
            this.speed = speed;
            this.offset = new Vector2(0, 0);
        }

        #region ICursorController Members

        /// <summary>
        /// Gets new information from the XBox controller
        /// </summary>
        public void Update()
        {
            oldState = state;
            state = GamePad.GetState(playerIndex);

            offset = speed * new Vector2(
                GamePad.GetState(playerIndex).ThumbSticks.Left.X,
                -GamePad.GetState(playerIndex).ThumbSticks.Left.Y);

            location += offset;

            location.X = MathHelper.Clamp(location.X, 0, GameParameters.SCREEN_WIDTH - 10);
            location.Y = MathHelper.Clamp(location.Y, 0, GameParameters.SCREEN_HEIGHT - 10);
        }

        /// <summary>
        /// The location that this controller thinks the cursor should be at
        /// </summary>
        public Vector2 Location
        {
            get 
            {
                return location;
            }
            set
            {
                location = value;
            }
        }

        public Vector2 LocationAdjustment
        {
            get
            {
                return offset;
            }
        }

        /// <summary>
        /// Whether the primary button was pressed or not
        /// </summary>
        public bool PrimaryButtonPressed
        {
            get
            {
                return (oldState.Buttons.A == ButtonState.Released && state.Buttons.A == ButtonState.Pressed);
            }
        }

        /// <summary>
        /// Whether the secondary button was pressed or not
        /// </summary>
        public bool SecondaryButtonPressed
        {
            get
            {
                return (oldState.Buttons.B == ButtonState.Released && state.Buttons.B == ButtonState.Pressed);
            }
        }


        #endregion
    }
}

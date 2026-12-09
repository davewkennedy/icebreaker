using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace IceBreaker.Cursor
{
    /// <summary>
    /// This class represents a cursor in the game.
    /// </summary>
    public class Cursor
    {
        /// <summary>
        /// The location on the screen of the cursor.  This is where the icon will be drawn and 
        /// the location that will be checked for 'IsOver' method calls.
        /// </summary>
        protected Vector2 location;

        protected Vector2 realLocation;

        /// <summary>
        /// The icon to draw with this cursor.
        /// </summary>
        protected Texture2D icon;

        /// <summary>
        /// The controllers that can direct this cursor
        /// </summary>
        protected List<ICursorController> controllers;

        /// <summary>
        /// Creates a new cursor.
        /// </summary>
        /// <param name="spriteBatch">The SpriteBatch object to use for drawing this object</param>
        /// <param name="icon">The icon to use when drawing the cursor's icon</param>
        /// <param name="defaultLocation">The default location for the cursor</param>
        public Cursor(Texture2D icon, Vector2 defaultLocation)
        {
            this.icon = icon;
            this.location = defaultLocation;
            this.realLocation = defaultLocation;
            controllers = new List<ICursorController>();
        }

        public Point Location
        {
            get
            {
                return new Point((int)location.X, (int)location.Y);
            }
        }

        public bool PrimaryButtonPressed
        {
            get
            {
                for (int controller = 0; controller < controllers.Count; controller++)
                {
                    if (controllers[controller].PrimaryButtonPressed) return true;
                }
                return false;
            }
        }

        /// <summary>
        /// Adds a new controller for the cursor
        /// </summary>
        /// <param name="controller">the new controller to add</param>
        public void AddController(ICursorController controller)
        {
            controllers.Add(controller);
        }

        /// <summary>
        /// Updates the cursor's controllers for new input, and updates the cursor's location to match
        /// </summary>
        public void Update()
        {
#if XBOX
            foreach (ICursorController controller in controllers)
            {
                controller.Update();
                location += controller.LocationAdjustment;
                realLocation += controller.LocationAdjustment;

                location.X = MathHelper.Clamp(location.X, 0, GameParameters.SCREEN_WIDTH);
                location.Y = MathHelper.Clamp(location.Y, 0, GameParameters.SCREEN_HEIGHT);
            }
#else
            foreach (ICursorController controller in controllers)
            {
                controller.Update();
                location += controller.LocationAdjustment;
                realLocation += controller.LocationAdjustment;

                location.X = MathHelper.Clamp(location.X, 0, GameParameters.SCREEN_WIDTH);
                location.Y = MathHelper.Clamp(location.Y, 0, GameParameters.SCREEN_HEIGHT);
            }
#endif
        }

        /// <summary>
        /// Draws the cursor on the screen
        /// </summary>
        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Begin(SpriteBlendMode.AlphaBlend, SpriteSortMode.Immediate, SaveStateMode.SaveState);

            spriteBatch.Draw(icon, location, Color.White);

            spriteBatch.EndRestore();
        }

        /// <summary>
        /// Determines whether or not the cursor is over a particular BoundingSphere object.  While
        /// this can be called directly, also see IsOver(GameObject, Camera) for a more abstracted
        /// level of IsOver.
        /// </summary>
        /// <param name="sphere">The sphere to check whether the cursor is over</param>
        /// <returns>true if the cursor is over the object, false if it is not</returns>
        public bool IsOver(BoundingSphere sphere)
        {
            Ray ray = VectorConverter.GetDefaultVectorConverter().CalculateRay(location, Matrix.Identity);
            AdvancedConsole.WriteLine(ray.Intersects(sphere).ToString());
            return (ray.Intersects(sphere) != null);
        }

        /// <summary>
        /// Determines whether or not the cursor is over a particular object or not.
        /// </summary>
        /// <param name="component"></param>
        /// <returns></returns>
        public bool IsOver(GameComponent component)
        {
            Ray ray = VectorConverter.GetDefaultVectorConverter().CalculateRay(location, Matrix.Identity);
            return component.Intersects(ray, new Point((int)location.X, (int)location.Y));
        }

        /// <summary>
        /// Determines whether the cursor is over a particular game object or not.
        /// </summary>
        /// <param name="gameObject">The game object to check</param>
        /// <param name="viewpoint">The viewpoint to use for view/projection matrices</param>
        /// <returns>true if the cursor is over the game object, false if it is not</returns>
        public bool IsOver(GameObject gameObject, Camera camera)
        {
            foreach(ModelMesh mesh in gameObject.Model.Meshes)
            {
                BoundingSphere sphere = mesh.BoundingSphere;
                sphere = sphere.Transform(Matrix.CreateTranslation(gameObject.Location));

                if (IsOver(sphere))
                    return true;
            }
            return false;
        }

    }
}

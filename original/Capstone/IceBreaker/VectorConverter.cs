using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.GamerServices;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Net;
using Microsoft.Xna.Framework.Storage;

namespace IceBreaker
{
    /// <summary>
    /// Converts 3D positions to 2D positions on the screen.
    /// </summary>
    public class VectorConverter
    {
        /// <summary>
        /// The graphics device in use
        /// </summary>
        protected GraphicsDeviceManager graphics;

        /// <summary>
        /// The default converter that people can use
        /// </summary>
        protected static VectorConverter defaultVectorConverter = null;

        /// <summary>
        /// The way to get the default converter
        /// </summary>
        /// <returns></returns>
        public static VectorConverter GetDefaultVectorConverter()
        {
            return defaultVectorConverter;
        }

        /// <summary>
        /// Gets the default converter ready to use
        /// </summary>
        /// <param name="graphics">The graphics device to use for the default graphics</param>
        public static void PrepareDefaultVectorConverter(GraphicsDeviceManager graphics)
        {
            defaultVectorConverter = new VectorConverter(graphics);
        }

        /// <summary>
        /// Constructs a new vector converter
        /// </summary>
        /// <param name="graphics"></param>
        protected VectorConverter(GraphicsDeviceManager graphics)
        {
            this.graphics = graphics;
        }

        /// <summary>
        /// Converts vectors from 3D positions to 2D positions on the screen.  Very useful.  Trust me.
        /// </summary>
        /// <param name="vector"></param>
        /// <returns></returns>
        public Vector2 ConvertVector3ToVector2(Vector3 vector)
        {
            return new Vector2(
                graphics.GraphicsDevice.Viewport.Project(vector, Camera.GetDefaultCamera().ProjectionMatrix, Camera.GetDefaultCamera().ViewMatrix, Matrix.Identity).X,
                graphics.GraphicsDevice.Viewport.Project(vector, Camera.GetDefaultCamera().ProjectionMatrix, Camera.GetDefaultCamera().ViewMatrix, Matrix.Identity).Y);
        }

        /// <summary>
        /// Calculates a ray into the screen based on a point on the screen.
        /// </summary>
        /// <param name="point">The point on the screen (e.g. where the mouse is at)</param>
        /// <param name="worldMatrix">The world matrix to use</param>
        /// <returns>a new Ray that goes into the screen from where the point is</returns>
        public Ray CalculateRay(Vector2 point, Matrix worldMatrix)
        {
            Vector3 near = graphics.GraphicsDevice.Viewport.Unproject(
                new Vector3(point.X, point.Y, 0.0f), 
                Camera.GetDefaultCamera().ProjectionMatrix, 
                Camera.GetDefaultCamera().ViewMatrix, 
                worldMatrix);

            Vector3 far = graphics.GraphicsDevice.Viewport.Unproject(
                new Vector3(point.X, point.Y, 1.0f),
                Camera.GetDefaultCamera().ProjectionMatrix,
                Camera.GetDefaultCamera().ViewMatrix,
                worldMatrix);

            Vector3 direction = far - near;
            direction.Normalize();

            return new Ray(near, direction);
        }
    }
}

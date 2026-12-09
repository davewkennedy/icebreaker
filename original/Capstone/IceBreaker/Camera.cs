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
using IceBreaker.CameraController;

namespace IceBreaker
{
    public class Camera
    {
        protected Vector3 position;
        protected Vector3 lookAt;
        protected Matrix projectionMatrix;
        protected Matrix viewMatrix;
        protected ICameraController cameraController = null;
        protected float distance = 10;
        static GraphicsDeviceManager graphics;
        protected GameObject targetObject = null;

        protected static Camera staticCamera;

        public static Camera GetDefaultCamera()
        {
            return staticCamera;
        }

        public static void PrepareDefaultCamera(GraphicsDeviceManager graphics)
        {
            staticCamera = new Camera(graphics);
            Camera.graphics = graphics;
        }

        public static Camera BuildCamera()
        {
            return new Camera(graphics);
        }

        public Camera(GraphicsDeviceManager graphics)
        {
            
            viewMatrix = Matrix.CreateLookAt(new Vector3(0, 5, -10), Vector3.Zero, Vector3.Up);
            projectionMatrix = Matrix.CreatePerspectiveFieldOfView(MathHelper.ToRadians(45), graphics.GraphicsDevice.Viewport.AspectRatio, 1, 100);
        }

        public void Update()
        {
            if (cameraController != null)
            {
                cameraController.Update();
                float rho = cameraController.Distance;
                float phi = cameraController.Phi;
                float theta = cameraController.Theta;
                float x = (float)(rho * Math.Sin(phi) * Math.Cos(theta));
                float y = (float)(rho * Math.Cos(phi));
                float z = (float)(rho * Math.Sin(phi) * Math.Sin(theta));
                Vector3 cameraOffset = new Vector3(x, y, z);
                Vector3 target = Vector3.Zero;
                if(targetObject != null)
                    target = targetObject.Location;

                Vector3 cameraPosition = target + cameraOffset;
                this.viewMatrix = Matrix.CreateLookAt(cameraPosition, target, Vector3.Up);
            }
        }

        public GameObject Target
        {
            get
            {
                return targetObject;
            }
            set
            {
                targetObject = value;
            }
        }

        public ICameraController CameraController
        {
            get
            {
                return cameraController;
            }
            set
            {
                cameraController = value;
            }
        }

        public Matrix ProjectionMatrix
        {
            get
            {
                return projectionMatrix;
            }
            set
            {
                projectionMatrix = value;
            }
        }

        public Matrix ViewMatrix
        {
            get
            {
                return viewMatrix;
            }
            set
            {
                viewMatrix = value;
            }
        }
    }
}

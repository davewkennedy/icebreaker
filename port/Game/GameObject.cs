using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using IceBreaker.Rendering;

namespace IceBreaker
{
    public class GameObject : GameComponent3D
    {
        private float angle;
        protected Vector3 location;
        private Model model;
        private Texture2D texture;
        private Camera camera;
        private float scale;
        protected BoundingSphere boundingSphere;

        public GameObject(Vector3 location, Model model)
        {
            this.location = location;
            this.model = model;

            if(model != null)
                texture = ((BasicEffect)model.Meshes[0].Effects[0]).Texture;

            if (model != null)
            {
                BoundingSphere tempSphere = new BoundingSphere();
                boundingSphere = new BoundingSphere();
                foreach (ModelMesh mesh in model.Meshes)
                    tempSphere = BoundingSphere.CreateMerged(tempSphere, mesh.BoundingSphere);
                boundingSphere = tempSphere;
                //boundingSphere = tempSphere.Transform(Matrix.Identity * scale);
            }
            else
            {
                boundingSphere = new BoundingSphere();
            }
        }

        private BoundingSphere translateBoundingSphere()
        {
            return boundingSphere.Transform(Matrix.CreateTranslation(location));
        }
        
        public Camera Camera
        {
            get
            {
                return camera;
            }
            set
            {
                camera = value;
            }
        }

        public Texture2D Texture
        {
            get
            {
                return texture;
            }
            set
            {
                texture = value;
            }
        }

        public virtual Vector3 Location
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

        public float Angle
        {
            get
            {
                return angle;
            }
            set
            {
                angle = value;
            }
        }

        public float Scale
        {
            get
            {
                return scale;
            }
            set
            {
                scale = value;
            }
        }

        public BoundingSphere BoundingSphere
        {
            get
            {
                //return translateBoundingSphere();
                return boundingSphere.Transform(Matrix.CreateTranslation(location));
            }
        }

        public Model Model
        {
            get
            {
                return model;
            }
        }

        public override void Update()
        {
            //AdvancedConsole.WriteLine("Updating Game Object");
            //AdvancedConsole.WriteLine(BoundingSphere.ToString());
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            GraphicsPrimitives.DrawModel(
                model, texture, 
                Matrix.CreateRotationY(angle) * Matrix.CreateTranslation(location), 
                camera);
        }

        public void Draw(Camera camera)
        {
            GraphicsPrimitives.DrawModel(
                model, texture, Matrix.CreateRotationY(angle) * Matrix.CreateTranslation(location), camera);
        }

        public override BoundingSphere[] Spheres
        {
            get 
            {
                BoundingSphere sphere = model.Meshes[0].BoundingSphere;
                sphere = sphere.Transform(Matrix.CreateTranslation(this.location));
                return new BoundingSphere[] { sphere };
            }
        }
    }
}

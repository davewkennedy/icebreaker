using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;

namespace IceBreaker.Rendering
{
    public class GraphicsPrimitives
    {
        public static void DrawModel(Model model, Texture2D texture, Matrix worldMatrix, Camera camera)
        {
            foreach (ModelMesh mesh in model.Meshes)
            {
                foreach (BasicEffect effect in mesh.Effects)
                {
                    effect.EnableDefaultLighting();
                    effect.Texture = texture;
                    effect.World = worldMatrix;
                    effect.View = camera.ViewMatrix;
                    effect.Projection = camera.ProjectionMatrix;
                    effect.TextureEnabled = Xna2Compat.HasTextureCoordinates(mesh);   // port: was true (see Xna2Compat)
                }
                mesh.Draw();   // XNA 2.0: mesh.Draw(SaveStateMode.SaveState)
            }
        }
    }
}

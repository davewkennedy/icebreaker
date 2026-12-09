// XNA 2.0 compatibility for the MonoGame port (2026-12, Hank).
//
// The 2008 code calls SpriteBatch.Begin(SpriteBlendMode, SpriteSortMode, SaveStateMode),
// the XNA 2.0 signature. XNA 4.0 and MonoGame replaced it with state objects, and
// SpriteBatch no longer saves and restores the device state. Rather than rewrite every
// call, this file keeps the original calls compiling and behaving as they did:
//
//   - SpriteBlendMode maps to the XNA 2.0 blend equations. XNA 2.0 alpha blending was
//     NON-premultiplied (SourceAlpha, InverseSourceAlpha), so AlphaBlend maps to
//     BlendState.NonPremultiplied (and the content build keeps PremultiplyAlpha off).
//   - SaveStateMode.SaveState: Begin snapshots the device state and EndRestore() puts it
//     back, as XNA 2.0's End() did. (C# always prefers the instance End(), so the 13
//     original "spriteBatch.End()" calls were renamed to EndRestore(); nothing else
//     changed at those call sites.)
using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;

namespace IceBreaker
{
    /// <summary>XNA 2.0 sprite blend modes.</summary>
    public enum SpriteBlendMode { None, AlphaBlend, Additive }

    /// <summary>XNA 2.0: whether SpriteBatch saves and restores device state.</summary>
    public enum SaveStateMode { None, SaveState }

    public static class Xna2Compat
    {
        private struct SavedState
        {
            public bool Saved;
            public BlendState Blend;
            public DepthStencilState DepthStencil;
            public RasterizerState Rasterizer;
            public SamplerState Sampler0;
        }

        // One entry per open Begin, so nested or sequential batches pair up correctly.
        private static readonly Dictionary<SpriteBatch, Stack<SavedState>> open =
            new Dictionary<SpriteBatch, Stack<SavedState>>();

        private static BlendState ToBlendState(SpriteBlendMode mode)
        {
            switch (mode)
            {
                case SpriteBlendMode.None: return BlendState.Opaque;
                case SpriteBlendMode.Additive: return BlendState.Additive;          // SourceAlpha, One
                default: return BlendState.NonPremultiplied;                       // SourceAlpha, InverseSourceAlpha
            }
        }

        public static void Begin(this SpriteBatch batch, SpriteBlendMode blendMode,
            SpriteSortMode sortMode, SaveStateMode stateMode)
        {
            GraphicsDevice device = batch.GraphicsDevice;
            SavedState saved = new SavedState { Saved = stateMode == SaveStateMode.SaveState };
            if (saved.Saved)
            {
                saved.Blend = device.BlendState;
                saved.DepthStencil = device.DepthStencilState;
                saved.Rasterizer = device.RasterizerState;
                saved.Sampler0 = device.SamplerStates[0];
            }
            if (!open.TryGetValue(batch, out Stack<SavedState> stack))
                open[batch] = stack = new Stack<SavedState>();
            stack.Push(saved);

            // XNA 2.0 sprites didn't cull or depth-test, and clamped their textures.
            batch.Begin(sortMode, ToBlendState(blendMode), SamplerState.LinearClamp,
                DepthStencilState.None, RasterizerState.CullNone);
        }

        /// <summary>
        /// True when every part of the mesh has texture coordinates. XNA 2.0 on Direct3D 9
        /// drew a textured BasicEffect on a mesh WITHOUT them (e.g. bullet.x); Direct3D 11
        /// refuses ("vertex declaration does not include all the elements"), so the port
        /// turns texturing on only where the mesh can take it.
        /// </summary>
        public static bool HasTextureCoordinates(ModelMesh mesh)
        {
            foreach (ModelMeshPart part in mesh.MeshParts)
            {
                bool found = false;
                foreach (VertexElement element in part.VertexBuffer.VertexDeclaration.GetVertexElements())
                    if (element.VertexElementUsage == VertexElementUsage.TextureCoordinate)
                        found = true;
                if (!found)
                    return false;
            }
            return true;
        }

        /// <summary>SpriteBatch.End(), then restore the device state if Begin saved it.</summary>
        public static void EndRestore(this SpriteBatch batch)
        {
            batch.End();
            if (!open.TryGetValue(batch, out Stack<SavedState> stack) || stack.Count == 0)
                return;
            SavedState saved = stack.Pop();
            if (!saved.Saved)
                return;
            GraphicsDevice device = batch.GraphicsDevice;
            device.BlendState = saved.Blend;
            device.DepthStencilState = saved.DepthStencil;
            device.RasterizerState = saved.Rasterizer;
            device.SamplerStates[0] = saved.Sampler0;
        }
    }
}

// Fixed virtual screen for the MonoGame port (2026-12, Hank).
//
// The 2008 game was laid out for a 1040x768 screen, and exclusive fullscreen switched
// the monitor to that mode, so window pixels, back buffer pixels and layout pixels
// were all the same. The port runs borderless fullscreen, where the back buffer is the
// monitor's own size (e.g. 1920x1080). Without this file the menus sat in the top-left
// corner and the mouse coordinates didn't match the buttons.
//
// So the game draws into a 1040x768 render target, which is then scaled to fit the
// window with black bars (aspect kept), and every mouse position is mapped back into
// 1040x768. While the game is in front, the pointer is clipped to the picture, as
// exclusive fullscreen did; otherwise clicks went through to other monitors.
using System;
using System.Runtime.InteropServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace IceBreaker
{
    public static class VirtualScreen
    {
        public const int Width = GameParameters.SCREEN_WIDTH;
        public const int Height = GameParameters.SCREEN_HEIGHT;

        private static RenderTarget2D target;
        private static SpriteBatch presenter;
        private static Rectangle dest = new Rectangle(0, 0, Width, Height);
        private static GameWindow window;
        private static bool clipped;

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT { public int Left, Top, Right, Bottom; }

        [DllImport("user32.dll")]
        private static extern bool ClipCursor(ref RECT rect);

        [DllImport("user32.dll", EntryPoint = "ClipCursor")]
        private static extern bool ClipCursorOff(IntPtr rect);

        /// <summary>
        /// The game's own full-screen viewport. Use it, not GraphicsDevice.Viewport, for
        /// projection and picking: outside Draw the device viewport is the real back buffer.
        /// </summary>
        public static Viewport Viewport => new Viewport(0, 0, Width, Height);

        /// <summary>Call once the graphics device exists.</summary>
        public static void Initialize(GraphicsDevice device, GameWindow gameWindow)
        {
            window = gameWindow;
            // PreserveContents: the console switches targets mid-frame and comes back.
            target = new RenderTarget2D(device, Width, Height, false, SurfaceFormat.Color,
                DepthFormat.Depth24Stencil8, 0, RenderTargetUsage.PreserveContents);
            presenter = new SpriteBatch(device);
            UpdateDest(device);
        }

        private static void UpdateDest(GraphicsDevice device)
        {
            PresentationParameters pp = device.PresentationParameters;
            float scale = Math.Min(pp.BackBufferWidth / (float)Width, pp.BackBufferHeight / (float)Height);
            int w = (int)(Width * scale), h = (int)(Height * scale);
            dest = new Rectangle((pp.BackBufferWidth - w) / 2, (pp.BackBufferHeight - h) / 2, w, h);
        }

        /// <summary>Start of Draw: everything the game draws goes to the virtual screen.</summary>
        public static void BeginFrame(GraphicsDevice device)
        {
            if (target == null) return;
            UpdateDest(device);
            device.SetRenderTarget(target);
        }

        /// <summary>
        /// Use instead of SetRenderTarget(null) inside the game: back to the virtual screen.
        /// </summary>
        public static void RestoreTarget(GraphicsDevice device)
        {
            device.SetRenderTarget(target);
        }

        /// <summary>End of Draw: scale the virtual screen onto the real back buffer.</summary>
        public static void EndFrame(GraphicsDevice device)
        {
            if (target == null) return;
            // Keep the device state the game left, or the next frame's 3D draws without a
            // depth test (tiles drew over the ship).
            BlendState blend = device.BlendState;
            DepthStencilState depth = device.DepthStencilState;
            RasterizerState raster = device.RasterizerState;
            SamplerState sampler0 = device.SamplerStates[0];

            device.SetRenderTarget(null);
            device.Clear(Color.Black);
            presenter.Begin(SpriteSortMode.Immediate, BlendState.Opaque, SamplerState.LinearClamp,
                DepthStencilState.None, RasterizerState.CullNone);
            presenter.Draw(target, dest, Color.White);
            presenter.End();

            device.BlendState = blend;
            device.DepthStencilState = depth;
            device.RasterizerState = raster;
            device.SamplerStates[0] = sampler0;
        }

        /// <summary>Mouse.GetState(), with the position in virtual-screen pixels.</summary>
        public static MouseState GetMouseState()
        {
            MouseState s = Mouse.GetState();
            Point p = ToVirtual(s.X, s.Y);
            return new MouseState(p.X, p.Y, s.ScrollWheelValue, s.LeftButton, s.MiddleButton,
                s.RightButton, s.XButton1, s.XButton2, s.HorizontalScrollWheelValue);
        }

        /// <summary>Mouse.SetPosition() taking virtual-screen pixels.</summary>
        public static void SetMousePosition(int x, int y)
        {
            Mouse.SetPosition(dest.X + x * dest.Width / Width, dest.Y + y * dest.Height / Height);
        }

        private static Point ToVirtual(int x, int y)
        {
            if (dest.Width <= 0 || dest.Height <= 0) return new Point(x, y);
            int vx = (int)((x - dest.X) * (long)Width / dest.Width);
            int vy = (int)((y - dest.Y) * (long)Height / dest.Height);
            return new Point(Math.Clamp(vx, 0, Width - 1), Math.Clamp(vy, 0, Height - 1));
        }

        /// <summary>
        /// Call every Update: keeps the pointer on the picture while the game is in front,
        /// and lets it go when the game isn't (alt-tab) or is exiting.
        /// </summary>
        public static void UpdateCursorClip(bool isActive)
        {
            if (isActive && window != null)
            {
                Rectangle c = window.ClientBounds; // screen coordinates of the client area
                RECT r = new RECT
                {
                    Left = c.X + dest.X,
                    Top = c.Y + dest.Y,
                    Right = c.X + dest.X + dest.Width,
                    Bottom = c.Y + dest.Y + dest.Height
                };
                ClipCursor(ref r);
                clipped = true;
            }
            else
            {
                ReleaseCursor();
            }
        }

        public static void ReleaseCursor()
        {
            if (!clipped) return;
            ClipCursorOff(IntPtr.Zero);
            clipped = false;
        }
    }
}

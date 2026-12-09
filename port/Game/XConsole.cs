using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using System.Threading;

namespace IceBreaker
{

    class XConsole
    {
        private GraphicsDeviceManager graphics;
        private SpriteBatch spriteBatch;
        private SpriteFont arial;
        private RenderTarget2D renderTarget;
        private Rectangle renderArea;
        private ContentManager content;
        private bool isvisible;
        private int numberOfLines;
        private List<string> strings;
        private enum Mode { OFF, CORNER, FULL };
        private Mode mode;
        private Thread thread;


        public XConsole(ContentManager Content, GraphicsDeviceManager graphicsDeviceManager)
        {
            content = Content;
            graphics = graphicsDeviceManager;
            graphics.PreparingDeviceSettings += new EventHandler<PreparingDeviceSettingsEventArgs>(graphics_PreparingDeviceSettings);
            thread = new Thread(consoleAnimation);
            thread.IsBackground = true; // port
            initialize();
        }

        void graphics_PreparingDeviceSettings(object sender, PreparingDeviceSettingsEventArgs e)
        {
            e.GraphicsDeviceInformation.PresentationParameters.RenderTargetUsage = RenderTargetUsage.PreserveContents;
            return;
        }

        private void consoleAnimation()
        {
            if (mode == Mode.CORNER)
            {
                int finalHeight = graphics.GraphicsDevice.Viewport.Height / 4;
                int height = 0;
                while (height < finalHeight)
                {
                    renderArea = new Rectangle(0, 0,
                        graphics.GraphicsDevice.Viewport.Width / 1,
                        height);
                    Thread.Sleep(1);
                    height += 2;
                }
            }
            if (mode == Mode.FULL)
            {
                int FinalHeight = graphics.GraphicsDevice.Viewport.Height;
                int height = graphics.GraphicsDevice.Viewport.Height / 4;
                while (height < FinalHeight)
                {
                    renderArea = new Rectangle(0, 0,
                        graphics.GraphicsDevice.Viewport.Width / 1,
                        height);
                    Thread.Sleep(1);
                    height += 2;
                }


            }
            if (mode == Mode.OFF)
            {
                //int FinalHeight = graphics.GraphicsDevice.Viewport.Height;
                numberOfLines = 50;
                int height = graphics.GraphicsDevice.Viewport.Height;// / 4;
                while (height > 0)
                {
                    renderArea = new Rectangle(0, 0,
                        graphics.GraphicsDevice.Viewport.Width / 1,
                        height);
                    Thread.Sleep(1);
                    height -= 2;
                }
                isvisible = false;


            }
            // Port (2026-12): 2008 ended the animation thread with this.thread.Abort() on
            // itself. Modern .NET has no Thread.Abort; returning ends the thread the same way.
            return;
        }

        protected void initialize()
        {
            strings = new List<string>();

            spriteBatch = new SpriteBatch(graphics.GraphicsDevice);
            arial = content.Load<SpriteFont>(@"Fonts\arial");

            mode = Mode.OFF;
            setMode();

        }

        private void setMode()
        {
            switch (mode)
            {
                case Mode.OFF:
                    renderTarget = new RenderTarget2D(graphics.GraphicsDevice,
                        graphics.GraphicsDevice.Viewport.Width / 1,
                        graphics.GraphicsDevice.Viewport.Height / 2,
                        false, SurfaceFormat.Color, DepthFormat.None, 0, RenderTargetUsage.PreserveContents);   // XNA 2.0: (..., 1, DisplayMode.Format, PreserveContents)
                    //if (thread.ThreadState == ThreadState.Running)
                    //    thread.Abort();
                    thread = new Thread(consoleAnimation);
                    thread.IsBackground = true; // port
                    thread.Start();
                    //isvisible = true;
                    break;

                case Mode.CORNER:
                    numberOfLines = 8;
                    renderTarget = new RenderTarget2D(graphics.GraphicsDevice,
                        graphics.GraphicsDevice.Viewport.Width,
                        graphics.GraphicsDevice.Viewport.Height / 4,
                        false, SurfaceFormat.Color, DepthFormat.None, 0, RenderTargetUsage.PreserveContents);   // XNA 2.0: (..., 1, DisplayMode.Format, PreserveContents)
                    //if (thread.ThreadState == ThreadState.Running)
                    //    thread.Abort();
                    thread = new Thread(consoleAnimation);
                    thread.IsBackground = true; // port
                    thread.Start();
                    isvisible = true;

                    break;

                case Mode.FULL:
                    numberOfLines = 34;
                    renderTarget = new RenderTarget2D(graphics.GraphicsDevice,
                        graphics.GraphicsDevice.Viewport.Width / 1,
                        graphics.GraphicsDevice.Viewport.Height / 1,
                        false, SurfaceFormat.Color, DepthFormat.None, 0, RenderTargetUsage.PreserveContents);   // XNA 2.0: (..., 1, DisplayMode.Format, PreserveContents)
                    //if (thread.ThreadState == ThreadState.Running)
                     //   thread.Abort();
                    thread = new Thread(consoleAnimation);
                    thread.IsBackground = true; // port
                    thread.Start();
                    isvisible = true;
                    break;

                default:
                    break;
            }
        }

        public void WriteLine(string text)
        {
            strings.Add(text);
            while (strings.Count > numberOfLines)
            {
                strings.RemoveAt(0);
            }
        }

        public void Draw()
        {
            if (isvisible)
            {
                graphics.GraphicsDevice.SetRenderTarget(renderTarget);
                graphics.GraphicsDevice.Clear(Color.Black);

                spriteBatch.Begin(SpriteBlendMode.AlphaBlend, SpriteSortMode.Deferred, SaveStateMode.SaveState);
                int i = 0;
                foreach (string line in strings)
                {
                    spriteBatch.DrawString(arial, line, new Vector2(10, (float)i * 22), Color.White);
                    i++;
                }
                spriteBatch.EndRestore();

                spriteBatch.Begin(SpriteBlendMode.AlphaBlend, SpriteSortMode.Deferred, SaveStateMode.SaveState);
                VirtualScreen.RestoreTarget(graphics.GraphicsDevice); // port
                spriteBatch.Draw(renderTarget, renderArea, new Color(255, 255, 255, 175));
                spriteBatch.EndRestore();
            }
        }

        public bool isVisible
        {
            get
            {
                return isvisible;
            }
            set
            {
                isvisible = value;
            }
        }

        public void cycleView()
        {
            switch (mode)
            {
                case Mode.OFF:
                    mode = Mode.CORNER;
                    break;
                case Mode.CORNER:
                    mode = Mode.FULL;
                    break;
                case Mode.FULL:
                    mode = Mode.OFF;
                    break;
                default:
                    mode = Mode.CORNER;
                    break;
            }

            setMode();
        }

    }
}

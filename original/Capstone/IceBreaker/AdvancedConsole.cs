using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework;

namespace IceBreaker
{
    public class AdvancedConsole
    {
        private static XConsole xConsole;

        public static void PrePare(ContentManager Content, GraphicsDeviceManager graphicsDeviceManager)
        {
            xConsole = new XConsole(Content, graphicsDeviceManager);
        }

        public static void Draw()
        {
            xConsole.Draw();
        }

        public static void CycleView()
        {
            xConsole.cycleView();
        }

        public static void WriteLine(string text)
        {
            Console.WriteLine(text);
            xConsole.WriteLine(text);
        }

        public static void WriteLine(int number)
        {
            Console.WriteLine(number);
            xConsole.WriteLine(number.ToString());
        }

        public static void WriteLine(object obj)
        {
            Console.WriteLine(obj);
            xConsole.WriteLine(obj.ToString());
        }
    }
}
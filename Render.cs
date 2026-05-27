using AdvMath;
using System;

namespace AdvConsole
{
    public class Render
    {
        public static void RenderScreen(Screen screen)
        {
            for (int y = 0; y < screen.height; y++)
            {
                for (int x = 0; x < screen.width; x++)
                {
                    Console.ForegroundColor = screen.ColorBuffer[x, y];
                    Console.Write($"{screen.ScreenBuffer[x, y]}  ");
                }
                Console.WriteLine();
            }
            Console.ResetColor();
        }
    }
}
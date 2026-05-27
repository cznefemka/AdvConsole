using AdvMath;
using System;

namespace AdvConsole
{
    public class Screen
    {
        public int width { get; private set; }
        public int height { get; private set; }

        public char[,] ScreenBuffer;
        public ConsoleColor[,] ColorBuffer;

        public Screen(int width, int height)
        {
            this.width = width;
            this.height = height;
            ScreenBuffer = new char[width, height];
            ColorBuffer = new ConsoleColor[width, height];
            Clear();
        }
        public Screen(Vector size)
        {
            this.width = (int)size.X;
            this.height = (int)size.Y;
            ScreenBuffer = new char[width, height];
            ColorBuffer = new ConsoleColor[width, height];
            Clear();
        }

        public void Clear()
        {
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    ScreenBuffer[x, y] = '.';
                    ColorBuffer[x, y] = ConsoleColor.White;
                }
            }
        }

        public void SetPixel(int x, int y, char c)
        {
            if (x >= 0 && x < width && y >= 0 && y < height)
            {
                ScreenBuffer[x, y] = c;
            }
            else
            {
                Console.WriteLine($"WARN: Pixel coordinates ({x}, {y}) are out of bounds.");
            }
        }
        public void SetPixel(int x, int y, char c, ConsoleColor color)
        {
            if (x >= 0 && x < width && y >= 0 && y < height)
            {
                ScreenBuffer[x, y] = c;
                ColorBuffer[x, y] = color;
            }
            else
            {
                Console.WriteLine($"WARN: Pixel coordinates ({x}, {y}) are out of bounds.");
            }
        }

        public void FillAll(char c)
        {
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    ScreenBuffer[x, y] = c;
                }
            }
        }
        public void FillAll(char c, ConsoleColor color)
        {
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    ScreenBuffer[x, y] = c;
                    ColorBuffer[x, y] = color;
                }
            }
        }

        public void FillRect(int x, int y, int width, int height, char c)
        {
            for (int j = 0; j < height; j++)
            {
                for (int i = 0; i < width; i++)
                {
                    if (x + i < this.width && y + j < this.height)
                    {
                        ScreenBuffer[x + i, y + j] = c;
                    }
                }
            }
        }
        public void FillRect(int x, int y, int width, int height, char c, ConsoleColor color)
        {
            for (int j = 0; j < height; j++)
            {
                for (int i = 0; i < width; i++)
                {
                    if (x + i < this.width && y + j < this.height)
                    {
                        ScreenBuffer[x + i, y + j] = c;
                        ColorBuffer[x + i, y + j] = color;
                    }
                }
            }
        }
    }
}
using AdvMath;
using System;
using System.Diagnostics.Metrics;
using System.Drawing;
using System.Text;

namespace AdvConsole
{ }
    class DrawPoint(int size)
    {
        private int _center = size / 2;
        private int _size = size;

        public static void Draw(Vector v)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Drawing point on console:");

            int _size = 21;
            int _center = _size / 2;
            char[,] grid = new char[_size, _size];    
            
            for (int i = 0; i < _size; i++)
            {                
                for (int j = 0; j < _size; j++)
                {   
                    sb.Append(grid[i, j] + " ");
                    if (i == _center && j == _center)
                    {
                        grid[i, j] = '+';
                    }
                    else if (i == _center)
                    {
                        grid[i, j] = '-';
                    }
                    else if (j == _center)
                    {
                        grid[i, j] = '|';
                    }
                    else
                    {
                    grid[i, j] = '.';
                }
                sb.AppendLine();
            }
            int x = (int)Math.Round(v.X) + _center;
            int y = (int)Math.Round(v.Y) + _center;
            int pointX = _center + (int)Math.Round(Math.Sqrt(v.X * v.X + v.Y * v.Y));
            int pointY = _center - (int)Math.Round(Math.Sqrt(v.X * v.X + v.Y * v.Y));
            double maxCoord = Math.Max(Math.Abs(v.X), Math.Abs(v.Y));
            double scale = maxCoord > 0 ? (_center - 1) / maxCoord : 1;
            int pointXScaled = _center + (int)Math.Round(v.X * scale);
            int pointYScaled = _center - (int)Math.Round(v.Y * scale);
            if (pointX >= 0 && pointX < _size && pointY >= 0 && pointY < _size)
            {
                grid[pointX, pointY] = '#';
            }
                for (int row= 0; row < _size; row++)
            {
                for (int j = 0; j < _size; j++)
                {
                    Console.Write(grid[row, j] + " ");
                }
                Console.WriteLine();
            }
        }
    }
}

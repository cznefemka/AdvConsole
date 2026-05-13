using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using AdvMath;

namespace AdvConsole
{
    public class ConsoleLogic
    {
        private const int ConsoleWidth = 80;
        private const int ConsoleHeight = 24;
        private const int CenterX = ConsoleWidth / 2;  
        private const int CenterY = ConsoleHeight / 2;

        // Display Vector in console with ASCII visualization
        public static void DisplayVector(Vector vector)
        {
            Console.Clear();
            string canvas = $"Vector: ({vector.X}, {vector.Y})\n\n" + BuildCanvas((vector.X, vector.Y, '*'));
            Console.Write(canvas);
            Console.SetCursorPosition(0, ConsoleHeight - 1);
        }

        // Display Complex number in console with ASCII visualization
        public static void DisplayComplex(Complex complex)
        {
            Console.Clear();
            string canvas = $"Complex: {complex.Real:F2} + {complex.Imaginary:F2}i\n\n" + BuildCanvas((complex.Real, complex.Imaginary, '+'));
            Console.Write(canvas);
            Console.SetCursorPosition(0, ConsoleHeight - 1);
        }

        // Display two vectors for addition/subtraction
        public static void DisplayVectorOperation(Vector v1, Vector v2, Vector result, string operation)
        {
            Console.Clear();
            string header = $"Vector {operation}\nV1: ({v1.X}, {v1.Y})\nV2: ({v2.X}, {v2.Y})\nResult: ({result.X}, {result.Y})\n\n";
            string canvas = BuildCanvas((v1.X, v1.Y, '1'), (v2.X, v2.Y, '2'), (result.X, result.Y, 'R'));
            Console.Write(header + canvas);
            Console.SetCursorPosition(0, ConsoleHeight - 1);
        }

        // Display two complex numbers for operations
        public static void DisplayComplexOperation(Complex c1, Complex c2, Complex result, string operation)
        {
            Console.Clear();
            string header = $"Complex {operation}\nC1: {c1.Real:F2} + {c1.Imaginary:F2}i\nC2: {c2.Real:F2} + {c2.Imaginary:F2}i\nResult: {result.Real:F2} + {result.Imaginary:F2}i\n\n";
            string canvas = BuildCanvas((c1.Real, c1.Imaginary, '1'), (c2.Real, c2.Imaginary, '2'), (result.Real, result.Imaginary, 'R'));
            Console.Write(header + canvas);
            Console.SetCursorPosition(0, ConsoleHeight - 1);
        }

        private static string BuildCanvas(params (double x, double y, char marker)[] points)
        {
            char[][] grid = new char[ConsoleHeight][];
            for (int i = 0; i < ConsoleHeight; i++)
            {
                grid[i] = new char[ConsoleWidth];
                for (int j = 0; j < ConsoleWidth; j++)
                {
                    grid[i][j] = ' ';
                }
            }

            // Draw axes
            for (int i = 0; i < ConsoleWidth; i++)
                grid[CenterY][i] = '-';
            for (int i = 0; i < ConsoleHeight; i++)
                grid[i][CenterX] = '|'; 
            grid[CenterY][CenterX] = '+';

            // Add X-axis labels (horizontal)
            int xInterval = 5;
            for (int x = -CenterX; x <= CenterX; x += xInterval)
            {
                int screenX = CenterX + x;
                string label = x.ToString();
                if (screenX >= 0 && screenX + label.Length < ConsoleWidth && CenterY + 1 < ConsoleHeight)
                {
                    for (int k = 0; k < label.Length; k++)
                    {
                        grid[CenterY + 1][screenX + k] = label[k];
                    }
                }
            }

            // Add Y-axis labels (vertical)
            int yInterval = 2;
            for (int y = -CenterY + 1; y < CenterY; y += yInterval)
            {
                int screenY = CenterY - y;
                string label = y.ToString();
                int labelStart = CenterX - label.Length - 1;
                if (screenY >= 0 && screenY < ConsoleHeight && labelStart >= 0)
                {
                    for (int k = 0; k < label.Length; k++)
                    {
                        grid[screenY][labelStart + k] = label[k];
                    }
                }
            }

            // Draw points on grid
            foreach (var point in points)
            {
                int screenX = CenterX + (int)Math.Round(point.x);
                int screenY = CenterY - (int)Math.Round(point.y);
                if (screenX >= 0 && screenX < ConsoleWidth && screenY >= 0 && screenY < ConsoleHeight)
                {
                    grid[screenY][screenX] = point.marker;
                }
            }

            var builder = new StringBuilder();
            for (int i = 0; i < ConsoleHeight; i++)
            {
                builder.AppendLine(new string(grid[i]));
            }

            return builder.ToString();
        }

        // Dot product display
        public static void DisplayDotProduct(Vector v1, Vector v2, double result)
        {
            Console.Clear();
            string header = $"Dot Product Calculation\nV1: ({v1.X}, {v1.Y})\nV2: ({v2.X}, {v2.Y})\nV1 · V2 = {result:F2}\n\n";
            string canvas = BuildCanvas((v1.X, v1.Y, '1'), (v2.X, v2.Y, '2'));
            Console.Write(header + canvas);
            Console.SetCursorPosition(0, ConsoleHeight - 1);
        }
    }
}

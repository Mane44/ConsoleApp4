using System;

namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                var input = Console.ReadLine();
                var result = BracketValidator.IsValid(input);

                Console.WriteLine(result);
            }

            int[,] arr =
            {
                {1, 1, 1, 0, 0, 2, 2, 2},
                {1, 5, 5, 0, 0, 2, 3, 3},
                {1, 5, 5, 0, 0, 2, 3, 3},
                {0, 5, 5, 5, 0, 2, 2, 2},
                {0, 0, 0, 0, 0, 4, 4, 4},
                {7, 7, 0, 8, 8, 4, 6, 6},
                {7, 7, 0, 8, 8, 4, 6, 6},
                {7, 7, 0, 0, 0, 4, 6, 6},
            };

            FloodFiller.FillIterative(arr, 2, 2, 9, 5);
            for (int i = 0; i < arr.GetLength(0); i++)
            {
                for (int j = 0; j < arr.GetLength(1); j++)
                {
                    Console.Write(arr[i, j] + " ");
                }
                Console.WriteLine();
            }


        }

        static class BracketValidator
        {
            public static bool IsValid(string input)
            {
                if (string.IsNullOrWhiteSpace(input)) return false;

                int n = input.Length;

                if (n % 2 != 0) return false;

                char[] stack = new char[n];
                int top = 0;

                for (int i = 0; i < n; i++)
                {
                    char c = input[i];

                    if (c == '(' || c == '[' || c == '{')
                    {
                        stack[top++] = c;
                        continue;
                    }
                    if (c != ')' && c != ']' && c != '}') return false;
                    if (top == 0) return false;

                    char open = stack[--top];
                    if (!IsPair(open, c)) return false;
                }
                return top == 0;
            }

            private static bool IsPair(char open, char close)
            {
                return
                    (open == '(' && close == ')') ||
                    (open == '[' && close == ']') ||
                    (open == '{' && close == '}');
            }
        }
    }


    //Task2

    static class FloodFiller
    {

        private readonly struct Point
        {
            public readonly int X;
            public readonly int Y;
            public Point(int x, int y)
            {
                X = x;
                Y = y;
            }

        }
        public static void FillRecursive(int[,] arr, int startX, int startY, int newValue)
        {
            if (arr == null) return;

            int n = arr.GetLength(0);
            int m = arr.GetLength(1);

            if (startX < 0 || startX >= n || startY < 0 || startY >= m) return;

            int currentValue = arr[startX, startY];
            if (currentValue == newValue) return;

            FillRecursive(arr, startX, startY, currentValue, newValue, n, m);
        }

        private static void FillRecursive(int[,] arr, int x, int y, int oldValue, int newValue, int n, int m)
        {
            if (x < 0 || x >= n || y < 0 || y >= m) return;
            if (arr[x, y] != oldValue) return;

            arr[x, y] = newValue;

            FillRecursive(arr, x - 1, y, oldValue, newValue, n, m);
            FillRecursive(arr, x + 1, y, oldValue, newValue, n, m);
            FillRecursive(arr, x, y - 1, oldValue, newValue, n, m);
            FillRecursive(arr, x, y + 1, oldValue, newValue, n, m);

        }

        public static void FillIterative(int[,] arr, int startX, int startY, int newValue, int oldValue)
        {
            if (arr == null) return;

            int n = arr.GetLength(0);
            int m = arr.GetLength(1);

            if (startX < 0 || startX >= n || startY < 0 || startY >= m) return;

            int currentValue = arr[startX, startY];
            if (currentValue == newValue) return;

            int capacity = n * m;
            Point[] queue = new Point[capacity];
            int head = 0;
            int tail = 0;
            arr[startX, startY] = newValue;
            queue[tail++] = new Point(startX, startY);

            while (head < tail)
            {
                Point p = queue[head++];

                TryAdd(p.X - 1, p.Y);
                TryAdd(p.X + 1, p.Y);
                TryAdd(p.X, p.Y - 1);
                TryAdd(p.X, p.Y + 1);

            }

            return;

            void TryAdd(int x, int y)
            {
                if (x < 0 || x >= n || y < 0 || y >= m) return;
                if (arr[x, y] != oldValue) return;

                arr[x, y] = newValue;
                queue[tail++] = new Point(x, y);
            }
        }
    }
}
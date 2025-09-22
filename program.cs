using System;

class Program
{
    public class Pryama
    {
        public int X1;
        public int Y1;
        public int A;
        public int B;
        public int C;
    }

    static void Main(string[] args)
    {
        Console.WriteLine("Введіть значення для рівняння A:");
        int a = int.Parse(Console.ReadLine());
        Console.WriteLine("Введіть значення для рівняння B:");
        int b = int.Parse(Console.ReadLine());
        Console.WriteLine("Введіть значення для рівняння C:");
        int c = int.Parse(Console.ReadLine());
        Console.WriteLine("Введіть першу точку прямої X:");
        int x1 = int.Parse(Console.ReadLine());
        Console.WriteLine("Введіть першу точку прямої Y:");
        int y1 = int.Parse(Console.ReadLine());

        Pryama pr = new Pryama { A = a, B = b, C = c, X1 = x1, Y1 = y1 };
        Result(pr);
    }

    public static void Result(Pryama pr)
    {
        Console.WriteLine($"Рівняння прямої: {pr.A}x + {pr.B}y + {pr.C} = 0");
        int result = pr.A * pr.X1 + pr.B * pr.Y1 + pr.C;
        if (result == 0)
        {
            Console.WriteLine("Точка належить прямій.");
        }
        else
        {
            Console.WriteLine("Точка не належить прямій.");
        }
    }
}
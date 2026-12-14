using System;

class Program
{
    static void Main()
    {
        Task1();
        Task2();
        Task3();
        Task4();
        Task5();
        Task6();
    }

    static void Task1()
    {
        Console.WriteLine("It's easy to win forgiveness for being wrong;");
        Console.WriteLine("being right is what gets you into real trouble.");
        Console.WriteLine("Bjarne Stroustrup");
    }

    static void Task2()
    {
        double sum = 0;
        double product = 1;
        double min = double.MaxValue;
        double max = double.MinValue;

        for (int i = 1; i <= 5; i++)
        {
            Console.Write($"Enter number {i}: ");
            double num = double.Parse(Console.ReadLine()!);

            sum += num;
            product *= num;
            if (num < min) min = num;
            if (num > max) max = num;
        }

        Console.WriteLine($"Sum: {sum}");
        Console.WriteLine($"Maximum: {max}");
        Console.WriteLine($"Minimum: {min}");
        Console.WriteLine($"Product: {product}");
    }

    static void Task3()
    {
        Console.Write("Enter a six-digit number: ");
        int number = int.Parse(Console.ReadLine()!);

        int sign = number < 0 ? -1 : 1;
        int absNum = Math.Abs(number);
        int reversed = 0;

        while (absNum > 0)
        {
            reversed = reversed * 10 + absNum % 10;
            absNum /= 10;
        }

        Console.WriteLine($"Result: {sign * reversed}");
    }

    static void Task4()
    {
        Console.Write("Enter range start: ");
        long start = long.Parse(Console.ReadLine()!);

        Console.Write("Enter range end: ");
        long end = long.Parse(Console.ReadLine()!);

        if (start > end)
        {
            long temp = start;
            start = end;
            end = temp;
        }

        long a = 0;
        long b = 1;
        bool isFirst = true;

        while (a <= end)
        {
            if (a >= start)
            {
                if (!isFirst) Console.Write(", ");
                Console.Write(a);
                isFirst = false;
            }

            long next = a + b;
            a = b;
            b = next;
        }

        Console.WriteLine();
    }

    static void Task5()
    {
        Console.Write("Enter positive integer A: ");
        int a = int.Parse(Console.ReadLine()!);

        Console.Write("Enter positive integer B (A < B): ");
        int b = int.Parse(Console.ReadLine()!);

        for (int i = a; i <= b; i++)
        {
            for (int j = 0; j < i; j++)
            {
                Console.Write(j == 0 ? $"{i}" : $" {i}");
            }
            Console.WriteLine();
        }
    }

    static void Task6()
    {
        Console.Write("Enter line length: ");
        int length = int.Parse(Console.ReadLine()!);

        Console.Write("Enter fill character: ");
        char symbol = Console.ReadLine()![0];

        Console.Write("Enter line direction (horizontal / vertical): ");
        string direction = Console.ReadLine()!.Trim().ToLower();

        if (direction == "horizontal")
        {
            Console.WriteLine(new string(symbol, length));
        }
        else if (direction == "vertical")
        {
            for (int i = 0; i < length; i++)
            {
                Console.WriteLine(symbol);
            }
        }
    }
}
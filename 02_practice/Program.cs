
    internal class Program
    {
    static void Main(string[] args)
        {
            Console.WriteLine("Task 1:");
            Task1();
            Console.WriteLine("\nTask 2:");
            Task2();
    }
    static void Task1()
        {
            int[] arr = { 4, 7, 2, 4, 9, 1, 7, 8, 3, 4 };

            int evenCount = 0;
            int oddCount = 0;
            int uniqueCount = 0;

            Console.Write("Array: ");
            foreach (int num in arr)
            {
                Console.Write(num + " ");
            }
            Console.WriteLine("\n");

            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] % 2 == 0)
                {
                    evenCount++;
                }
                else
                {
                    oddCount++;
                }

                int occurrences = 0;
                for (int j = 0; j < arr.Length; j++)
                {
                    if (arr[i] == arr[j])
                    {
                        occurrences++;
                    }
                }
                if (occurrences == 1)
                {
                    uniqueCount++;
                }
            }

            Console.WriteLine($"Even elements count: {evenCount}");
            Console.WriteLine($"Odd elements count: {oddCount}");
            Console.WriteLine($"Unique elements count: {uniqueCount}");
        }
        static void Task2()
        {
            int[] arr = { 12, 3, 7, 1, 9, 4, 15, 6, 2, 8 };
            int countLess = 0;

            Console.Write("Array: ");
            foreach (int num in arr)
            {
                Console.Write(num + " ");
            }
            Console.WriteLine();

            Console.Write("Enter the number: ");
            if (int.TryParse(Console.ReadLine(), out int limit))
            {
                for (int i = 0; i < arr.Length; i++)
                {
                    if (arr[i] < limit)
                    {
                        countLess++;
                    }
                }

                Console.WriteLine($"Elements less than {limit}: {countLess}");
            }
            else
            {
                Console.WriteLine("Error: please enter a valid integer.");
            }
        }
    }
        


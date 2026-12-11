using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace _01_Intro
{
    class Program
    {
        static void Literals()
        {
            Console.WriteLine((10).GetType());//int
            Console.WriteLine((1000L).GetType());//long
            Console.WriteLine((10.2f).GetType());//float
            Console.WriteLine((15.55).GetType());//double
            Console.WriteLine((55.444m).GetType());//decimal
            Console.WriteLine((100000000UL).GetType());//unsigned long
        }
        static void ConsoleMethods()
        {
            Console.Title = "My first program";
            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.WriteLine("Hello world");
            int lenght = "LKJDlkjksdjgksdj kdj lkdsj ldfkjhdklj lkjhk dljhkldjh kdjg kjdkfjl".Length;

            Console.SetWindowSize(lenght + 2, 8);
            Console.WriteLine("LKJDlkjksdjgksdj kdj lkdsj ldfkjhdklj lkjhk dljhkldjh kdjg kjdkfjl");
            Console.WriteLine($"Input Encoding : {Console.InputEncoding.ToString()}");
            Console.WriteLine($"Output Encoding : {Console.OutputEncoding.ToString()}");

            Console.WriteLine($"In NUM LUCK turned on : {Console.NumberLock.ToString()}");
            Console.WriteLine($"In CAPS LUCK turned on : {Console.CapsLock.ToString()}");

            string message = Console.ReadLine()!;
            Console.WriteLine("You enter message " + message);

            Console.Beep(500, 400);
            Console.Clear();

            Console.WriteLine("You enter message " + message);



        }
        static void Main(string[] args)
        {
            //Literals();
            ConsoleMethods();
            /*
            Console.WriteLine("Hello, World!");

            //Console console = new Console();
            //console.Write();

            Console.WriteLine("Hello");
            Console.Write("Hello\n");
            Console.Write("\tHello");
            Console.Write("\"Hello\"\n");
            Console.Write("\'Hello\'\n");
            Console.Write("\\Hello\\");

            ///object obj = new object();
            

            //cw + TAB
            Console.WriteLine("\nEnter number : ");
            //string str = Console.ReadLine();

            //int number = int.Parse(str);
            //float num = float.Parse(str);
            //Console.WriteLine(str);
            //Console.WriteLine(str + "!!!");
            //Console.WriteLine(str + 500);
            //Console.WriteLine("You entered : " + number + "!!!");
            //Console.WriteLine("You entered : " + number + 500);
            //Console.WriteLine("You entered : " + (number + 500));
            //Console.WriteLine($"You entered : {number + 500}");

            DateTime now = DateTime.Now;
            Console.WriteLine(now);
            Console.WriteLine(now.ToShortDateString());
            Console.WriteLine(now.ToLongDateString());
            Console.WriteLine(now.ToShortTimeString());
            Console.WriteLine(now.ToLongTimeString());
            Console.WriteLine(now.ToString("yyyy-MM-dd"));

            bool myBool = true;
            short myShort = 6;
            int myInt = 7;
            float myFloat = 3.14f;
            double b = 5.77d;
            decimal d = 2.5875554m;

            int g = (int)8.5;//explicit
            Console.WriteLine($"{myBool} {myShort} {myInt} {myFloat}");


            //Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("Українські символи в консолі....");
            Console.WriteLine("Українські символи в консолі....");
            Console.ResetColor();
            Console.WriteLine("Українські символи в консолі....");
            Console.WriteLine("Українські символи в консолі....");

            int a = 5;//stac
            //Nullable<int>b = null;
            
            //int c = null;
            int ? digit = null;

            //int * ptr = nullptr;
            //Nullable<int> k = null;
            int? k = null;

            int A = 4;
            //Int32 B = 65;
            int B = 65;
            //----------------- 1 ------------
            string res = "";
            if (digit == null)
            {
                res = "Empty";
            }
            else
                res = "Full";
            //------------------- 2--------------
            res =  (digit == null) ? "Empty" : "Full";
            // ------------- 3 ------------- null conditional operator
            res = res??"Empty";

            Random random = new Random();
            Console.WriteLine(random.NextDouble());//0....1
            Console.WriteLine(Math.Round(random.NextDouble(),2));//0....1
            Console.WriteLine(random.Next());//0....maxInt
            Console.WriteLine(random.Next(100));//0....99
            Console.WriteLine(random.Next(100,500));//0....99
            for (int i = 0; i < 10; i++) 
            {
                Console.WriteLine(random.Next(10, 70));
            }

            if (3 > 8) 
            {
                //Console.WriteLine(">");
            }
            else
            {
                Console.WriteLine("<");
            }
            /*
            for (int i = 0; i < 10; i++)
            {

            }
            while (true) { }

            do
            {

            } while (true);
            string key;
            switch (key)
            {
                case "1":
                    break;
                default:
            }
            */
            /*
            ConsoleKeyInfo key = Console.ReadKey();
            if( key.Key == ConsoleKey.F12)
            {
                Console.WriteLine("Enter F12");
            }
            
            */




        }


    }
}
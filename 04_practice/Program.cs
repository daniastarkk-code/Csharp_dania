using System;
using System.Text;

namespace FreezerApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

           
            Freezer[] freezers =
            {
                new Freezer(),
                new Freezer("Atlant"),
                new Freezer("Bosch", 250),
                new Freezer("Samsung", 320, -24.5),
                new Freezer("Liebherr", 400, -30, true),
                new Freezer("Gorenje", 180, -50, false, new DateTime(2019, 5, 12), 5) 
            };

            Console.WriteLine("=== Інформація про морозильні камери ===\n");
            for (int i = 0; i < freezers.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {freezers[i]}");
                Console.WriteLine($"   Об'єм на шухляду: {freezers[i].GetVolumePerDrawer():F1} л");
                Console.WriteLine($"   {freezers[i].GetDefrostAdvice()}\n");
            }

            Console.WriteLine($"Створено об'єктів: {Freezer.CreatedCount}");
            Console.WriteLine($"Допустимий діапазон температур: " +
                              $"{Freezer.MinAllowedTemp} .. {Freezer.MaxAllowedTemp} °C");

            Console.ReadKey();
        }
    }
}

using System;

namespace ConsoleApp2
{
    public class Program
    {
        // Метод для тестування: повертає першу та останню цифру
        public static (int, int) GetDigits(int number)
        {
            if (number < 100 || number > 999)
                throw new ArgumentException("Число повинно бути тризначним!");

            int first = number / 100;
            int last = number % 10;
            return (first, last);
        }

        static void Main()
        {
            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("\n=== Меню ===");
                Console.WriteLine("1. Ввести трьохзначне число");
                Console.WriteLine("2. Вихiд");
                Console.Write("Ваш вибiр: ");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    Console.Write("Введiть тризначне число: ");
                    string input = Console.ReadLine();

                    if (int.TryParse(input, out int number) && number >= 100 && number <= 999)
                    {
                        var result = GetDigits(number);
                        Console.WriteLine($"Перша цифра: {result.Item1}");
                        Console.WriteLine($"Остання цифра: {result.Item2}");
                    }
                    else
                    {
                        Console.WriteLine("Ви ввели не тризначне число!");
                    }
                }
                else if (choice == "2")
                {
                    exit = true;
                    Console.WriteLine("Вихiд з програми...");
                }
                else
                {
                    Console.WriteLine("Невiрний вибiр!");
                }
            }
        }
    }
}


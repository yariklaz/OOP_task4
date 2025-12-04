using System;

namespace OOP_4_2
{
    class Converter
    {
        private decimal usdRate;
        private decimal eurRate;

        public Converter(decimal usd, decimal eur)
        {
            usdRate = usd;
            eurRate = eur;
        }

        public decimal ConvertToUsd(decimal uah) { return uah / usdRate; }
        public decimal ConvertToEur(decimal uah) { return uah / eurRate; }
        public decimal ConvertFromUsd(decimal usd) { return usd * usdRate; }
        public decimal ConvertFromEur(decimal eur) { return eur * eurRate; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Converter converter = new Converter(42.1m, 49.2m);

            Console.WriteLine("Оберіть операцію (введіть номер):");
            Console.WriteLine("1. Гривня -> Долар");
            Console.WriteLine("2. Гривня -> Євро");
            Console.WriteLine("3. Долар -> Гривня");
            Console.WriteLine("4. Євро -> Гривня");

            Console.Write("Ваш вибір: ");
            string choice = Console.ReadLine(); 

            Console.Write("Введіть суму для конвертації: ");

            decimal amount = decimal.Parse(Console.ReadLine());
            decimal result = 0;

            switch (choice)
            {
                case "1":
                    result = converter.ConvertToUsd(amount);
                    Console.WriteLine($"Результат: {amount} UAH = {result:F2} USD");
                    break;
                case "2":
                    result = converter.ConvertToEur(amount);
                    Console.WriteLine($"Результат: {amount} UAH = {result:F2} EUR");
                    break;
                case "3":
                    result = converter.ConvertFromUsd(amount);
                    Console.WriteLine($"Результат: {amount} USD = {result:F2} UAH");
                    break;
                case "4":
                    result = converter.ConvertFromEur(amount);
                    Console.WriteLine($"Результат: {amount} EUR = {result:F2} UAH");
                    break;
                default:
                    Console.WriteLine("Помилка: Невірний вибір операції.");
                    break;
            }

            Console.ReadKey();
        }
    }
}
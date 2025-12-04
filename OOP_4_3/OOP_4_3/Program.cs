using OOP_4_3;
using System;

namespace OOP_4_3
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8; 

            River river = new River(50.45, 30.52, "Дніпро", "Головна річка України", 120, 2201);
            Mountain mountain = new Mountain(48.16, 24.50, "Говерла", "Карпати", 2061);

            Console.WriteLine(river.GetInfo());
            Console.WriteLine();
            Console.WriteLine(mountain.GetInfo());

            Console.ReadKey();
        }
    }
}

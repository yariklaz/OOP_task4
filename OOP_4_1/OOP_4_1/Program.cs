using System;
using System.Collections.Generic;

namespace OOP_4_1
{
    // Абстрактний клас Worker
    abstract class Worker
    {
        public string Name { get; set; }
        public string Position { get; set; }
        public string WorkDay { get; set; }

        // Конструктор
        public Worker(string name)
        {
            Name = name;
            WorkDay = ""; 
        }

        // Методи дій співробітника
        public void Call()
        {
            WorkDay += "Дзвонить... ";
        }

        public void WriteCode()
        {
            WorkDay += "Пише код... ";
        }

        public void Relax()
        {
            WorkDay += "Відпочиває... ";
        }

        // Абстрактний метод, який треба реалізувати в нащадках
        public abstract void FillWorkDay();
    }

    // Клас Developer
    class Developer : Worker
    {
        public Developer(string name) : base(name)
        {
            Position = "Розробник";
        }

        public override void FillWorkDay()
        {
            // Послідовність: WriteCode -> Call -> Relax -> WriteCode
            WriteCode();
            Call();
            Relax();
            WriteCode();
        }
    }

    // Клас Manager
    class Manager : Worker
    {
        private Random random;

        public Manager(string name) : base(name)
        {
            Position = "Менеджер";
            random = new Random();
        }

        public override void FillWorkDay()
        {
            // Call() рандомну кількість разів (від 1 до 10)
            int callsPart1 = random.Next(1, 11);
            for (int i = 0; i < callsPart1; i++)
            {
                Call();
            }

            Relax();

            // Call() 
            int callsPart2 = random.Next(1, 6);
            for (int i = 0; i < callsPart2; i++)
            {
                Call();
            }
        }
    }

    // Клас Team
    class Team
    {
        public string TeamName { get; set; }
        private List<Worker> workers;

        public Team(string name)
        {
            TeamName = name;
            workers = new List<Worker>();
        }

        public void AddWorker(Worker worker)
        {
            worker.FillWorkDay();
            workers.Add(worker);
        }

        public void PrintTeamInfo()
        {
            Console.WriteLine($"\nКоманда: {TeamName}");
            Console.WriteLine("Склад команди:");
            foreach (var worker in workers)
            {
                Console.WriteLine($"- {worker.Name}");
            }
        }

        public void PrintDetailedInfo()
        {
            Console.WriteLine($"\nДетальний звіт команди: {TeamName}");
            foreach (var worker in workers)
            {
                Console.WriteLine($"{worker.Name} - {worker.Position} - {worker.WorkDay}");
            }
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("Введіть назву нової команди:");
            string teamName = Console.ReadLine();
            Team team = new Team(teamName);

            Console.WriteLine("Скільки співробітників ви хочете додати?");
            int count = int.Parse(Console.ReadLine());

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"\nСпівробітник №{i + 1}");
                Console.WriteLine("Введіть ім'я:");
                string name = Console.ReadLine();

                Console.WriteLine("Оберіть посаду (1 - Розробник, 2 - Менеджер):");
                string choice = Console.ReadLine();

                Worker newWorker;

                if (choice == "1")
                {
                    newWorker = new Developer(name);
                }
                else
                {
                    newWorker = new Manager(name);
                }

                team.AddWorker(newWorker);
                Console.WriteLine("Співробітника додано!");
            }

            Console.WriteLine("\n----------------------------");
            team.PrintTeamInfo();
            Console.WriteLine("----------------------------");
            team.PrintDetailedInfo();

            Console.ReadLine(); 
        }
    }
}

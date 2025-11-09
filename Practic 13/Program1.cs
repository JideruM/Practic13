using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practic_13._1
{
    class Employee
    {
        public string Name { get; set; }
        public string Position { get; set; }
        public decimal Salary { get; set; }
        public DateTime HireDate { get; set; }

        //конструктор
        public Employee(string Name, string Position, decimal Salary, DateTime HireDate)
        {
            Name = Name;
            Position = Position;
            Salary = Salary;
            HireDate = HireDate;
        }
        //наследование
        class Manager : Employee
        {
            public int TeamSize { get; set; }
            public Manager(string Name, string Position, decimal Salary, DateTime HireDate, int teamSize)
                : base(Name, Position, Salary, HireDate)
            {
                TeamSize = teamSize;
            }
            //провести собрание
            public void ConductMeeting()
            {
                Console.WriteLine($"{Name} проводит собрание с командой из {TeamSize} человек.");
            }
        }
        //наследование
        class Developer : Employee
        {
            public string ProgrammingLanguage { get; set; }
            //конструктор
            public Developer(string programmingLanguage, string Name, string Position, decimal Salary, DateTime HireDate)
                : base(Name, Position, Salary, HireDate)
            {
                ProgrammingLanguage = programmingLanguage;
            }
            //писать код
            public void WriteCode()
            {
                Console.WriteLine($"{Name} пишет код на языке {ProgrammingLanguage}.");
            }
        }
        //наследование]
        class Director : Employee
        {
            public string Department { get; set; }
            public Director(string department, string Name, string Position, decimal Salary, DateTime HireDate)
                : base(Name, Position, Salary, HireDate)
            {
                Department = department;
            }
            //утвердить бюджет
            public void ApproveBudget()
            {
                Console.WriteLine($"{Name} утверждает бюджет отдела {Department}.");
            }
        }

        internal class Program
        {
            static void Main(string[] args)
            {
                Manager manager = new Manager("Штангенциркуль", "Менеджер проекта", 40000, DateTime.Now.AddYears(5), 67);
                Developer developer = new Developer("Дровосек", "Разработчик", 60000, 5, DateTime.Now.AddYears(9), 50);
                Director director = new Director("Криминал", "Директор", 70000, DateTime.Now.AddYears(7), 49);

                manager.ConductMeeting();
                developer.WriteCode();
                director.ApproveBudget();
            }
        }
    }
}

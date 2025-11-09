using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practic_13._5
{
    class Animal
    {
        protected string species;
        protected int age;
        protected string habitat;
        protected string diet;

        public Animal(string species, int age, string habitat, string diet)
        {
            this.species = species;
            this.age = age;
            this.habitat = habitat;
            this.diet = diet;
        }

        public virtual void Eat()
        {
            Console.WriteLine($"{species} ест {diet}.");
        }

        public void Sleep()
        {
            Console.WriteLine($"{species} спит.");
        }

        public void Move()
        {
            Console.WriteLine($"{species} движется.");
        }
    }

    //млекопитающее
    class Mammal : Animal
    {
        public string furType;
        public int pregnancyDuration;

        public Mammal(string species, int age, string habitat, string diet, string furType, int pregnancyDuration)
            : base(species, age, habitat, diet)
        {
            this.furType = furType;
            this.pregnancyDuration = pregnancyDuration;
        }

        public void GiveBirth()
        {
            Console.WriteLine($"{species} рожает детенышей.");
        }
    }

    //птицы
    class Bird : Animal
    {
        public double wingSpan;
        public string nestingType;

        public Bird(string species, int age, string habitat, string diet, double wingSpan, string nestingType)
            : base(species, age, habitat, diet)
        {
            this.wingSpan = wingSpan;
            this.nestingType = nestingType;
        }

        public void Fly()
        {
            Console.WriteLine($"{species} летит.");
        }
    }

    //рептилии
    class Reptile : Animal
    {
        public string skinType;
        public double environmentTemperature;

        public Reptile(string species, int age, string habitat, string diet, string skinType, double environmentTemperature)
            : base(species, age, habitat, diet)
        {
            this.skinType = skinType;
            this.environmentTemperature = environmentTemperature;
        }

        public void Bask()
        {
            Console.WriteLine($"{species} загорает.");
        }
    }

    //рыбы
    class Fish : Animal
    {
        public string scaleType;
        public double depth;

        public Fish(string species, int age, string habitat, string diet, string scaleType, double depth)
            : base(species, age, habitat, diet)
        {
            this.scaleType = scaleType;
            this.depth = depth;
        }

        public void Swim()
        {
            Console.WriteLine($"{species} плавает на глубине {depth} метров.");
        }
    }
    class Program
    {
        static void Main()
        {
            Mammal lion = new Mammal("Морж", 15, "побережье Сибири", "мясо", "нет", 10);
            Bird eagle = new Bird("Орел", 3, "Горы", "мясо", 2.0, "гнезда на деревьях");
            Reptile lizard = new Reptile("Ящерица", 2, "Пустыня", "насекомые", "сухая кожа", 35);
            Fish salmon = new Fish("Лосось", 1, "Река", "хлебушек", "крупные чешуи", 50);

            lion.Eat();
            lion.GiveBirth();
            Console.WriteLine();

            eagle.Fly();
            eagle.Sleep();
            Console.WriteLine();

            lizard.Bask();
            lizard.Move();
            Console.WriteLine();

            salmon.Swim();
            salmon.Eat();
        }
    }
}

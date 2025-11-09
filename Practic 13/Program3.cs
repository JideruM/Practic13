using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practic_13._3
{
//класс для всех материалов
abstract class LibraryItem
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }
        public bool IsAvailable { get; set; }

        public LibraryItem(string title, string author, int year)
        {
            Title = title;
            Author = author;
            Year = year;
            IsAvailable = true;
        }

        //отображение информации
        public virtual void ShowInfo()
        {
            Console.WriteLine($"Название: {Title}, Автор: {Author}, Год: {Year}, В наличии: {IsAvailable}");
        }
    }
    //сама книга
    class Book : LibraryItem
    {
        public int Pages { get; set; }
        public string ISBN { get; set; }

        public Book(string title, string author, int year, int pages, string isbn)
            : base(title, author, year)
        {
            Pages = pages;
            ISBN = isbn;
        }

        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine($"Страниц: {Pages}, ISBN: {ISBN}");
        }
    }

    //наследование
    class Magazine : LibraryItem
    {
        public int IssueNumber { get; set; }
        public string Periodicity { get; set; }

        public Magazine(string title, string author, int year, int issueNumber, string periodicity)
            : base(title, author, year)
        {
            IssueNumber = issueNumber;
            Periodicity = periodicity;
        }

        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine($"Выпуск №: {IssueNumber}, Периодичность: {Periodicity}");
        }
    }

    //наследование
    class DVD : LibraryItem
    {
        public int DurationMinutes { get; set; }
        public string Rating { get; set; }

        public DVD(string title, string author, int year, int durationMinutes, string rating)
            : base(title, author, year)
        {
            DurationMinutes = durationMinutes;
            Rating = rating;
        }

        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine($"Длительность: {DurationMinutes} мин, Рейтинг: {Rating}");
        }
    }

    //наследование
    class Audiobook : LibraryItem
    {
        public double DurationHours { get; set; }
        public string Narrator { get; set; }

        public Audiobook(string title, string author, int year, double durationHours, string narrator)
            : base(title, author, year)
        {
            DurationHours = durationHours;
            Narrator = narrator;
        }

        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine($"Длительность: {DurationHours} ч, Диктор: {Narrator}");
        }
    }

    class Program
    {
        static void Main()
        {
            //массив
            LibraryItem[] libraryItems = new LibraryItem[4];

            libraryItems[0] = new Book("Лисьи чары, или Легенды об оборотнях", "Пу Сунлин", 2025, 192, "978-5-04-218559-5");
            libraryItems[1] = new Magazine("История техники в рассказах и картинках", "Чукавин Александр", 2024, 33, "Ежегодно");
            libraryItems[2] = new DVD("Фильм 'Интерстеллар'", "Кристофер Нолан", 2014, 169, "PG-13");
            libraryItems[3] = new Audiobook("Призрак оперы", "Гастон Леру", 1909, 12.04, "Владимир Самойлов");

            //информация о всех материалах
            for (int i = 0; i < libraryItems.Length; i++)
            {
                if (libraryItems[i] != null)
                {
                    libraryItems[i].ShowInfo();
                    Console.WriteLine();
                }
            }
        }
    }
}

using System;
using System.Collections.Generic;

namespace OOP_Module3
{
    class Program
    {
        static void Main(string[] args)
        {
            Book[] books = new Book[]
            {
                new Textbook("Математика"),
                new Textbook("Физика"),
                new PoetryBook(true),
                new Book(),
                null
            };

            foreach (var book in books)
            {
                Console.WriteLine(BookAnalyzer.GetBookDescription(book));
            }

            Console.WriteLine();

            Appliance[] appliances = new Appliance[]
            {
                new Appliance("Ноутбук", "Китай", 50000),
                new Appliance("Ноутбук", "Германия", 70000),
                new Appliance("Планшет", "Корея", 30000),
                new Appliance("Холодильник", "Россия", 40000),
                null
            };

            foreach (var appliance in appliances)
            {
                Console.WriteLine(ApplianceAnalyzer.CalculateDiscount(appliance));
            }

            Console.WriteLine();

            (string, string)[] schedules = new (string, string)[]
            {
                ("Воскресенье", "солнечно"),
                ("Воскресенье", "облачно"),
                ("Понедельник", "дождь"),
                ("Вторник", "снег"),
                ("Среда", "ясно")
            };

            foreach (var schedule in schedules)
            {
                Console.WriteLine(ScheduleAnalyzer.RecommendAction(schedule));
            }

            Console.WriteLine();

            List<List<int>> testLists = new List<List<int>>
            {
                new List<int> { 1, 2, 3, 4, 5 },
                new List<int> { 1, 10, 20 },
                new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9 },
                new List<int> { 100, 200, 300, 400 },
                new List<int> { }
            };

            foreach (var list in testLists)
            {
                Console.WriteLine(ListAnalyzer.AnalyzeList(list));
            }
        }
    }
}
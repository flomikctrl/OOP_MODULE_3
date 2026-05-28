using System;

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
        }
    }
}
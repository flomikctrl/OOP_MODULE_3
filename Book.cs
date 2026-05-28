using System;

namespace OOP_Module3
{
    public class Book { }

    public class Textbook : Book
    {
        public string Subject { get; set; }
        
        public Textbook(string subject)
        {
            Subject = subject;
        }
    }

    public class PoetryBook : Book
    {
        public bool IsDomesticAuthor { get; set; }
        
        public PoetryBook(bool isDomesticAuthor)
        {
            IsDomesticAuthor = isDomesticAuthor;
        }
    }

    public static class BookAnalyzer
    {
        public static string GetBookDescription(Book book)
        {
            return book switch
            {
                Textbook textbook => textbook.Subject,
                PoetryBook poetry => poetry.IsDomesticAuthor.ToString(),
                null => "Книга не задана (null)",
                _ => "Стандартное сообщение для описания книги"
            };
        }
    }
}
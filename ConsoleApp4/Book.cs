using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    internal class Book
    {
        public class Kniga
        {
            private readonly string isbn;
            public string Title { get; set; }
            public string Author { get; set; }
            public Kniga(string isbn, string title, string author)
            {
                this.isbn = isbn;
                Title = title;
                Author = author;
            }
            public void DisplayInfo()
            {
                Console.WriteLine($"ISBN: {isbn}");
                Console.WriteLine($"Название: {Title}");
                Console.WriteLine($"Автор: {Author}");
            }
        }
    }
}

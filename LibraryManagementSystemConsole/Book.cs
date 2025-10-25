using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystemConsole
{
    public class Book : LibraryItem
    {
        public string Author { get; set; }

        public Book(string title, int itemId, string author, bool isAvailable = true)
            : base(title, itemId, isAvailable)
        {
            Author = author;
        }
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Author: {Author}");
        }
    }
}

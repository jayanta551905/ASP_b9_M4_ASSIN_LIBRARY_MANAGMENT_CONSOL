using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystemConsole
{
    public class LibraryItem
    {
        public string Title { get; set; }
        public int ItemId { get; set; }
        public bool IsAvailable { get; set; }

        // constructor
        public LibraryItem(string title, int itemId, bool isAvailable = true)
        {
            Title = title;
            ItemId = itemId;
            IsAvailable = isAvailable;
        }

        // vertual method
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Item ID: {ItemId}, Title: {Title}, Available: {IsAvailable}");
        }
    }
}

// See https://aka.ms/new-console-template for more information
using LibraryManagementSystemConsole;

Book book1 = new Book("C# Programming", 1, "John Doe");
Book book2 = new Book("Introduction to Algorithms", 2, "Jane Smith");
Magazine magazine1 = new Magazine("Tech Today", 3, 42);


List<LibraryItem> items = new List<LibraryItem> { book1, book2, magazine1 };

Console.WriteLine("Library Items:");
Console.WriteLine("------------------------------------");
foreach (var item in items)
{
    item.DisplayInfo();
}

Console.WriteLine("\nBorrowing 'C# Programming'...");
book1.IsAvailable = false;

Console.WriteLine("\n Updated Library Items:");
Console.WriteLine("------------------------------------");
foreach (var item in items)
{
    item.DisplayInfo();
}

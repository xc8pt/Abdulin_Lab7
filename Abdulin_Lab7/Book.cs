//using System;

//class Book
//{
//    public string Title;
//    public string Author;
//    public int Year;
//    public bool IsAvailable;
//    public Book()
//    {
//        Title = "Неизвестно";
//        Author = "Неизвестен";
//        Year = 0;
//        IsAvailable = false;
//    }

//    public Book(string title, string author, int year, bool isAvailable)
//    {
//        Title = title;
//        Author = author;
//        Year = year;
//        IsAvailable = isAvailable;
//    }

//    public void PrintInfo()
//    {
//        Console.WriteLine($"Название: \"{Title}\", " +
//            $"\nАвтор: {Author}, " +
//            $"\nГод: {Year}, " +
//            $"\nДоступна: {(IsAvailable ? "Да" : "Нет")}");
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Book book1 = new Book("Война и мир", "Толстой", 1869, true);
//        Book book2 = new Book();

//        book1.PrintInfo();
//        Console.WriteLine("-----");
//        book2.PrintInfo();
//    }
//}

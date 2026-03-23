namespace LibrarySystem;
public class Book
{
    public int Id { get; private set; }
    public string Title { get; set; }
    public string Author { get; set; }
    public double Price { get; set; }
    public bool IsBorrowed { get; set; }

    public Book(int id, string title, string author, double price)
    {
        this.Id = id;
        this.Title = title;
        this.Author = author;
        this.Price = price;
        this.IsBorrowed = false;
    } 

    public void DisplayInfo()
    {
        Console.WriteLine($"ID: {Id}");
        Console.WriteLine($"Title: {Title}");
        Console.WriteLine($"Author: {Author}");
        Console.WriteLine($"Price: {Price}");
        Console.WriteLine($"Is Borrowed: {IsBorrowed}");
    }
}
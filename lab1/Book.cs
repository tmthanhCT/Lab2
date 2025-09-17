namespace lab1;

public class Book : LibraryItem
{
    private string genre;

    public Book(string title, string author, DateTime publication_date, string genre)
        : base(title, author, publication_date)
    {
        this.genre = genre;
    }

    public override void checkout()
    {
        if (available)
        {
            available = false;
            Console.WriteLine($"Book '{title}' has been checked out.");
        }
        else
        {
            Console.WriteLine($"Book '{title}' is not available for checkout.");
        }
    }

    public override void return_item()
    {
        if (!available)
        {
            available = true;
            Console.WriteLine($"Book '{title}' has been returned.");
        }
        else
        {
            Console.WriteLine($"Book '{title}' is already in the library.");
        }
    }

    public static Book? Search(List<Book> items, string searchTerm)
    {
        searchTerm = searchTerm.ToLower();
        return items.FirstOrDefault(item =>
            item.GetTitle().ToLower().Contains(searchTerm) ||
            item.GetAuthor().ToLower().Contains(searchTerm));
    }
}
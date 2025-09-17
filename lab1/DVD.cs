namespace lab1;

public class DVD : LibraryItem
{
    private int runtime; // in minutes

    public DVD(string title, string author, DateTime publication_date, int runtime)
        : base(title, author, publication_date)
    {
        this.runtime = runtime;
    }

    public override void checkout()
    {
        if (available)
        {
            available = false;
            Console.WriteLine($"DVD '{title}' has been checked out.");
        }
        else
        {
            Console.WriteLine($"DVD '{title}' is not available for checkout.");
        }
    }

    public override void return_item()
    {
        if (!available)
        {
            available = true;
            Console.WriteLine($"DVD '{title}' has been returned.");
        }
        else
        {
            Console.WriteLine($"DVD '{title}' is already in the library.");
        }
    }
}
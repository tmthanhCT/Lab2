namespace lab1;

public abstract class LibraryItem
{
    protected string title;
    protected string author;
    protected DateTime publication_date;
    protected bool available;

    public LibraryItem(string title, string author, DateTime publication_date)
    {
        this.title = title;
        this.author = author;
        this.publication_date = publication_date;
        this.available = true;
    }

    public string GetTitle() => title;
    public string GetAuthor() => author;
    public DateTime GetPublicationDate() => publication_date;
    public bool IsAvailable() => available;

    public abstract void checkout();
    public abstract void return_item();
}
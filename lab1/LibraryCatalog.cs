namespace lab1;

public class LibraryCatalog
{
    private List<LibraryItem> items;

    public LibraryCatalog()
    {
        items = new List<LibraryItem>();
    }

    public void AddItem(LibraryItem item)
    {
        items.Add(item);
    }

    public void DisplayAllItems()
    {
        Console.WriteLine("\nLibrary Catalog:");
        Console.WriteLine("---------------");
        foreach (var item in items)
        {
            string itemType = item is Book ? "Book" : "DVD";
            string status = item.IsAvailable() ? "Available" : "Checked Out";
            Console.WriteLine($"{itemType}: '{item.GetTitle()}' by {item.GetAuthor()} - {status}");
        }
        Console.WriteLine();
    }

    public LibraryItem? FindItem(string searchTerm)
    {
        var found = items.Where(item =>
            item.GetTitle().Equals(searchTerm, StringComparison.OrdinalIgnoreCase) ||
            item.GetAuthor().Equals(searchTerm, StringComparison.OrdinalIgnoreCase)).ToList();
        foreach (var item in found)
        {
            if (item.IsAvailable())
            {
                Console.WriteLine($"\nFound available item: '{item.GetTitle()}' by {item.GetAuthor()}");
            }
        }
        if (found.Count > 1)
        {
            Console.WriteLine("\nMultiple items found:");
            foreach (var item in found)
            {
                string status = item.IsAvailable() ? "Available" : "Checked Out";
                Console.WriteLine($"- '{item.GetTitle()}' by {item.GetAuthor()} - {status}");
            }
        }
        searchTerm = searchTerm.ToLower();
        return items.FirstOrDefault(item => 
            item.GetTitle().ToLower().Contains(searchTerm) || 
            item.GetAuthor().ToLower().Contains(searchTerm));
    }

    public void SearchItems(string searchTerm)
    {
        searchTerm = searchTerm.ToLower();
        var foundItems = items.Where(item =>
            item.GetTitle().ToLower().Contains(searchTerm) ||
            item.GetAuthor().ToLower().Contains(searchTerm)).ToList();

        if (foundItems.Any())
        {
            Console.WriteLine($"\nSearch results for '{searchTerm}':");
            foreach (var item in foundItems)
            {
                string itemType = item is Book ? "Book" : "DVD";
                string status = item.IsAvailable() ? "Available" : "Checked Out";
                Console.WriteLine($"{itemType}: '{item.GetTitle()}' by {item.GetAuthor()} - {status}");
            }
        }
        else
        {
            Console.WriteLine($"\nNo items found matching '{searchTerm}'");
        }
    }
    public bool checkOutItem(string title)
    {
        var item = items.FirstOrDefault(i => i.GetTitle().Equals(title, StringComparison.OrdinalIgnoreCase));
        if (item != null && item.IsAvailable())
        {
            item.checkout();
            return true;
        }
        else
        {
            Console.WriteLine($"Item '{title}' is not available for checkout.");
            return false;
        }
    }
}
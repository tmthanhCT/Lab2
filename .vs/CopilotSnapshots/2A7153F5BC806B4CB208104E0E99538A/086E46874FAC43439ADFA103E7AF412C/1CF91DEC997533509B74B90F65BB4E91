namespace lab1;

class Program
{
    static void Main(string[] args)
    {
        // Create a library catalog
        LibraryCatalog catalog = new LibraryCatalog();

        // Add some sample items
        catalog.AddItem(new Book("The Great Gatsby", "F. Scott Fitzgerald", new DateTime(1925, 4, 10), "Fiction"));
        catalog.AddItem(new Book("1984", "George Orwell", new DateTime(1949, 6, 8), "Science Fiction"));
        catalog.AddItem(new DVD("Inception", "Christopher Nolan", new DateTime(2010, 7, 16), 148));
        catalog.AddItem(new DVD("The Matrix", "Wachowski Sisters", new DateTime(1999, 3, 31), 136));

        while (true)
        {
            Console.WriteLine("\nLibrary Management System");
            Console.WriteLine("1. Display all items");
            Console.WriteLine("2. Search for items");
            Console.WriteLine("3. Check out an item");
            Console.WriteLine("4. Return an item");
            Console.WriteLine("5. Exit");
            Console.Write("\nEnter your choice (1-5): ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    catalog.DisplayAllItems();
                    break;

                case "2":
                    Console.Write("Enter search term (title or author): ");
                    string? searchTerm = Console.ReadLine();
                    if (!string.IsNullOrEmpty(searchTerm))
                    {
                        catalog.SearchItems(searchTerm);
                    }
                    break;

                case "3":
                    Console.Write("Enter title to check out: ");
                    string? checkoutTitle = Console.ReadLine();
                    if (!string.IsNullOrEmpty(checkoutTitle))
                    {
                        var item = catalog.FindItem(checkoutTitle);
                        if (item != null)
                        {
                            item.checkout();
                        }
                        else
                        {
                            Console.WriteLine("Item not found.");
                        }
                    }
                    break;

                case "4":
                    Console.Write("Enter title to return: ");
                    string? returnTitle = Console.ReadLine();
                    if (!string.IsNullOrEmpty(returnTitle))
                    {
                        var item = catalog.FindItem(returnTitle);
                        if (item != null)
                        {
                            item.return_item();
                        }
                        else
                        {
                            Console.WriteLine("Item not found.");
                        }
                    }
                    break;

                case "5":
                    Console.WriteLine("Thank you for using the Library Management System!");
                    return;

                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }
    }
}

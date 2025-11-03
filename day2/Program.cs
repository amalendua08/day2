using System;

class LibrarySales
{
    static void Main()
    {
        
        Console.Write("Enter the name of the book: ");
        string bookName = Console.ReadLine();

        Console.Write("Enter the number of copies sold: ");
        int copiesSold = int.Parse(Console.ReadLine());

        Console.Write("Enter the price of one book: ");
        double pricePerBook = double.Parse(Console.ReadLine());

        Console.Write("Is the book on discount (yes/no): ");
        string discountInput = Console.ReadLine().ToLower();

        bool isDiscounted = discountInput == "yes";

      
        double total = copiesSold * pricePerBook;

        if (isDiscounted)
        {
            total = total - (total * 0.10); // Apply 10% discount
        }

        
        Console.WriteLine($"\nYou sold {copiesSold} copies of '{bookName}'. Discount applied: {isDiscounted}. Total: {total:F2}");
    }
}

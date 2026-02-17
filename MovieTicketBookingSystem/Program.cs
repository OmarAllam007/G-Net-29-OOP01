namespace MovieTicketBookingSystem;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter Movie Name: ");
        string movie = Console.ReadLine();

        Console.Write("Enter Ticket Type (0 = Standard , 1 = VIP , 2 = IMAX ): ");
        int typeIndex = int.Parse(Console.ReadLine());
        
        TicketType type = (TicketType)typeIndex;

        Console.Write("Enter Seat Row (A, B, C...): ");
        char row = char.Parse(Console.ReadLine().ToUpper());

        Console.Write("Enter Seat Number: ");
        int num = int.Parse(Console.ReadLine());

        Console.Write("Enter Price: ");
        double price = double.Parse(Console.ReadLine());

        Console.Write("Enter Discuont Amount: ");
        double discount = double.Parse(Console.ReadLine());

       
        Ticket myTicket = new Ticket(movie, type, new Seat(row, num), price);

        
        Console.WriteLine("\n===== Ticket Info =====");
        myTicket.PrintTicket(14);

       
        double discountBefore = discount;
        myTicket.ApplyDiscount(discount); 

        Console.WriteLine("\n===== After Discuont =====");
        Console.WriteLine("Discount Before : " + discountBefore.ToString("F2"));//123.44
        Console.WriteLine("Discount After  : " + discount.ToString("F2"));
        myTicket.PrintTicket(14);
    }
}
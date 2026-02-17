namespace MovieTicketBookingSystem;

public class Ticket
{
    public string MovieName;
    public TicketType Type;
    public Seat Seat;
    private double Price;

    public Ticket(string movieName, TicketType type, Seat seat, double price)
    {
        MovieName = movieName;
        Type = type;
        Seat = seat;
        Price = price;
    }

    public Ticket(string movieName) //or use this(....)
    {
        this.MovieName = movieName;
        this.Type = TicketType.Standard;
        this.Seat = new Seat('A', 1);
        this.Price = 50.0;
    }


    public double CalcTotal(double taxPercent)
    {
        double taxAmount = Price * (taxPercent / 100);
        return Price + taxAmount;
    }

    public double ApplyDiscount(double discountAmount)
    {
        if (discountAmount > 0 && discountAmount <= Price)
        {
            Price = Price - discountAmount;
            return 0; 
        }
        return discountAmount; 
    }
    
    public void PrintTicket(double taxRate)
    {
        Console.WriteLine("Movie      : " + MovieName);
        Console.WriteLine("Type       : " + Type);
        Console.WriteLine("Seat       : " + Seat);
        Console.WriteLine("Price      : " + Price.ToString("F2"));
        Console.WriteLine("Total (" + taxRate + "% tax) : " + CalcTotal(taxRate).ToString("F2"));
    }
    
}
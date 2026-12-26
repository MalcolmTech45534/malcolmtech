namespace MalcolmCityCleaners.Services;

public class BookingRequest
{
    public string Name { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Location { get; set; } = "";
    public string Service { get; set; } = "Home Cleaning";
    public DateTime Date { get; set; } = DateTime.Today;
    public string Notes { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}

public class BookingService
{
    public List<BookingRequest> Bookings { get; } = new();
    public void Add(BookingRequest b) => Bookings.Add(b);
}
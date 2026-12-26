 namespace MalcolmCityCleaners.Models;

public enum JobStatus { PickedUp, Washing, Ready, Delivered, Paid }

public class Job
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = "";
    public string Phone { get; set; } = "";
    public string PickupLocation { get; set; } = "";
    public string Service { get; set; } = "Carpet";
    public double Length { get; set; }
    public double Width { get; set; }
    public double Area => Length * Width;
    public string CarType { get; set; } = "";
    public string Plate { get; set; } = "";
    public decimal Amount { get; set; }
    public JobStatus Status { get; set; } = JobStatus.PickedUp;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}

 public class Staff
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
    public string Role { get; set; } = "";
}
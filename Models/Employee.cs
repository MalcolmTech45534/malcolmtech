namespace MalcolmCityCleaners.Models;
public class Employee
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Role { get; set; } = "Cleaner";
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
    public decimal MonthlySalary { get; set; }
    public decimal TotalPaid { get; set; }
    public DateTime? LastPaidDate { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsAdmin { get; set; } = false;
}

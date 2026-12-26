 namespace MalcolmCityCleaners.Services;

public class PricingService
{
    public decimal CarpetRatePerSqM { get; set; } = 5000;

    public decimal CalculateCarpet(double length, double width)
    {
        return (decimal)(length * width) * CarpetRatePerSqM;
    }

    public decimal CalculateCarWash(string carType)
    {
        return carType switch
        {
            "Small" => 15000,
            "SUV" => 25000,
            "Truck" => 40000,
            _ => 20000
        };
    }
}
namespace ShineCity.Services;

public class SmsService
{
    private readonly HttpClient _http = new();
    private const string ApiKey = "YOUR_AFRICASTALKING_API_KEY";
    private const string Username = "YOUR_USERNAME";

    public async Task SendSms(string phone, string message)
    {
        // 1. For testing, show in console
        Console.WriteLine($"SMS to {phone}: {message}");

        // 2. For real SMS, uncomment this:
        /*
        var data = new FormUrlEncodedContent(new[]
        {
            new KeyValuePair<string,string>("username", Username),
            new KeyValuePair<string,string>("to", phone),
            new KeyValuePair<string,string>("message", message),
            new KeyValuePair<string,string>("from", "ShineCity")
        });
        _http.DefaultRequestHeaders.Add("apiKey", ApiKey);
        await _http.PostAsync("https://api.africastalking.com/version1/messaging", data);
        */
    }

    public Task SendPickupSms(dynamic job)
    {
        string msg = $"Hello {job.CustomerName}, Shine City picked your {job.Service} from {job.PickupLocation}. " +
                     $"Amount: {job.Amount} UGX. We will SMS you when ready. Thank you!";
        return SendSms(job.Phone, msg);
    }

    public Task SendReadySms(dynamic job)
    {
        string msg = $"Hello {job.CustomerName}, your {job.Service} is READY for delivery. " +
                     $"Please make payment of {job.Amount} UGX. Reply YES to confirm delivery. - Shine City Cleaners";
        return SendSms(job.Phone, msg);
    }
    public string GetWhatsAppLink(dynamic job, string type)
    {
        string msg = type == "ready"
            ? $"Hello {job.CustomerName}, your {job.Service} is READY for delivery. Please make payment of {job.Amount} UGX. - Shine City Cleaners"
            : $"Hello {job.CustomerName}, Shine City picked your {job.Service} from {job.PickupLocation}. Amount: {job.Amount} UGX. Thank you!";

        string phone = job.Phone.TrimStart('+');
        if (phone.StartsWith("0")) phone = "256" + phone.Substring(1);

        return $"https://wa.me/{phone}?text={Uri.EscapeDataString(msg)}";
    }
}
namespace AadDeviceToken;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("AadDeviceToken executed.");
        string token = DeviceTokenHelper.GetTokenAsync(DeviceTokenHelper.ClientId, DeviceTokenHelper.ResourceId).GetAwaiter().GetResult();
        Console.WriteLine("Token:");
        Console.WriteLine(token);
    }
}
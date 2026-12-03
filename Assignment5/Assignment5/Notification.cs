namespace Assignment5;

internal class Notification
{
    public void SendSMS(string message)
    {
        Console.WriteLine($"SMS Notification: {message}");
    }

    public void SendWhatsapp(string message)
    {
        Console.WriteLine($"WhatsApp Notification: {message}");
    }

    public void SendConsole(string message)
    {
        Console.WriteLine($"Console Notification: {message}");
    }
}

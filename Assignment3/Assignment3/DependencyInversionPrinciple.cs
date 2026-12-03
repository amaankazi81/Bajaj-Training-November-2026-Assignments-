namespace Assignment3;
internal class DependencyInversionPrinciple
{

    // Abstraction
    public interface IMessageSender
    {
        void SendMessage();
    }

    // Low-level module 1
    public class EmailSender : IMessageSender
    {
        public void SendMessage()
        {
            Console.WriteLine("Email sent successfully");
        }
    }

    // Low-level module 2
    public class SmsSender : IMessageSender
    {
        public void SendMessage()
        {
            Console.WriteLine("SMS sent successfully");
        }
    }

    // High-level module
    public class NotificationService
    {
        private readonly IMessageSender _messageSender;

        public NotificationService(IMessageSender messageSender)
        {
            _messageSender = messageSender;
        }

        public void SendNotification()
        {
            _messageSender.SendMessage();
        }
    }

}

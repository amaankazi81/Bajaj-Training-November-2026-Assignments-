using static Assignment3.DependencyInversionPrinciple;
using static Assignment3.LiskovSubstitutionPrinciple;
using static Assignment3.OpenClosedPrinciple;

namespace Assignment3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==== SOLID Principles ====");

            Console.WriteLine("O - Open/Closed Principle: ");
            PaymentProcessor processor = new PaymentProcessor();
            IPayment payment = new UPIPayment();
            processor.ProcessPayment(payment);

            Console.WriteLine("L - Liskov Substitution Principle: ");
            Bird sparrow = new Sparrow();
            Bird ostrich = new Ostrich();
            sparrow.Eat();
            ostrich.Eat();
            IFlyable flyingBird = new Sparrow();
            flyingBird.Fly();

            Console.WriteLine("D - Dependency Inversion Principle: ");
            IMessageSender sender = new EmailSender();
            NotificationService service = new NotificationService(sender);
            service.SendNotification();
        }
    }
}

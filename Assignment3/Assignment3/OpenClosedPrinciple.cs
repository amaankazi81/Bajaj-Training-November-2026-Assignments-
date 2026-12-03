namespace Assignment3;
internal class OpenClosedPrinciple
{

    public interface IPayment
    {
        void MakePayment();
    }

    // Credit Card Payment
    public class CreditCardPayment : IPayment
    {
        public void MakePayment()
        {
            Console.WriteLine("Credit Card Payment");
        }
    }

    // UPI Payment
    public class UPIPayment : IPayment
    {
        public void MakePayment()
        {
            Console.WriteLine("UPI Payment");
        }
    }

    // Net Banking Payment
    public class NetBankingPayment : IPayment
    {
        public void MakePayment()
        {
            Console.WriteLine("Net Banking Payment");
        }
    }

    // Payment Processor
    public class PaymentProcessor
    {
        public void ProcessPayment(IPayment payment)
        {
            payment.MakePayment();
        }
    }

}

namespace Assignment5;

internal class Program
{
    static void Main(string[] args)
    {
        ATM atm = new ATM();
        Notification notification = new Notification();

        Console.WriteLine("Welcome to the ATM!");

        //SMS Notification
        Console.WriteLine("Subcribe to SMS notifications? (yes/no)");
        string sms = Console.ReadLine()?.Trim().ToLower();

        //Whatsapp Notification
        Console.WriteLine("Subcribe to Whatsapp notifications? (yes/no)");
        string whatsapp = Console.ReadLine()?.Trim().ToLower();

        bool Subscrbed = false;

        if (sms == "yes")
        {
            atm.OnWithdrawal += notification.SendSMS;
            Subscrbed = true;
        }

        if (whatsapp == "yes")
        {
            atm.OnWithdrawal += notification.SendWhatsapp;
            Subscrbed = true;
        }

        if (!Subscrbed)
        {
            atm.OnWithdrawal += notification.SendConsole;
            Subscrbed = true;
        }

        //Boolean running = true;

        while (true)
        {
            Console.WriteLine("\n=======ATM Menu:========");
            Console.WriteLine("1. Check Balance");
            Console.WriteLine("2. Withdraw");
            Console.WriteLine("3. Deposit");
            Console.WriteLine("4. Exit");

            Console.WriteLine("Enter your choice:");
            string choice = Console.ReadLine()?.Trim();

            switch (choice) {
                case "1":
                    atm.CheckBalance() ;
                    break;

                case "2":
                    Console.WriteLine("Enter the amount to withdraw:");
                    if (decimal.TryParse(Console.ReadLine(), out decimal withdrawAmount))
                    {
                        atm.Withdraw(withdrawAmount);
                    }
                    else
                    {
                        atm.Withdraw(-1); // Invalid amount to trigger notification
                    }
                    break;

                case "3":
                    Console.WriteLine("Enter the amount to deposit:");
                    if (decimal.TryParse(Console.ReadLine(), out decimal depositAmount))
                    {
                        atm.Deposit(depositAmount);
                        //Console.WriteLine($"Deposit Successful! Amount: Rs. {depositAmount}. " +
                        //                  $"Balance: Rs. {atm.Balance 
                    }
                    else
                    {
                        atm.Deposit(-1); // Invalid amount to trigger notification
                    }
                    break;

                case "4":
                    Console.WriteLine("Thank you for using the ATM. Goodbye!");
                    return;

            }

        }
    }
}

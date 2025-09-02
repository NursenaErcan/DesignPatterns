/*E-Wallet uygulamasında ödeme süreci algoritması değişebilir:
Ödeme doğrulama, bakiye kontrolü ve işlem kaydı adımları farklı 
ödeme yöntemlerinde farklı olabilir.*/
namespace DesignPatterns.BehavioralPatterns.TemplateMethod
{
    // AbstractClass
    public abstract class PaymentTemplate
    {
        // Template Method
        public void ProcessPayment(decimal amount)
        {
            ValidatePayment(amount);
            CheckBalance(amount);
            MakeTransaction(amount);
            SendNotification(amount);
        }

        protected abstract void ValidatePayment(decimal amount);
        protected abstract void CheckBalance(decimal amount);
        protected abstract void MakeTransaction(decimal amount);
        protected abstract void SendNotification(decimal amount);
    }

    // ConcreteClass 1
    public class CreditCardPayment : PaymentTemplate
    {
        protected override void ValidatePayment(decimal amount)
        {
            Console.WriteLine("Credit Card validation passed.");
        }

        protected override void CheckBalance(decimal amount)
        {
            Console.WriteLine("Credit Card has sufficient limit.");
        }

        protected override void MakeTransaction(decimal amount)
        {
            Console.WriteLine($"Paid {amount} via Credit Card.");
        }

        protected override void SendNotification(decimal amount)
        {
            Console.WriteLine("Notification sent to Credit Card user.");
        }
    }

    // ConcreteClass 2
    public class WalletPayment : PaymentTemplate
    {
        private decimal _walletBalance = 500;

        protected override void ValidatePayment(decimal amount)
        {
            Console.WriteLine("Wallet validation passed.");
        }

        protected override void CheckBalance(decimal amount)
        {
            if (_walletBalance >= amount)
                Console.WriteLine("Sufficient wallet balance.");
            else
                Console.WriteLine("Insufficient wallet balance.");
        }

        protected override void MakeTransaction(decimal amount)
        {
            _walletBalance -= amount;
            Console.WriteLine($"Paid {amount} via Wallet. Remaining balance: {_walletBalance}");
        }

        protected override void SendNotification(decimal amount)
        {
            Console.WriteLine("Notification sent to Wallet user.");
        }
    }

    // Client
    public class TemplateDemo
    {
        public static void Run()
        {
            PaymentTemplate creditPayment = new CreditCardPayment();
            PaymentTemplate walletPayment = new WalletPayment();

            Console.WriteLine("Credit Card Payment:");
            creditPayment.ProcessPayment(200);

            Console.WriteLine("\nWallet Payment:");
            walletPayment.ProcessPayment(300);
        }
    }
}
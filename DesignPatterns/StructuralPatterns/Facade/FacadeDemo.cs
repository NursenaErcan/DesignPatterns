//E-Wallet sisteminde bir ödeme süreci birkaç alt sistem içeriyor:
// Bakiye Kontrolü, Ödeme İşlemi, Bildirim.
//Facade ile istemci sadece MakePayment metodunu çağıracak.


namespace DesignPatterns.StructuralPatterns.Facade
{
    // Alt sistem 1: Bakiye kontrolü
    public class BalanceChecker
    {
        public bool Check(decimal balance, decimal amount)
        {
            if (balance >= amount)
            {
                Console.WriteLine("Balance sufficient.");
                return true;
            }
            Console.WriteLine("Insufficient balance!");
            return false;
        }
    }

    // Alt sistem 2: Ödeme işlemi
    public class PaymentProcessor
    {
        public void Process(decimal amount)
        {
            Console.WriteLine($"Payment of {amount} processed successfully.");
        }
    }

    // Alt sistem 3: Bildirim sistemi
    public class NotificationService
    {
        public void Notify(string message)
        {
            Console.WriteLine("Notification: " + message);
        }
    }
    // Facade sınıfı 

    public class EWalletFacade
    {
        private BalanceChecker _balanceChecker = new BalanceChecker();
        private PaymentProcessor _paymentProcessor = new PaymentProcessor();
        private NotificationService _notificationService = new NotificationService();
        private decimal _balance;

        public EWalletFacade(decimal initialBalance)
        {
            _balance = initialBalance;
        }

        public void MakePayment(decimal amount)
        {
            Console.WriteLine("Starting payment process...");

            if (_balanceChecker.Check(_balance, amount))
            {
                _paymentProcessor.Process(amount);
                _balance -= amount;
                _notificationService.Notify($"Payment of {amount} completed. Remaining balance: {_balance}");
            }

            Console.WriteLine("Payment process finished.");
        }
    }

    // İstemci kodu
    public class FacadeDemo
    {
        public static void Run()
        {
            EWalletFacade wallet = new EWalletFacade(1000);
            wallet.MakePayment(500);
        }


    }
}

/*E-Wallet uygulamasında farklı ödeme stratejileri mevcut:
CreditCardPayment: Kredi kartı ile ödeme
PayPalPayment: PayPal ile ödeme
WalletBalancePayment: Cüzdan bakiyesi ile ödeme*/

namespace DesignPatterns.BehavioralPatterns.Strategy
{
    // Strategy arayüzü
    public interface IPaymentStrategy
    {
        void Pay(decimal amount);
    }

    // Concrete Strategies
    public class CreditCardPayment : IPaymentStrategy
    {
        private string _cardNumber;
        public CreditCardPayment(string cardNumber)
        {
            _cardNumber = cardNumber;
        }

        public void Pay(decimal amount)
        {
            Console.WriteLine($"Paid {amount} using Credit Card {_cardNumber}");
        }
    }

    public class PayPalPayment : IPaymentStrategy
    {
        private string _email;
        public PayPalPayment(string email)
        {
            _email = email;
        }

        public void Pay(decimal amount)
        {
            Console.WriteLine($"Paid {amount} using PayPal account {_email}");
        }
    }

    public class WalletBalancePayment : IPaymentStrategy
    {
        private EWallet _wallet;
        public WalletBalancePayment(EWallet wallet)
        {
            _wallet = wallet;
        }

        public void Pay(decimal amount)
        {
            if (_wallet.Balance >= amount)
            {
                _wallet.Balance -= amount;
                Console.WriteLine($"Paid {amount} using Wallet Balance. Remaining balance: {_wallet.Balance}");
            }
            else
            {
                Console.WriteLine("Insufficient wallet balance!");
            }
        }
    }

    // Context
    public class PaymentContext
    {
        private IPaymentStrategy _strategy;

        public void SetStrategy(IPaymentStrategy strategy)
        {
            _strategy = strategy;
        }

        public void ExecutePayment(decimal amount)
        {
            _strategy.Pay(amount);
        }
    }

    // EWallet sınıfı
    public class EWallet
    {
        public decimal Balance { get; set; }
        public EWallet(decimal balance) { Balance = balance; }
    }

    // Client
    public class StrategyDemo
    {
        public static void Run()
        {
            EWallet myWallet = new EWallet(500);
            PaymentContext context = new PaymentContext();

            context.SetStrategy(new CreditCardPayment("****1234"));
            context.ExecutePayment(200);

            context.SetStrategy(new PayPalPayment("user@example.com"));
            context.ExecutePayment(100);

            context.SetStrategy(new WalletBalancePayment(myWallet));
            context.ExecutePayment(250); // Only 200 left in wallet
        }
    }
}
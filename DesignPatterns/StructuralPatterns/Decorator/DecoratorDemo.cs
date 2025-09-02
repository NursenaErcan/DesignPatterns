//E-Wallet sisteminde ekstra hizmetler eklemek istiyoruz: 
//Cashback, Premium Support gibi.
//Mevcut Wallet sınıfını değiştirmeden yeni özellikler ekleyebiliriz.

namespace DesignPatterns.StructuralPatterns.Decorator
{
    // Component: E-Wallet arayüzü
    public interface IEWallet
    {
        void ShowBalance();
    }

    // Concrete Component: Temel E-Wallet sınıfı
    public class StandardWallet : IEWallet
    {
        public decimal Balance { get; set; }

        public StandardWallet(decimal balance)
        {
            Balance = balance;
        }

        public void ShowBalance()
        {
            Console.WriteLine($"Wallet Balance: {Balance}");
        }
    }

    // Decorator: E-Wallet dekoratör sınıfı
    public abstract class WalletDecorator : IEWallet
    {
        protected IEWallet wallet;

        protected WalletDecorator(IEWallet wallet)
        {
            this.wallet = wallet;
        }

        public virtual void ShowBalance()
        {
            wallet.ShowBalance();
        }
    }
    // Concrete Decorator 1: Cashback özelliği ekler
    public class CashbackWallet : WalletDecorator
    {
        public decimal CashbackAmount { get; set; }

        public CashbackWallet(IEWallet wallet, decimal cashback) : base(wallet)
        {
            CashbackAmount = cashback;
        }

        public override void ShowBalance()
        {
            base.ShowBalance();
            Console.WriteLine($"Cashback Available: {CashbackAmount}");
        }
    }

    // Concrete Decorator 2: Premium destek ekler
    public class PremiumSupportWallet : WalletDecorator
    {
        public PremiumSupportWallet(IEWallet wallet) : base(wallet) { }

        public override void ShowBalance()
        {
            base.ShowBalance();
            Console.WriteLine("Premium Support Enabled");
        }
    }

    // Client Code
    public class DecoratorDemo
    {
        public static void Run()
        {
            IEWallet wallet = new StandardWallet(500);

            // Cashback ekle
            wallet = new CashbackWallet(wallet, 50);

            // Premium Support ekle
            wallet = new PremiumSupportWallet(wallet);

            wallet.ShowBalance();
        }
    }  
}
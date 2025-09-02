/*E-Wallet uygulamasında bakiye sorgulama ve ödeme işlemleri var.
Gerçek ödeme sistemi pahalı veya güvenlik kontrolü gerektiriyor.
Proxy, erişim kontrolü ve lazy initialization sağlar.*/

namespace DesignPatterns.StructuralPatterns.Proxy
{
    // Subject
    public interface IEWallet
    {
        void ShowBalance();
        void MakePayment(decimal amount);
    }
    // RealSubject: Gerçek Wallet
    public class RealWallet : IEWallet
    {
        private decimal _balance;

        public RealWallet(decimal balance)
        {
            _balance = balance;
            Console.WriteLine("RealWallet oluşturuldu.");
        }

        public void ShowBalance()
        {
            Console.WriteLine($"Wallet Balance: {_balance}");
        }

        public void MakePayment(decimal amount)
        {
            if (_balance >= amount)
            {
                _balance -= amount;
                Console.WriteLine($"Payment of {amount} processed. Remaining balance: {_balance}");
            }
            else
            {
                Console.WriteLine("Insufficient balance!");
            }
        }
    }

    // Proxy: Erişim kontrolü ve lazy initialization sağlar
    public class WalletProxy : IEWallet
    {
        private RealWallet _realWallet;
        private decimal _initialBalance;
        private bool _isAdmin;

        public WalletProxy(decimal balance, bool isAdmin)
        {
            _initialBalance = balance;
            _isAdmin = isAdmin;
        }

        private void Initialize()
        {
            if (_realWallet == null)
            {
                _realWallet = new RealWallet(_initialBalance);
            }
        }

        public void ShowBalance()
        {
            Initialize();
            _realWallet.ShowBalance();
        }

        public void MakePayment(decimal amount)
        {
            if (!_isAdmin)
            {
                Console.WriteLine("You do not have permission to make payment.");
                return;
            }

            Initialize();
            _realWallet.MakePayment(amount);
        }
    }

class ProxyDemo
    {
        public static void Run()
        {
            Console.WriteLine("Proxy Pattern Demo:");

            // Normal user
            IEWallet userWallet = new WalletProxy(100, false);
            userWallet.ShowBalance();
            userWallet.MakePayment(30); // Should be denied

            // Admin user
            IEWallet adminWallet = new WalletProxy(200, true);
            adminWallet.ShowBalance();
            adminWallet.MakePayment(50); // Should be allowed
            adminWallet.ShowBalance();
        }
    }


}
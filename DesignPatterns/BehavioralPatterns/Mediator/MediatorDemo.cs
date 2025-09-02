/*E-Wallet uygulamasında Kullanıcılar ve Banka Sistemi mediator üzerinden iletişim kuruyor.

Kullanıcı ödeme yapmak istediğinde, mediator işlemi yönlendiriyor.*/
namespace DesignPatterns.BehavioralPatterns.Mediator
{
    // Mediator arayüzü
    public interface IWalletMediator
    {
        void Notify(object sender, string action, decimal amount);
    }
    // ConcreteMediator
    public class WalletMediator : IWalletMediator
    {
        public User User { get; set; }
        public Bank Bank { get; set; }

        public void Notify(object sender, string action, decimal amount)
        {
            if (action == "Pay")
            {
                if (Bank.CheckBalance(amount))
                {
                    Bank.ProcessPayment(amount);
                    User.ConfirmPayment(amount);
                }
                else
                {
                    User.PaymentFailed(amount);
                }
            }
        }
    }
    // Colleague 1
    public class User
    {
        private IWalletMediator _mediator;

        public User(IWalletMediator mediator)
        {
            _mediator = mediator;
        }

        public void MakePayment(decimal amount)
        {
            Console.WriteLine($"User attempts to pay {amount}");
            _mediator.Notify(this, "Pay", amount);
        }

        public void ConfirmPayment(decimal amount)
        {
            Console.WriteLine($"Payment of {amount} successful.");
        }

        public void PaymentFailed(decimal amount)
        {
            Console.WriteLine($"Payment of {amount} failed!");
        }
    }

    // Colleague 2
    public class Bank
    {
        private IWalletMediator _mediator;
        private decimal _balance;

        public Bank(IWalletMediator mediator, decimal initialBalance)
        {
            _mediator = mediator;
            _balance = initialBalance;
        }

        public bool CheckBalance(decimal amount)
        {
            return _balance >= amount;
        }

        public void ProcessPayment(decimal amount)
        {
            _balance -= amount;
            Console.WriteLine($"Bank processed payment. Remaining balance: {_balance}");
        }
    }

class MediatorDemo
    {
        public static void Run()
        {
            WalletMediator mediator = new WalletMediator();

            Bank bank = new Bank(mediator, 1000);
            User user = new User(mediator);

            mediator.Bank = bank;
            mediator.User = user;

            user.MakePayment(200); // Successful payment
            user.MakePayment(900); // Failed payment due to insufficient funds
        }
    }

}
/* E-Wallet üzerinde farklı işlemleri (bakiye gösterme, ödeme yapma) nesneler olarak kapsüllemek, sırayla çalıştırmak ve invoker üzerinden yönetmek.*/
namespace DesignPatterns.BehavioralPatterns.Command
{
    // Command
    public interface ICommand
    {
        void Execute();
    }
    // Receiver: Gerçek işlem yapan nesne
    public class Wallet
    {
        public decimal Balance { get; private set; }

        public Wallet(decimal balance)
        {
            Balance = balance;
        }

        public void ShowBalance()
        {
            Console.WriteLine($"Wallet Balance: {Balance}");
        }

        public void MakePayment(decimal amount)
        {
            if (Balance >= amount)
            {
                Balance -= amount;
                Console.WriteLine($"Payment of {amount} processed. Remaining Balance: {Balance}");
            }
            else
            {
                Console.WriteLine("Insufficient balance!");
            }
        }
    }
    // ConcreteCommand: Execute çağrıldığında işlemi yapar
    public class ShowBalanceCommand : ICommand
    {
        private Wallet _wallet;

        public ShowBalanceCommand(Wallet wallet)
        {
            _wallet = wallet;
        }

        public void Execute()
        {
            _wallet.ShowBalance();
        }
    }
    public class MakePaymentCommand : ICommand
    {
        private Wallet _wallet;
        private decimal _amount;

        public MakePaymentCommand(Wallet wallet, decimal amount)
        {
            _wallet = wallet;
            _amount = amount;
        }

        public void Execute()
        {
            _wallet.MakePayment(_amount);
        }
    }
    // Invoker
    public class WalletInvoker
    {
        private List<ICommand> _commands = new List<ICommand>();

        public void AddCommand(ICommand command)
        {
            _commands.Add(command);
        }

        public void ExecuteCommands()
        {
            foreach (var command in _commands)
            {
                command.Execute();
            }
            _commands.Clear();
        }
    }
    class CommandDemo
    {
        public static void Run()
        {
            Wallet myWallet = new Wallet(100);
            WalletInvoker invoker = new WalletInvoker();

            // Komutları oluştur
            ICommand showBalance = new ShowBalanceCommand(myWallet);
            ICommand makePayment = new MakePaymentCommand(myWallet, 30);

            // Komutları invoker'a ekle
            invoker.AddCommand(showBalance);
            invoker.AddCommand(makePayment);
            invoker.AddCommand(showBalance); // Ödeme sonrası bakiyeyi göster

            // Tüm komutları çalıştır
            invoker.ExecuteCommands();
        }

    }
}
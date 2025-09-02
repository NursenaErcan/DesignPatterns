/*E-Wallet üzerinde bakiye değişiklikleri oluyor.

Kullanıcı yanlış ödeme yaparsa önceki duruma geri dönebilir.*/

namespace DesignPatterns.BehavioralPatterns.Memento
{
    // Memento
    public class WalletMemento
    {
        public decimal Balance { get; private set; }

        public WalletMemento(decimal balance)
        {
            Balance = balance;
        }
    }

    // Originator
    public class EWallet
    {
        public decimal Balance { get; private set; }

        public EWallet(decimal balance)
        {
            Balance = balance;
        }

        public void MakePayment(decimal amount)
        {
            if (Balance >= amount)
            {
                Balance -= amount;
                Console.WriteLine($"Payment of {amount} done. New Balance: {Balance}");
            }
            else
            {
                Console.WriteLine("Insufficient balance!");
            }
        }

        public WalletMemento Save()
        {
            return new WalletMemento(Balance);
        }

        public void Restore(WalletMemento memento)
        {
            Balance = memento.Balance;
            Console.WriteLine($"Balance restored to: {Balance}");
        }
    }

    // Caretaker
    public class WalletCaretaker
    {
        private Stack<WalletMemento> _history = new Stack<WalletMemento>();

        public void SaveState(EWallet wallet)
        {
            _history.Push(wallet.Save());
        }

        public void Undo(EWallet wallet)
        {
            if (_history.Count > 0)
            {
                wallet.Restore(_history.Pop());
            }
            else
            {
                Console.WriteLine("No previous state to restore.");
            }
        }
    }

    // Client
    public class MementoDemo
    {
        public static void Run()
        {
            EWallet myWallet = new EWallet(1000);
            WalletCaretaker caretaker = new WalletCaretaker();

            // İlk durum kaydedildi
            caretaker.SaveState(myWallet);

            myWallet.MakePayment(200); // 800
            caretaker.SaveState(myWallet);

            myWallet.MakePayment(500); // 300

            Console.WriteLine("\nUndo last operation:");
            caretaker.Undo(myWallet); // 800

            Console.WriteLine("Undo again:");
            caretaker.Undo(myWallet); // 1000
        }
    }

}

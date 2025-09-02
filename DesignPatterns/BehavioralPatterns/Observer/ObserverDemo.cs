/* E-Wallet uygulamasında bakiye değişikliği olduğunda,
 kullanıcıya ve banka sistemine bildirim gönderiliyor.*/

namespace DesignPatterns.BehavioralPatterns.Observer
{
   // Observer arayüzü
public interface IWalletObserver
{
    void Update(decimal balance);
}

// Subject
public class Wallet
{
    private List<IWalletObserver> _observers = new List<IWalletObserver>();
    private decimal _balance;

    public decimal Balance 
    { 
        get => _balance; 
        private set
        {
            _balance = value;
            Notify();
        } 
    }

    public Wallet(decimal initialBalance)
    {
        _balance = initialBalance;
    }

    public void Attach(IWalletObserver observer)
    {
        _observers.Add(observer);
    }

    public void Detach(IWalletObserver observer)
    {
        _observers.Remove(observer);
    }

    private void Notify()
    {
        foreach (var observer in _observers)
        {
            observer.Update(_balance);
        }
    }

    public void MakePayment(decimal amount)
    {
        if (_balance >= amount)
        {
            Balance -= amount;
            Console.WriteLine($"Payment of {amount} done.");
        }
        else
        {
            Console.WriteLine("Insufficient balance!");
        }
    }
}

// ConcreteObserver 1
public class UserNotification : IWalletObserver
{
    public void Update(decimal balance)
    {
        Console.WriteLine($"[User] New balance: {balance}");
    }
}

// ConcreteObserver 2
public class BankNotification : IWalletObserver
{
    public void Update(decimal balance)
    {
        Console.WriteLine($"[Bank] Balance updated: {balance}");
    }
}

// Client
public class ObserverDemo
{
    public static void Run()
    {
        Wallet myWallet = new Wallet(1000);

        UserNotification userNotifier = new UserNotification();
        BankNotification bankNotifier = new BankNotification();

        myWallet.Attach(userNotifier);
        myWallet.Attach(bankNotifier);

        myWallet.MakePayment(200);
        myWallet.MakePayment(500);
    }
}
}
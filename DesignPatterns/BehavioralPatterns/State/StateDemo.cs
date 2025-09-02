/*E-Wallet uygulamasında kullanıcı bakiyesi yüksek, düşük veya sıfır durumunda farklı davranış sergiliyor:
HighBalanceState: Her işlem kabul edilir
LowBalanceState: Uyarı verir
NoBalanceState: Ödeme reddedilir */ 
namespace DesignPatterns.BehavioralPatterns.State
{
    // State arayüzü
    public interface IWalletState
    {
        void MakePayment(EWallet wallet, decimal amount);
    }

    // Concrete States
    public class HighBalanceState : IWalletState
    {
        public void MakePayment(EWallet wallet, decimal amount)
        {
            wallet.Balance -= amount;
            Console.WriteLine($"Payment of {amount} successful. Balance: {wallet.Balance}");

            if (wallet.Balance < 200 && wallet.Balance > 0)
                wallet.SetState(new LowBalanceState());
            else if (wallet.Balance <= 0)
                wallet.SetState(new NoBalanceState());
        }
    }

    public class LowBalanceState : IWalletState
    {
        public void MakePayment(EWallet wallet, decimal amount)
        {
            wallet.Balance -= amount;
            Console.WriteLine($"Payment of {amount} done but balance is low: {wallet.Balance}");

            if (wallet.Balance <= 0)
                wallet.SetState(new NoBalanceState());
        }
    }

    public class NoBalanceState : IWalletState
    {
        public void MakePayment(EWallet wallet, decimal amount)
        {
            Console.WriteLine($"Payment of {amount} failed! Balance is zero.");
        }
    }

    // Context
    public class EWallet
    {
        public decimal Balance { get; set; }
        private IWalletState _state;

        public EWallet(decimal initialBalance)
        {
            Balance = initialBalance;
            if (Balance > 200)
                _state = new HighBalanceState();
            else if (Balance > 0)
                _state = new LowBalanceState();
            else
                _state = new NoBalanceState();
        }

        public void SetState(IWalletState state)
        {
            _state = state;
        }

        public void MakePayment(decimal amount)
        {
            _state.MakePayment(this, amount);
        }
    }

    // Client
    public class StateDemo
    {
        public static void Run()
        {
            EWallet wallet = new EWallet(500);

            wallet.MakePayment(100); // HighBalanceState
            wallet.MakePayment(250); // LowBalanceState
            wallet.MakePayment(200); // NoBalanceState
        }
    }
}
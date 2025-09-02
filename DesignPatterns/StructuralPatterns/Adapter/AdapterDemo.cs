using System;
using System.Collections.Generic;
namespace DesignPatterns.StructuralPatterns.Adapter
/*İstemci (IPayment) MakePayment(decimal amount) metodunu kullanmak istiyor.
Mevcut sistem (BankTransfer) ise Transfer(string accountNo, decimal amount) metoduna sahip.
Adapter Pattern, bu uyumsuz arayüzleri birbirine bağlar.*/
{
    // Target Arayüz: İstemcinin beklediği arayüz
    public interface IPayment
    {
        void MakePayment(decimal amount);
    }


    // Mevcut Sınıf: Uyumlu olmayan arayüz
    public class BankTransfer
    {
        public void Transfer(string accountNo, decimal amount)
        {
            Console.WriteLine($"Transferred {amount} to account {accountNo} via bank transfer.");
        }
    }

    // Adapter: Target arayüzünü implemente ediyor
    public class BankAdapter : IPayment
    {
        private readonly BankTransfer _bankTransfer;
        private readonly string _accountNo;

        public BankAdapter(BankTransfer bankTransfer, string accountNo)
        {
            _bankTransfer = bankTransfer;
            _accountNo = accountNo;
        }

        public void MakePayment(decimal amount)
        {
            // Target arayüzü çağrıldığında adaptee metodu çağrılıyor
            _bankTransfer.Transfer(_accountNo, amount);
        }
    }

  public class AdapterDemo
    {
        public static void Run()
        {
            // Mevcut sınıf
            BankTransfer bankTransfer = new BankTransfer();
            // Adapter ile birlikte kullanılıyor
            IPayment payment = new BankAdapter(bankTransfer, "123456789");
            payment.MakePayment(100.00m);
        }
    }

}
using System;
using System.Collections.Generic;
/* Uygulamada sadece bir tane E-Wallet nesnesi olmasını sağlamak.
Farklı yerlerden erişildiğinde aynı cüzdan nesnesi kullanılır.
Thread-safe olarak tasarlandı → çoklu threadlerde güvenli.*/
namespace DesignPatterns.CreationalPatterns.Singleton
{
    public class EWallet
    {
        private static EWallet _instance;    // Tek örnek (singleton)
        private static readonly object _lock = new object(); // Thread-safe için kilit

        public string Owner { get; private set; }
        public string Currency { get; private set; }
        public decimal Balance { get; private set; }
        public List<string> Cards { get; private set; }

        // Private constructor (dışarıdan new yapılamaz)
        private EWallet(string owner, string currency, decimal initialBalance)
        {
            Owner = owner;
            Currency = currency;
            Balance = initialBalance;
            Cards = new List<string>();
        }

        // Global erişim noktası
        public static EWallet GetInstance(string owner, string currency = "USD", decimal initialBalance = 0)
        {
            // İlk kez çağrıldığında nesne oluşturulur
            if (_instance == null)
            {
                lock (_lock) // Thread-safe
                {
                    if (_instance == null)
                        _instance = new EWallet(owner, currency, initialBalance);
                }
            }
            return _instance;
        }

        public void AddFunds(decimal amount)
        {
            Balance += amount;
        }

        public void AddCard(string card)
        {
            Cards.Add(card);
        }

        public override string ToString()
        {
            return $"Owner: {Owner}, Currency: {Currency}, Balance: {Balance}, Cards: [{string.Join(", ", Cards)}]";
        }
    }


    public class SingletonDemo
    {
        public static void Run()
        {
            // İlk çağrıda nesne oluşturulur
            EWallet wallet1 = EWallet.GetInstance("Nursena", "USD", 500);
            wallet1.AddCard("Visa ****1234");

            // İkinci çağrı aynı instance'ı döner
            EWallet wallet2 = EWallet.GetInstance("Ercan", "EUR", 1000);
            wallet2.AddFunds(200);

            Console.WriteLine("Wallet1: " + wallet1);
            Console.WriteLine("Wallet2: " + wallet2);

            Console.WriteLine("\nwallet1 == wallet2 ? " + (wallet1 == wallet2));
        }
        /*wallet1 ilk çağrıda oluşturuluyor → Nursena adına açıldı.

wallet2 çağrısı yeni new oluşturmaz, aynı instance döner. Bu yüzden hala Nursena’nın cüzdanı kullanılıyor.

wallet1 ve wallet2 aynı nesneyi işaret ettiği için bakiye ve kartlar ortak.
    */
    }
}

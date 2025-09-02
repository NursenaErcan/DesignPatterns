using System;
using System.Collections.Generic;
/*Farklı türde cüzdanlar (Basic, Balanced, Premium, Flexible) yaratmak ve ortak bir arayüz (IWallet) üzerinden işlem yapmak. Böylece istemci kod somut sınıflara bağımlı olmaz ve yeni cüzdan tipleri kolay eklenebilir.*/
namespace DesignPatterns.CreationalPatterns.Factory
{
    // Product interface
    public interface IWallet
    {
        string Isim { get; }
        double Bakiye { get; }
        bool OdemeYapabilir { get; }
        void BilgileriGoster();
    }

    // Concrete Product
    public class Wallet : IWallet
    {
        public string Isim { get; private set; }
        public double Bakiye { get; private set; }
        public bool OdemeYapabilir { get; private set; }

        public Wallet(string isim, double bakiye, bool odemeYapabilir)
        {
            this.Isim = isim;
            this.Bakiye = bakiye;
            this.OdemeYapabilir = odemeYapabilir;
        }

        public void BilgileriGoster()
        {
            Console.WriteLine($"{Isim} - Bakiye: {Bakiye} TL - Ödeme: {(OdemeYapabilir ? "Var" : "Yok")}");
        }
    }

    // Creator - Factory metodunu tanımlar
    public abstract class WalletFactory
    {
        public abstract IWallet CreateWallet(string isim);

        public void DisplayWalletInfo(string isim)
        {
            IWallet wallet = CreateWallet(isim);
            wallet.BilgileriGoster();
        }
    }

    // Concrete Creator - Basit cüzdan Factory
    public class BasicWalletFactory : WalletFactory
    {
        public override IWallet CreateWallet(string isim)
        {
            return new Wallet(isim, 0, false);
        }
    }

    // Concrete Creator - Bakiyeli cüzdan Factory
    public class BalancedWalletFactory : WalletFactory
    {
        private double _bakiye;

        public BalancedWalletFactory(double bakiye)
        {
            _bakiye = bakiye;
        }

        public override IWallet CreateWallet(string isim)
        {
            return new Wallet(isim, _bakiye, false);
        }
    }

    // Concrete Creator - Premium cüzdan Factory
    public class PremiumWalletFactory : WalletFactory
    {
        private double _bakiye;

        public PremiumWalletFactory(double bakiye)
        {
            _bakiye = bakiye;
        }

        public override IWallet CreateWallet(string isim)
        {
            return new Wallet(isim, _bakiye, true);
        }
    }

    // Parametreli Factory için alternatif yaklaşım
    public class FlexibleWalletFactory : WalletFactory
    {
        private double _bakiye;
        private bool _odemeYapabilir;

        public FlexibleWalletFactory(double bakiye = 0, bool odemeYapabilir = false)
        {
            _bakiye = bakiye;
            _odemeYapabilir = odemeYapabilir;
        }

        public override IWallet CreateWallet(string isim)
        {
            return new Wallet(isim, _bakiye, _odemeYapabilir);
        }
    }

    // Demo sınıfı
    public class FactoryDemo
    {
        public static void Run()
        {
            Console.WriteLine("=== FACTORY METHOD PATTERN DEMO ===");
            Console.WriteLine();

            // Farklı factory'ler oluştur
            WalletFactory basicFactory = new BasicWalletFactory();
            WalletFactory balancedFactory = new BalancedWalletFactory(500);
            WalletFactory premiumFactory = new PremiumWalletFactory(1000);
            WalletFactory flexibleFactory = new FlexibleWalletFactory(250, true);

            List<WalletFactory> walletFactories = new List<WalletFactory>
            {
                basicFactory,
                balancedFactory,
                premiumFactory,
                flexibleFactory
            };

            string[] isimler = { "Ahmet'in Cüzdanı", "Ayşe'nin Cüzdanı", "Mehmet'in Cüzdanı", "Ali'nin Cüzdanı" };

            // Her factory için cüzdan oluştur ve göster
            for (int i = 0; i < walletFactories.Count; i++)
            {
                IWallet wallet = walletFactories[i].CreateWallet(isimler[i]);
                wallet.BilgileriGoster();
            }

            Console.WriteLine();
            Console.WriteLine("=== ORTAK METOD KULLANIMI ===");
            
            // Factory'lerin ortak metodunu kullanma
            basicFactory.DisplayWalletInfo("Veli'nin Cüzdanı");
            premiumFactory.DisplayWalletInfo("Zeynep'in Cüzdanı");
        }
    }

    // Factory Method ile nesne havuzu örneği
    public class WalletPoolFactory : WalletFactory
    {
        private Dictionary<string, IWallet> _walletPool = new Dictionary<string, IWallet>();
        private double _defaultBakiye;
        private bool _defaultOdeme;

        public WalletPoolFactory(double defaultBakiye = 0, bool defaultOdeme = false)
        {
            _defaultBakiye = defaultBakiye;
            _defaultOdeme = defaultOdeme;
        }

        public override IWallet CreateWallet(string isim)
        {
            // Eğer havuzda varsa mevcut olanı döndür
            if (_walletPool.ContainsKey(isim))
            {
                Console.WriteLine($"Havuzdan alınıyor: {isim}");
                return _walletPool[isim];
            }

            // Yoksa yeni oluştur ve havuza ekle
            Console.WriteLine($"Yeni oluşturuluyor: {isim}");
            var newWallet = new Wallet(isim, _defaultBakiye, _defaultOdeme);
            _walletPool.Add(isim, newWallet);
            return newWallet;
        }

        public void ClearPool()
        {
            _walletPool.Clear();
            Console.WriteLine("Havuz temizlendi.");
        }
    }
}
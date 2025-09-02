using System;
using System.Collections.Generic;
using DesignPatterns.Utilities;
/* Farklı türde cüzdanlar (Basic, Premium, Corporate) ve özelliklerini (ödeme, para transferi, rapor) tek bir tutarlı aile olarak üretmek. Böylece aynı tür nesneler birbiriyle uyumlu olur ve istemci kod değişmeden farklı türler kullanılabilir.*/
namespace DesignPatterns.CreationalPatterns.AbstractFactory
{
    // Abstract Product A - Temel cüzdan arayüzü
    public interface IWallet
    {
        string Isim { get; }
        double Bakiye { get; }
        bool OdemeYapabilir { get; }
        void BilgileriGoster();
    }

    // Abstract Product B - Ek özellikler arayüzü
    public interface IWalletFeatures
    {
        void ParaTransferiYap(double miktar);
        void OdemeYap(double miktar);
        string RaporAl();
    }

    // Concrete Product A1 - Temel cüzdan
    public class BasicWallet : IWallet
    {
        public string Isim { get; set; }
        public double Bakiye { get; private set; }
        public bool OdemeYapabilir { get; private set; }

        public BasicWallet(string isim, double bakiye, bool odemeYapabilir)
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

    // Concrete Product A2 - Premium cüzdan
    public class PremiumWallet : IWallet
    {
        public string Isim { get; set; }
        public double Bakiye { get; private set; }
        public bool OdemeYapabilir { get; private set; }
        public decimal FaizOrani { get; private set; }

        public PremiumWallet(string isim, double bakiye, bool odemeYapabilir, decimal faizOrani = 0.05m)
        {
            this.Isim = isim;
            this.Bakiye = bakiye;
            this.OdemeYapabilir = odemeYapabilir;
            this.FaizOrani = faizOrani;
        }

        public void BilgileriGoster()
        {
            Console.WriteLine($"{Isim} - Bakiye: {Bakiye} TL - Ödeme: {(OdemeYapabilir ? "Var" : "Yok")} - Faiz: {FaizOrani * 100}%");
        }
    }

    // Concrete Product B1 - Temel özellikler
    public class BasicWalletFeatures : IWalletFeatures
    {
        private IWallet _wallet;

        public BasicWalletFeatures(IWallet wallet)
        {
            _wallet = wallet;
        }

        public void ParaTransferiYap(double miktar)
        {
            Console.WriteLine($"Temel para transferi: {miktar} TL");
        }

        public void OdemeYap(double miktar)
        {
            if (_wallet.OdemeYapabilir && _wallet.Bakiye >= miktar)
            {
                Console.WriteLine($"Ödeme yapıldı: {miktar} TL");
            }
            else
            {
                Console.WriteLine("Ödeme yapılamadı");
            }
        }

        public string RaporAl()
        {
            return $"Temel rapor - Bakiye: {_wallet.Bakiye} TL";
        }
    }

    // Concrete Product B2 - Premium özellikler
    public class PremiumWalletFeatures : IWalletFeatures
    {
        private PremiumWallet _wallet;

        public PremiumWalletFeatures(PremiumWallet wallet)
        {
            _wallet = wallet;
        }

        public void ParaTransferiYap(double miktar)
        {
            Console.WriteLine($"Premium para transferi: {miktar} TL - Anında işlem");
        }

        public void OdemeYap(double miktar)
        {
            if (_wallet.OdemeYapabilir && _wallet.Bakiye >= miktar)
            {
                double bonus = miktar * 0.01; // %1 bonus
                Console.WriteLine($"Premium ödeme yapıldı: {miktar} TL - Kazanılan bonus: {bonus} TL");
            }
            else
            {
                Console.WriteLine("Ödeme yapılamadı");
            }
        }

        public string RaporAl()
        {
            return $"Premium rapor - Bakiye: {_wallet.Bakiye} TL - Faiz Oranı: {_wallet.FaizOrani * 100}%";
        }
    }

    // Abstract Factory
    public interface IWalletFactory
    {
        IWallet CreateWallet(string isim, double bakiye);
        IWalletFeatures CreateWalletFeatures(IWallet wallet);
    }

    // Concrete Factory 1 - Temel Cüzdan Fabrikası
    public class BasicWalletFactory : IWalletFactory
    {
        public IWallet CreateWallet(string isim, double bakiye)
        {
            return new BasicWallet(isim, bakiye, false);
        }

        public IWalletFeatures CreateWalletFeatures(IWallet wallet)
        {
            return new BasicWalletFeatures(wallet);
        }
    }

    // Concrete Factory 2 - Premium Cüzdan Fabrikası
    public class PremiumWalletFactory : IWalletFactory
    {
        public IWallet CreateWallet(string isim, double bakiye)
        {
            return new PremiumWallet(isim, bakiye, true, 0.07m);
        }

        public IWalletFeatures CreateWalletFeatures(IWallet wallet)
        {
            return new PremiumWalletFeatures((PremiumWallet)wallet);
        }
    }

    // Concrete Factory 3 - Kurumsal Cüzdan Fabrikası
    public class CorporateWalletFactory : IWalletFactory
    {
        public IWallet CreateWallet(string isim, double bakiye)
        {
            return new PremiumWallet(isim, bakiye, true, 0.03m) { Isim = $"[KURUMSAL] {isim}" };
        }

        public IWalletFeatures CreateWalletFeatures(IWallet wallet)
        {
            return new PremiumWalletFeatures((PremiumWallet)wallet);
        }
    }

    // İstemci Sınıfı
    public class WalletClient
    {
        private IWallet _wallet;
        private IWalletFeatures _features;

        public WalletClient(IWalletFactory factory, string isim, double bakiye)
        {
            _wallet = factory.CreateWallet(isim, bakiye);
            _features = factory.CreateWalletFeatures(_wallet);
        }

        public void ShowWalletInfo()
        {
            _wallet.BilgileriGoster();
        }

        public void MakePayment(double amount)
        {
            _features.OdemeYap(amount);
        }

        public void TransferMoney(double amount)
        {
            _features.ParaTransferiYap(amount);
        }

        public void GenerateReport()
        {
            Console.WriteLine(_features.RaporAl());
        }
    }

    // Demo Sınıfı
    public class AbstractFactoryDemo
    {
        public static void Run()
        {
            Console.WriteLine("=== ABSTRACT FACTORY PATTERN DEMO ===");
            Console.WriteLine();

            // Farklı factory'ler oluştur
            IWalletFactory basicFactory = new BasicWalletFactory();
            IWalletFactory premiumFactory = new PremiumWalletFactory();
            IWalletFactory corporateFactory = new CorporateWalletFactory();

            List<IWalletFactory> factories = new List<IWalletFactory>
            {
                basicFactory,
                premiumFactory,
                corporateFactory
            };

            string[] isimler = { "Ahmet'in Cüzdanı", "Ayşe'nin Cüzdanı", "Şirket Cüzdanı" };
            double[] bakiyeler = { 1000, 5000, 10000 };

            // Her factory için ilişkili nesneleri oluştur
            for (int i = 0; i < factories.Count; i++)
            {
                Console.WriteLine($"\n--- {factories[i].GetType().Name} ---");
                
                var client = new WalletClient(factories[i], isimler[i], bakiyeler[i]);
                client.ShowWalletInfo();
                client.MakePayment(200);
                client.TransferMoney(500);
                client.GenerateReport();
            }

            Console.WriteLine("\n=== FARKLI FABRİKA KOMBİNASYONLARI ===");
            
            // Aynı factory'den tutarlı nesne ailesi oluşturma
            var premiumClient = new WalletClient(premiumFactory, "Mehmet'in Premium Cüzdanı", 7500);
            premiumClient.ShowWalletInfo();
            premiumClient.MakePayment(1000);
        }
    }

    // Factory Provider - Runtime'da factory seçimi
    public static class WalletFactoryProvider
    {
        public static IWalletFactory GetFactory(string walletType)
        {
            return walletType.ToLower() switch
            {
                "basic" => new BasicWalletFactory(),
                "premium" => new PremiumWalletFactory(),
                "corporate" => new CorporateWalletFactory(),
                _ => throw new ArgumentException("Geçersiz cüzdan tipi")
            };
        }
    }
}
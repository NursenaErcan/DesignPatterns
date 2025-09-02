using System;
using System.Collections.Generic;
using DesignPatterns.Utilities;
/*E-Wallet nesnelerini esnek ve okunabilir bir şekilde oluşturmak. Özellikle opsiyonel parametreler (bakiye, ödeme yeteneği) olan nesneler için constructor yerine builder kullanmak avantaj sağlar.*/
namespace DesignPatterns.CreationalPatterns.Builder
{
using System;

// Cüzdan sınıfı
public class EWallet
{
    public string Isim { get; private set; }
    public double Bakiye { get; private set; }
    public bool OdemeYapabilir { get; private set; }
    
    // Builder 
    private EWallet(WalletBuilder builder)
    {
        this.Isim = builder.Isim;
        this.Bakiye = builder.Bakiye;
        this.OdemeYapabilir = builder.OdemeYapabilir;
    }
    
    public void BilgileriGoster()
    {
        Console.WriteLine($"{Isim} - Bakiye: {Bakiye} TL - Ödeme: {(OdemeYapabilir ? "Var" : "Yok")}");
    }
    
    // Builder sınıfı
    public class WalletBuilder
    {
        public string Isim { get; private set; }
        public double Bakiye { get; private set; }
        public bool OdemeYapabilir { get; private set; }
        
        
        public WalletBuilder(string isim)
        {
            this.Isim = isim;
            this.Bakiye = 0;
            this.OdemeYapabilir = false;
        }
        
        
        public WalletBuilder BakiyeEkle(double bakiye)
        {
            this.Bakiye = bakiye;
            return this;
        }
        
        public WalletBuilder OdemeOlsun()
        {
            this.OdemeYapabilir = true;
            return this;
        }
        
        // Cüzdanı oluştur
        public EWallet Build()
        {
            return new EWallet(this);
        }
    }
}

public class BuilderDemo
{
    public static void Run()
    {
        
        EWallet cuzdan1 = new EWallet.WalletBuilder("Ahmet'in Cüzdanı")
            .Build();
        
       
        EWallet cuzdan2 = new EWallet.WalletBuilder("Ayşe'nin Cüzdanı")
            .BakiyeEkle(100.0)
            .Build();
        
       
        EWallet cuzdan3 = new EWallet.WalletBuilder("Mehmet'in Cüzdanı")
            .BakiyeEkle(500.0)
            .OdemeOlsun()
            .Build();
        
        
        cuzdan1.BilgileriGoster();
        cuzdan2.BilgileriGoster();
        cuzdan3.BilgileriGoster();
    }
}
}
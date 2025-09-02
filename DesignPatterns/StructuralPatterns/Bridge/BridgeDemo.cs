//Senaryo:
//Farklı ödeme yöntemleri (PayPal, Bank Transfer) var.
//E-Wallet’in farklı türleri (StandardWallet, PremiumWallet) var.
//Her cüzdan türü her ödeme yöntemiyle çalışabilmeli.

namespace DesignPatterns.StructuralPatterns.Bridge
{
    using System;

// Implementor: Ödeme yöntemleri arayüzü
public interface IPaymentMethod
{
    void Pay(decimal amount);
}

// Concrete Implementor 1: Banka transferi
public class BankTransfer : IPaymentMethod
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"Paid {amount} via Bank Transfer.");
    }
}

// Concrete Implementor 2: PayPal
public class PayPal : IPaymentMethod
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"Paid {amount} via PayPal.");
    }
}

// Abstraction: E-Wallet
public abstract class EWallet
{
    protected IPaymentMethod paymentMethod;

    protected EWallet(IPaymentMethod method)
    {
        paymentMethod = method;
    }

    public abstract void MakePayment(decimal amount);
}

// Refined Abstraction 1: Standard Wallet
public class StandardWallet : EWallet
{
    public StandardWallet(IPaymentMethod method) : base(method) { }

    public override void MakePayment(decimal amount)
    {
        Console.WriteLine("Standard Wallet Processing...");
        paymentMethod.Pay(amount);
    }
}

// Refined Abstraction 2: Premium Wallet
public class PremiumWallet : EWallet
{
    public PremiumWallet(IPaymentMethod method) : base(method) { }

    public override void MakePayment(decimal amount)
    {
        Console.WriteLine("Premium Wallet Processing with extra features...");
        paymentMethod.Pay(amount);
    }
}

// Client
  public class BridgeDemo
    {
        public static void Run()
    {
        // Standard wallet + Bank
        EWallet wallet1 = new StandardWallet(new BankTransfer());
        wallet1.MakePayment(500);

        // Premium wallet + PayPal
        EWallet wallet2 = new PremiumWallet(new PayPal());
        wallet2.MakePayment(1000);
    }
}

}
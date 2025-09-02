using System;
using System.Collections.Generic;
/*Mevcut bir E-Wallet nesnesinden hızlı bir şekilde yeni nesneler oluşturmak.
Shallow copy: Referansları kopyalar → değişiklikler orijinal nesneyi etkiler
Deep copy: Tüm nesne bağımsız olarak kopyalanır → değişiklikler orijinali etkilemez*/
namespace DesignPatterns.CreationalPatterns.Prototype
{
    public interface IWalletPrototype
    {
        EWallet Clone();
        EWallet DeepClone();
    }

    public class EWallet : IWalletPrototype
    {
        public string Owner { get; set; }
        public string Currency { get; set; }
        public decimal Balance { get; set; }
        public List<string> Cards { get; set; } = new List<string>();

        // Shallow Copy
        public EWallet Clone()
        {
            return (EWallet)this.MemberwiseClone();
        }

        // Deep Copy
        public EWallet DeepClone()
        {
            EWallet copy = (EWallet)this.MemberwiseClone();
            copy.Cards = new List<string>(this.Cards); // bağımsız liste
            return copy;
        }

        public override string ToString()
        {
            return $"Owner: {Owner}, Currency: {Currency}, Balance: {Balance}, Cards: [{string.Join(", ", Cards)}]";
        }
    }

    public class PrototypeDemo
    {
        public static void Run()
        {
            Console.WriteLine("\n Prototype Pattern Demo");
            Console.WriteLine("=========================");
            
            // Orijinal Wallet
            EWallet original = new EWallet
            {
                Owner = "Nursena",
                Currency = "USD",
                Balance = 500,
                Cards = new List<string> { "Visa ****1234", "Mastercard ****5678" }
            };

            Console.WriteLine("Original Wallet Created:");
            Console.WriteLine(original);

            // Shallow Copy Test
            Console.WriteLine("\n--- Shallow Copy Test ---");
            EWallet shallowCopy = original.Clone();
            shallowCopy.Owner = "Ercan";
            shallowCopy.Cards.Clear(); // Klonun kartlarını temizliyoruz

            Console.WriteLine("After Shallow Copy Modification:");
            Console.WriteLine("Original: " + original);   // Kartlar da silinmiş!
            Console.WriteLine("Shallow:  " + shallowCopy);

            // Reset for deep copy test
            original.Cards = new List<string> { "Visa ****1234", "Mastercard ****5678" };

            // Deep Copy Test
            Console.WriteLine("\n--- Deep Copy Test ---");
            EWallet deepCopy = original.DeepClone();
            deepCopy.Owner = "Ayşe";
            deepCopy.Cards.Clear(); // Bu sadece deepCopy'yi etkiler

            Console.WriteLine("After Deep Copy Modification:");
            Console.WriteLine("Original: " + original);   // Orijinal kartlar korunur
            Console.WriteLine("Deep:     " + deepCopy);

            Console.WriteLine("\n📝 Summary:");
            Console.WriteLine("Shallow Copy: Copies references - changes affect original");
            Console.WriteLine("Deep Copy: Creates new instances - changes are isolated");
        }
    }
}
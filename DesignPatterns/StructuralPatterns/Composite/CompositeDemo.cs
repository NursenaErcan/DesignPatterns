namespace DesignPatterns.StructuralPatterns.Composite
{
    // Senaryo: E-Wallet içinde farklı hesap türleri olabilir: 
    // Standart Hesap (Leaf) ve Alt Hesapları olan Ana Hesap (Composite).
    // Ödemeleri veya bakiye sorgularını tüm yapı üzerinde aynı şekilde çağırabiliriz.

    //component
    public abstract class WalletComponent
    {
        public string Name { get; set; }
        public abstract decimal GetBalance();
        public virtual void Add(WalletComponent component) { }
        public virtual void Remove(WalletComponent component) { }
    }
    //leaf
    public class LeafWallet : WalletComponent
    {
        public decimal Balance { get; set; }

        public override decimal GetBalance()
        {
            return Balance;
        }
    }
    // Composite: Alt hesapları olan ana hesap
    public class CompositeWallet : WalletComponent
    {
        private List<WalletComponent> _children = new List<WalletComponent>();

        public override decimal GetBalance()
        {
            decimal total = 0;
            foreach (var child in _children)
            {
                total += child.GetBalance();
            }
            return total;
        }

        public override void Add(WalletComponent component)
        {
            _children.Add(component);
        }

        public override void Remove(WalletComponent component)
        {
            _children.Remove(component);
        }
    }

    public class CompositeDemo
    {
        public static void Run()
         {
        // Leaf hesaplar
        LeafWallet wallet1 = new LeafWallet { Name = "Nursena Wallet", Balance = 500 };
        LeafWallet wallet2 = new LeafWallet { Name = "Ercan Wallet", Balance = 300 };

        // Composite hesap
        CompositeWallet mainWallet = new CompositeWallet { Name = "Main Wallet" };
        mainWallet.Add(wallet1);
        mainWallet.Add(wallet2);

        Console.WriteLine($"Total Balance in {mainWallet.Name}: {mainWallet.GetBalance()}");
    }
}

}
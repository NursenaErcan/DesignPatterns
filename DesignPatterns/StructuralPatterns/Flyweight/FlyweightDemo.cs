//Bir uygulamada çok sayıda E-Wallet kartı var ama her kartın türü (Visa, Mastercard) ortak.
//Kart türlerini paylaşarak bellekten tasarruf edeceğiz.
namespace DesignPatterns.StructuralPatterns.Flyweight
{
    // Flyweight: Kart türü
    public interface ICardType
    {
        void Display(string cardNumber);
    }
    // ConcreteFlyweight: Paylaşılan kart türü
    public class CardType : ICardType
    {
        private string _type;

        public CardType(string type)
        {
            _type = type;
        }

        public void Display(string cardNumber)
        {
            Console.WriteLine($"Card Type: {_type}, Number: {cardNumber}");
        }
    }
    //Flyweight Factory
    public class CardFactory
    {
        private Dictionary<string, ICardType> _cards = new Dictionary<string, ICardType>();

        public ICardType GetCardType(string type)
        {
            if (!_cards.ContainsKey(type))
            {
                _cards[type] = new CardType(type);
            }
            return _cards[type];
        }
    }

    // Client: E-Wallet kartı
    public class EWallet
    {
        private List<(ICardType, string)> _cards = new List<(ICardType, string)>();
        private CardFactory _factory;

        public EWallet(CardFactory factory)
        {
            _factory = factory;
        }

        public void AddCard(string type, string number)
        {
            ICardType cardType = _factory.GetCardType(type);
            _cards.Add((cardType, number));
        }

        public void ShowCards()
        {
            foreach (var (cardType, number) in _cards)
            {
                cardType.Display(number);
            }
        }
    }

    class FlyweightDemo
    {
        public static void Run()
        {
            CardFactory factory = new CardFactory();
            EWallet wallet = new EWallet(factory);

            wallet.AddCard("Visa", "4111 1111 1111 1111");
            wallet.AddCard("Mastercard", "5500 0000 0000 0004");
            wallet.AddCard("Visa", "4222 2222 2222 2222");
            wallet.AddCard("Mastercard", "5600 0000 0000 0008");

            wallet.ShowCards();
        }
    }


}

//E-Wallet içinde birden fazla kart var ve bu kartlar üzerinde Iterator ile dolaşacağız. 
namespace DesignPatterns.BehavioralPatterns.Iterator
{
    // Card sınıfı
    public class Card
    {
        public string CardType { get; set; }
        public string Number { get; set; }

        public Card(string cardType, string number)
        {
            CardType = cardType;
            Number = number;
        }

        public override string ToString()
        {
            return $"{CardType} - {Number}";
        }
    }
    // Iterator arayüzü
    public interface ICardIterator
    {
        bool HasNext();
        Card Next();
    }

    // Concrete Iterator
    public class CardIterator : ICardIterator
    {
        private List<Card> _cards;
        private int _position = 0;

        public CardIterator(List<Card> cards)
        {
            _cards = cards;
        }

        public bool HasNext()
        {
            return _position < _cards.Count;
        }

        public Card Next()
        {
            return _cards[_position++];
        }
    }
    // Aggregate arayüzü
    public interface ICardCollection
    {
        ICardIterator CreateIterator();
    }

    // Concrete Aggregate
    public class CardCollection : ICardCollection
    {
        private List<Card> _cards = new List<Card>();

        public void AddCard(Card card)
        {
            _cards.Add(card);
        }

        public ICardIterator CreateIterator()
        {
            return new CardIterator(_cards);
        }
    }

class IteratorDemo
    {
        public static void Run()
        {
             CardCollection walletCards = new CardCollection();
        walletCards.AddCard(new Card("Visa", "****1234"));
        walletCards.AddCard(new Card("Mastercard", "****5678"));
        walletCards.AddCard(new Card("Amex", "****9876"));

        ICardIterator iterator = walletCards.CreateIterator();

        Console.WriteLine("E-Wallet Cards:");
        while (iterator.HasNext())
        {
            Console.WriteLine(iterator.Next());
        }
        }
    }
}
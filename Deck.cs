using System;
using System.Collections.Generic;
using System.Text;

namespace balatro
{
   public class Deck
    {

        private List<Card> CardDeck = new List<Card>();

        public IReadOnlyList<Card> Cards => CardDeck;

        public Deck()
        {
            ResetAndShuffle();
        }
         public void ResetAndShuffle()
        {
            CardDeck.Clear();

            foreach (Suit suit in Enum.GetValues(typeof(Suit)))
            {
                foreach (Rank rank in Enum.GetValues(typeof(Rank)))
                {
                    CardDeck.Add(new Card(rank, suit));
                }
            }
            Shuffle();
        }

        public void Shuffle()
        {
            Random random = new Random();
            CardDeck = CardDeck.OrderBy(kaart => random.Next()).ToList();
        }
        public Card? DrawCard()
        {
            if (CardDeck.Count == 0)
            {
                return null;
            }

            Card card = CardDeck[0];
            CardDeck.RemoveAt(0);
            return card;
        }
    }
}


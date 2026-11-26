
    using balatro;

        class Program
    {
        static void Main()
        {
            Deck deck = new Deck();
            deck.ResetAndShuffle();

            List<Card> hand = deck.Cards.Take(8).ToList();

            foreach (Card kaart in hand)
            {
                Console.WriteLine(kaart.Rank + " of " + kaart.Suit);
            }
        }
    }



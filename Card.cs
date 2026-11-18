using System;
using System.Collections.Generic;
using System.Text;

namespace balatro
{
    class Card
    {
        string number;
        Suit suit;

        public Card(string number, Suit suit)
        {
            this.number = number;
            this.suit = suit;

            this.suit = Suit.DIAMONDS;
        }
        public int PrintMe()
        {
            Console.WriteLine(this.suit + this.number);
            return 1;
        }
    }
}

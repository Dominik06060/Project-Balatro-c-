using System;
using System.Collections.Generic;
using System.Text;

       public enum Suit {DIAMONDS, HEARTS, SPADES, CLUBS}
        
        public enum Rank { two = 2, three, four, five, six, seven, eight, nine, ten, Jack, Queen, King, Ace}
public class Card
{
    public Rank Rank { get; }
    public Suit Suit { get; }

    public Card(Rank rank, Suit suit)
    {
        Rank = rank;
        Suit = suit;
    }
}
   

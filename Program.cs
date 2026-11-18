namespace balatro
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Console.WriteLine("hoi klas 2");

            int cookies = 5;
            float test = 4.0f;

           Card mijnkaart = new Card("king", Suit.HEARTS);
            mijnkaart.PrintMe();
        }
    }
}

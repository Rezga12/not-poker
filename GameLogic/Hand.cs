namespace GameLogic
{
    public class Hand
    {
        public Table Table { get; }
        public PokerGame PokerGameType { get; }

        public Hand(Table table, PokerGame pokerGameType)
        {
            Table = table;
            PokerGameType = pokerGameType;
        }

        public void Run()
        {
            
        }
    }
}
namespace GameLogic.Table
{
    public class TournamentTable : TableBase
    {
        public TournamentTable(int id, string name, PokerGame gameType, int maxSeats) : base(id, name, gameType, maxSeats)
        {
            
        }

        public override void RunIfPossible()
        {
            throw new System.NotImplementedException();
        }
    }
}
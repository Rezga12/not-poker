namespace GameLogic
{
    public class StartGameTimer : GameTimer
    {
        private const int TimerDurationInMs = 5000;

        public override void TimeOutExecutor()
        {
            Table.CheckStartGame();
        }

        public StartGameTimer(Table table) : base(table)
        {
            BasicTimer.Interval = TimerDurationInMs;
        }
    }
}
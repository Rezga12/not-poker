using System;
using GameLogic.Timers;

namespace GameLogic
{
    public class StartGameTimer : TableTimer
    {
        private const int TimerDurationInMs = 10000;

        public override void TimeOutExecutor()
        {    
            IsActive = false;
            BasicTimer.Stop();
            Table.RunIfPossible();
        }

        public StartGameTimer(CashTable table) : base(table)
        {
            BasicTimer.Interval = TimerDurationInMs;
        }
    }
}
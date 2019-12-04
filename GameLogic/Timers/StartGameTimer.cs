using System;
using GameLogic.Timers;

namespace GameLogic
{
    public class StartGameTimer : TableTimer
    {
        private const int TimerDurationInMs = 5000;

        public override void TimeOutExecutor()
        {    
            Table.RunIfPossible();
        }

        public StartGameTimer(CashTable table) : base(table)
        {
            BasicTimer.Interval = TimerDurationInMs;
        }
    }
}
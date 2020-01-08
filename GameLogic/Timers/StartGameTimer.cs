using System;
using GameLogic.Timers;

namespace GameLogic
{
    public class StartGameTimer : TableTimer
    {
        public const int StartTableTimerDuration = 3000;
        public const int StartHandTimerDuration = 6000;

        public override void TimeOutExecutor()
        {    
            IsActive = false;
            BasicTimer.Stop();
            Table.RunIfPossible();
        }

        public StartGameTimer(CashTable table) : base(table)
        {
            BasicTimer.Interval = StartTableTimerDuration;
        }
    }
}
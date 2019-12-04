using System;
using System.Timers;

namespace GameLogic
{
    public abstract class GameTimer
    {
        public DateTime StartDate { get; set; }
        public int TimerDuration { get; set; }
        public bool IsActive { get; set; }
        public Table Table { get; set; }
        public Timer BasicTimer { get; set; }

        public virtual void TimeOutExecutor()
        {
            IsActive = false;
        }

        public GameTimer(Table table)
        {
            BasicTimer = new Timer();
            BasicTimer.Elapsed += (object o, ElapsedEventArgs e) => { TimeOutExecutor(); };
            BasicTimer.AutoReset = false;
            IsActive = true;
            Table = table;
        }

        public void Start()
        {
            BasicTimer.Start();
        }

        
    }
}
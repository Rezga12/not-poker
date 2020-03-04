using System;
using System.Timers;
using GameLogic.Table;

namespace GameLogic.Timers
{ 
    public abstract class TableTimer
    {
        public bool IsActive { get; set; }
        
        public TableBase Table { get; }
        
        public Timer BasicTimer { get; }
        
        public virtual void TimeOutExecutor()
        {
            IsActive = false;
        }

        public TableTimer(TableBase table)
        {
            BasicTimer = new Timer();
            BasicTimer.Elapsed += (object o, ElapsedEventArgs e) => { TimeOutExecutor(); };
            BasicTimer.AutoReset = false;
            IsActive = false;
            Table = table;
        }

        public void Start(int interval)
        {
            Stop();
            if (!IsActive)
            {
                BasicTimer.Interval = interval;
                BasicTimer.Start();
                IsActive = true;
            }
        }

        public void Stop()
        {
            IsActive = false;
            BasicTimer.Stop();
        }
    }
}
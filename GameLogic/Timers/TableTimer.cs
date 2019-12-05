using System;
using System.Timers;

namespace GameLogic.Timers
{ 
    public abstract class TableTimer
    {   
        public DateTime StartDate { get; set; }
        
        public int TimerDuration { get; set; }
        
        public bool IsActive { get; set; }
        
        public CashTable Table { get; }
        
        public Timer BasicTimer { get; }
        
        public virtual void TimeOutExecutor()
        {
            IsActive = false;
        }

        public TableTimer(CashTable table)
        {
            BasicTimer = new Timer();
            BasicTimer.Elapsed += (object o, ElapsedEventArgs e) => { TimeOutExecutor(); };
            BasicTimer.AutoReset = false;
            IsActive = false;
            Table = table;
        }

        public void Start()
        {
            if (!IsActive)
            {
                BasicTimer.Start();
                IsActive = true;
            }
        }
    }
}
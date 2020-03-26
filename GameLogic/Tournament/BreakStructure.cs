using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Timers;

namespace GameLogic.Tournament
{
    public class BreakStructure
    {
        public delegate void VoidMethod();
        public event VoidMethod BreakStartedEvent;
        public event VoidMethod BreakFinishedEvent;
        
        public Queue<Break> Breaks { get; set; }
        public bool Break { get; set; }
        private Timer _breakFinishedTimer;
        private Timer _breakStartedTimer;
        private Break _currentBreak;
        private Stopwatch _stopwatch;

        public BreakStructure(List<Break> breakList)
        {
            Breaks = new Queue<Break>(breakList);

            _breakFinishedTimer = new Timer()
            {
                AutoReset = false
            };
            _breakStartedTimer = new Timer()
            {
                AutoReset = false
            };

            _breakFinishedTimer.Elapsed += (sender, args) => BreakFinished();
            _breakStartedTimer.Elapsed += (sender, args) => BreakStarted();
            
            _stopwatch = new Stopwatch();
        }

        public bool StartCountdownToNextBreak()
        {
            Break = false;
            
            if (Breaks.Count == 0)
            {
                return false;
            }

            _currentBreak = Breaks.Dequeue();

            _breakStartedTimer.Interval = _currentBreak.StartIntervalMs;
            _breakStartedTimer.Start();

            return true;
        }

        private void BreakStarted()
        {
            Break = true;
            _breakFinishedTimer.Interval = _currentBreak.DurationMs;
            _breakFinishedTimer.Start();
            _stopwatch.Start();

            BreakStartedEvent?.Invoke();
        }

        private void BreakFinished()
        {
            _stopwatch.Reset();
            StartCountdownToNextBreak();
            BreakFinishedEvent?.Invoke();
        }

        public long GetRemainingTime()
        {
            if (!Break)
            {
                // TODO should be extended in later relases
                return 0;
            }

            return _currentBreak.DurationMs - _stopwatch.ElapsedMilliseconds;
        }
    }
}
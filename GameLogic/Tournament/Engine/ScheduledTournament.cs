

using System;
using System.Diagnostics;
using System.Timers;
using GameLogic.Tournament.Enums;

namespace GameLogic.Tournament.Engine
{
    public class ScheduledTournament : BaseTournament
    {
        private Timer _timer;
        private Stopwatch _stopwatch;
        private Timer _unregistrationCancelTimer;

        public long TimeLeft => TournamentConfig.StartsIn - _stopwatch.ElapsedMilliseconds; 
        
        public ScheduledTournament(long id, PokerGame pokerGame, string configFile) : base(id, pokerGame, configFile)
        {
            TournamentStartType = TournamentStartType.Scheduled;
            
            _timer = new Timer()
            {
                AutoReset = false,
                Interval = TournamentConfig.StartsIn,
            };
            _timer.Elapsed += (sender, args) => PrepareTournament();
            
            _unregistrationCancelTimer = new Timer()
            {
                AutoReset = false,
                Interval = TournamentConfig.StartsIn - TournamentConfig.UnregistrationLimit,
            };
            _unregistrationCancelTimer.Elapsed += (sender, args) => UnregistrationTimePassed();
            
            _stopwatch = new Stopwatch();
        }

        public override void Start()
        {
            _timer.Start();
            _stopwatch.Start();
            _unregistrationCancelTimer.Start();
        }

        public override long GetTimeLeft()
        {
            return TimeLeft;
        }

        private void PrepareTournament()
        {
            if (RegisteredPlayers.Count < TournamentConfig.MinPlayers)
            {
                State = TournamentState.Canceled;
                UnregisterAvailable = true;
                RegistrationAvailable = false;
                _stopwatch.Reset();

                var playerIdList = RegisteredPlayers.Keys;

                foreach (var playerId in playerIdList)
                {
                    Console.WriteLine("unregistration: " + UnregisterPlayer(playerId));
                }
                
                return;
            }
            
            // Everything Ok
            State = TournamentState.Seating;
            InitTimer.Start();
            TournamentInfoUpdate();
            
        }

        private void UnregistrationTimePassed()
        {
            Console.WriteLine("unregistrer time passed");
            UnregisterAvailable = false;
            TournamentInfoUpdate();
        }
    }
}
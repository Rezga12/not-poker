using System;
using System.Collections.Generic;
using System.Timers;
using GameLogic.Achievement.Interfaces;
using GameLogic.Enums;

namespace GameLogic.Table
{
    public abstract class TableBase : ISubject
    {
        protected int _minBigBlindsToSit = 0;
        protected int _maxBigBlindsToSit = 0;
        
        public int MinBuyIn => GetStakes().SmallBlind * _minBigBlindsToSit;
        public int MaxBuyIn => GetStakes().BigBlind * _maxBigBlindsToSit;
        
        public Seat[] Seats { get; set; }

        public delegate void TurnEventHandler (PlayerOnTable playerOnTable);
        public delegate void ApplyOnActivePlayer(PlayerOnTable playerOnTable);
        public delegate void ApplyOnStandUpPlayer(PlayerOnTable playerOnTable,int tableId, bool isTournament = false);

        public delegate void NextRoundHandler();

        public event TurnEventHandler PlayTurnEventHandler;
        public event NextRoundHandler TableUpdateEvent;
        public event ApplyOnStandUpPlayer StandFromSeatEvent;

        public int Id { get; }
        public void AddObserver(IObserver observer)
        {
            _observers.Add(observer);
        }

        public void RemoveObserver(int id)
        {
            throw new NotImplementedException();
        }

        public TableState TableState { get; set; }

        public int TimeToAct { get; set; } = 15000;
        
        public string Name { get; }

        public PokerGame PokerGame { get; }

        public int NumPlayers { get; set; }

        public Timer MainTimer { get; }

        public Hand CurrentHand { get; set; }

        public Seat DealerSeat { get; set; }

        public bool HasAntes { get; set; }

        public int MaxStack { get; set; }
        public int MinStack { get; set; }

        private List<IObserver> _observers;

        protected TableBase(int id, string name, PokerGame gameType, int maxSeats)
        {
            Id = id;
            Name = name;
            PokerGame = gameType;
            TableState = TableState.WaitingGame;
            
            MainTimer = new Timer()
            {
                Interval = 3000,
                AutoReset = false,
            };

            DealerSeat = null;
            Seats = GetInitializedSeats(maxSeats);

            _observers = new List<IObserver>();
        }
        
        public abstract void RunIfPossible();
        public abstract Stakes GetStakes();
        
        private Seat[] GetInitializedSeats(int maxSeats)
        {
            Seat[] seats = new Seat[maxSeats];

            for (int i = 0; i < seats.Length; i++)
            {
                seats[i] = new Seat(i + 1, this);
                seats[i].PlayerOccupiedSeat += (object o, EventArgs e) => { PlayerOccupiedSeatHandler(); };
            }

            return seats;
        }

        public virtual void PlayerOccupiedSeatHandler()
        {
        }

        public virtual long GetRemainingBreakTime()
        {
            return 0;
        }
        
        protected int GetReadyPlayerCount()
        {
            var count = 0;
            foreach (var seat in Seats)
            {
                if (seat.PlayerOnTable != null)
                {
                    if (seat.PlayerOnTable.State == PlayerOnTableState.WaitingNextHandToStart || seat.PlayerOnTable.State == PlayerOnTableState.Playing)
                    {
                        count++;
                    }
                }
            }

            return count;
        }

        public void StartGameTimer()
        {
            MainTimer.Start();
        }

        private void BindObserversToHand()
        {
            foreach (var observer in _observers)
            {
                CurrentHand.Observers += observer.OnNotify;
            }
        }
        
        protected void Run()
        {
            MaxStack = 0;
            MinStack = int.MaxValue;
            TableState = TableState.GameInProgress;
            CurrentHand = new Hand(this, PokerGame);
            BindObserversToHand();
            
            CurrentHand.Start();
        }

        protected void SitOutPlayersMap(ApplyOnActivePlayer applyMethod)
        {
            foreach (var seat in Seats)
            {
                if (seat.PlayerOnTable != null)
                {
                    if (seat.PlayerOnTable.State == PlayerOnTableState.SittingOut)
                    {
                        applyMethod(seat.PlayerOnTable);
                    }
                }
            }
        }
        
        public void InvokeTableUpdateHandler()
        {
            TableUpdateEvent?.Invoke();    
        }
        
        // TODO 
        // Tournament Table MAY have different behaviour
        public void InvokeStandFromSeat(PlayerOnTable playerOnTable, int tableId, bool isTournament = false)
        {
            StandFromSeatEvent?.Invoke(playerOnTable, tableId, isTournament);
        }

        public void NotifyPlayerAboutHisTurn(PlayerOnTable playerOnTable)
        {
            playerOnTable.StartTurnTimer();
            PlayTurnEventHandler?.Invoke(playerOnTable);
        }
        
        /*
         * Gets next clockwise seat
         */
        private Seat GetNextSeat(Seat previousSeat)
        {
            var nextSeatNumber = (previousSeat.Number) % Seats.Length;
            return Seats[nextSeatNumber];
        }

        private PlayerOnTable GetFirstReadyPlayer()
        {
            PlayerOnTable result = null;

            foreach (var seat in Seats)
            {
                if (seat.Status == SeatState.IsOccupied && seat.PlayerOnTable.State == PlayerOnTableState.Playing)
                {
                    result = seat.PlayerOnTable;
                    break;
                }
            }

            return result;
        }

        /*
         * Finds First Player by Clockwise Direction
         */
        public PlayerOnTable GetFirstPlayer()
        {
            var nextSeat = Seats[0];
            while (nextSeat.Status != SeatState.IsOccupied)
            {
                nextSeat = GetNextSeat(nextSeat);

                if (nextSeat.Number == 1)
                {
                    break;
                }
            }

            return nextSeat.PlayerOnTable;
        }
        
        /*
         * Finds next occupied seat relative to the parameter seat and gets it's player
         */
        public PlayerOnTable GetNextPlayer(Seat seat)
        {
            var nextSeat = seat;
            var firstSeatNumber = nextSeat.Number;
            do
            {
                nextSeat = GetNextSeat(nextSeat);
                
            } while (nextSeat.Status != SeatState.IsOccupied && nextSeat.Number != firstSeatNumber);

            return nextSeat.PlayerOnTable;
        }
        
        /*
         * Finds next player who's going to play next hand.
         * Relative to the current seat parameter
         */
        public PlayerOnTable GetNextReadyPlayer(Seat seat)
        {
            var nextSeat = seat;
            var firstPlayerSeatNumber = nextSeat.Number;

            do
            {
                nextSeat = GetNextPlayer(nextSeat).Seat;
                
                if (firstPlayerSeatNumber == nextSeat.Number)
                {
                    return null;
                }
                
            } while (nextSeat.PlayerOnTable.State != PlayerOnTableState.Playing);

            return nextSeat.PlayerOnTable;
        }

        public Seat GetPlayerSeatById(int playerId)
        {
            var nextPlayer = GetFirstPlayer();
            Seat result = null;
            if (nextPlayer != null)
            {
                var firstPlayerSeatNumber = nextPlayer.Seat.Number;

                do
                {
                    if (nextPlayer.Player.Id == playerId)
                    {
                        result = nextPlayer.Seat;
                        break;
                    }
                    nextPlayer = GetNextPlayer(nextPlayer.Seat);
                } while (nextPlayer.Seat.Number != firstPlayerSeatNumber);
                
            }

            return result;
        }
        
        public void ActivePlayersMap(ApplyOnActivePlayer applyMethod)
        {
            var player = GetFirstReadyPlayer();
            var playerId = player.Player.Id;

            do
            {
                applyMethod(player);
                player = GetNextReadyPlayer(player.Seat);
            } while (playerId != player.Player.Id);
        }

        public virtual long GetReBuyTime()
        {
            return 0;
        }
    }
}
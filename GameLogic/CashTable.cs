using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using GameLogic.Enums;

namespace GameLogic
{
    public class CashTable
    { 
        private Timer PlayerActionTimer;

        private int minBigBlindsToSit;
        private int maxBigBlindsToSit;
        
        public delegate void TurnEventHandler (PlayerOnTable playerOnTable);
        public delegate void ApplyOnActivePlayer(PlayerOnTable playerOnTable);

        public delegate void NextRoundHandler();

        public event TurnEventHandler PlayTurnEventHandler;
        public event EventHandler GameInitializedEvent;
        public event EventHandler CardsDealtEvent;

        public event NextRoundHandler NextRoundEvent;
        public event ApplyOnActivePlayer ZeroChipsEvent;

        public event ApplyOnActivePlayer StandFromSeatEvent;

        public int Id { get; }
        
        public TableState TableState { get; private set; }

        public int TimeToAct { get; set; }
        
        public string Name { get; }

        public PokerGame PokerGame { get; }

        public Seat[] Seats { get; }

        public int MaxSeats => Seats.Length;

        public int MinBuyIn => PokerGame.Stakes.BigBlind * minBigBlindsToSit;

        public int MaxBuyIn => PokerGame.Stakes.BigBlind * maxBigBlindsToSit;

        public bool IsFull => GetPlayerCount() == MaxSeats;

        public bool IsEmpty => GetPlayerCount() == 0;

        public int NumPlayers { get; set; }

        public StartGameTimer MainTimer { get; }

        public Hand CurrentHand { get; private set; }

        public Seat DealerSeat { get; set; }

        public CashTable(int id, string name, PokerGame gameType, int maxSeats, int minBigBlindsToSit, int maxBigBlindsToSit)
        {
            Id = id;
            Name = name;
            PokerGame = gameType;
            Seats = GetInitializedSeats(maxSeats);
            TimeToAct = 15000;

            this.minBigBlindsToSit = minBigBlindsToSit;
            this.maxBigBlindsToSit = maxBigBlindsToSit;

            TableState = TableState.WaitingGame;
            MainTimer = new StartGameTimer(this);
            TableState = TableState.WaitingGame;
            PlayerActionTimer = new Timer
            {
                Interval = TimeToAct,
                AutoReset = false,
            };
            
            // TODO call default action
            PlayerActionTimer.Elapsed += (obj, e) => {  };

            DealerSeat = null;
        }

        private Seat[] GetInitializedSeats(int maxSeats)
        {
            Seat[] seats = new Seat[maxSeats];

            for (int i = 0; i < seats.Length; i++)
            {
                seats[i] = new Seat(i + 1, this);
                seats[i].PlayerOccupiedSeat += (object o, EventArgs e) => { StartGameTimer(); };
            }

            return seats;
        }

        private int GetPlayerCount()
        {
            return Seats?.Count(seat => seat.Status == SeatState.IsOccupied) ?? 0;
        }
        
        private int GetReadyPlayerCount()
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
                    //Console.WriteLine(count);
                }
            }

            return count;
        }

        public void StartGameTimer()
        {
            //Console.WriteLine(" Game Timer Started!");
            MainTimer.Start(GameLogic.StartGameTimer.StartTableTimerDuration);
        }

        public void StartHandTimer()
        {
            MainTimer.Start(GameLogic.StartGameTimer.StartHandTimerDuration);
        }
        
        public void StopHandTimer()
        {
            MainTimer.Stop();
        }

        public void RunIfPossible()
        {
            Console.WriteLine("Run IF Possible");
            CurrentHand?.Finish();
            CurrentHand = null;
            SitOutPlayersMap((playerOnTable) =>
            {
                if (playerOnTable.LeaveTableNextHand)
                {
                    var seat = playerOnTable.Seat;
                    seat.EmptySeat();
                    Console.WriteLine("leaving table for this user");
                    StandFromSeatEvent?.Invoke(playerOnTable);
                    return;
                }
                
                if (playerOnTable.ChipAmount == 0)
                {
                    //Console.WriteLine(123);
                    var seat = playerOnTable.Seat;
                    seat.EmptySeat();
                    //seat.ReserveSeat(playerOnTable.Player);
                    //NotifyPlayerAboutReservation(playerOnTable);
                    StandFromSeatEvent?.Invoke(playerOnTable);
                    
                }
                else
                {
                    // playerOnTable.State = PlayerOnTableState.WaitingNextHandToStart;
                    var seat = playerOnTable.Seat;
                    seat.EmptySeat();
                    //seat.ReserveSeat(playerOnTable.Player);
                    //NotifyPlayerAboutReservation(playerOnTable);
                    StandFromSeatEvent?.Invoke(playerOnTable);
                }
            });

            
            if (AvailableToStart())
            {
                Console.WriteLine("Available");
                Run();
            }
            else
            {
                Console.WriteLine("Not available");
                TableState = TableState.WaitingGame;
                InvokeTableUpdateHandler();
                
            }
        }
        
        // TODO
        private void Run()
        {
            TableState = TableState.GameInProgress;
            CurrentHand = new Hand(this, PokerGame);
            CurrentHand.HandFinishedTimer.Elapsed += (sender, args) =>
            {
                CurrentHand.Finish();
                //Task.Run(() =>)
            };
            
            CurrentHand.Start();
        }

        private bool AvailableToStart()
        {    
            return GetReadyPlayerCount() > 1;
        }
        
        /*
         * Gets next clockwise seat
         */
        public Seat GetNextSeat(Seat previousSeat)
        {
            var nextSeatNumber = (previousSeat.Number) % Seats.Length;
            return Seats[nextSeatNumber];
        }

        public PlayerOnTable GetFirstReadyPlayer()
        {
            return GetNextReadyPlayer(GetFirstPlayer().Seat);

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
        public PlayerOnTable GetNextActivePlayer(Seat seat)
        {
            var nextPlayer = GetNextPlayer(seat);
            while (nextPlayer.State != PlayerOnTableState.Playing && nextPlayer.State != PlayerOnTableState.WaitingNextHandToStart)
            {
                nextPlayer = GetNextPlayer(seat);
            }

            return nextPlayer;
        }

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

        public void InvokeGameInitHandler()
        {
            GameInitializedEvent?.Invoke(this,new EventArgs());
        }

        public void InvokeTableUpdateHandler()
        {
            NextRoundEvent?.Invoke();    
        }
        
        public void InvokeCardsDealtHandler()
        {
            CardsDealtEvent?.Invoke(this, new EventArgs());
        }

        public void NotifyPlayerAboutHisTurn(PlayerOnTable playerOnTable)
        {
            playerOnTable.StartTurnTimer();
            PlayTurnEventHandler?.Invoke(playerOnTable);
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

        public void SitOutPlayersMap(ApplyOnActivePlayer applyMethod)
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

        public void NotifyPlayerAboutReservation(PlayerOnTable nextPlayer)
        {
            ZeroChipsEvent?.Invoke(nextPlayer);
        }
    }
}

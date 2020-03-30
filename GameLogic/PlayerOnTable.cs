using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Timers;
using GameLogic.Enums;

namespace GameLogic
{
    public class PlayerOnTable : IEqualityComparer<PlayerOnTable>
    {
        private event EventHandler PlayerTurnEventHandler;
        
        public string ConnectionId { get; set; }
        
        public Player Player { get; }

        public Seat Seat { get; set; }

        public int ChipAmount { get; set; }

        public int CurrentHandTotalBetAmount { get; set; }

        public int CurrentRoundBetAmount { get; set; }

        public List<Card> HoleCards { get; }

        public PlayerOnTableState State { get; set; }

        public PlayerGameState GameState { get; set; }

        public Combination Combination { get; set; }

        public bool HasActedThisRound { get; set; }

        private int _turnStartTime;
        private Stopwatch _stopwatch;

        public bool Disconnected { get; set; }

        public bool IsWinner { get; set; }

        private readonly Timer _turnTimer;

        public delegate void PlayTurn();

        public PlayTurn DefaultPlay;

        public bool CardsClosed { get; set; }

        public bool SitOutNextHand { get; set; }

        public bool SitOutNextBB { get; set; }
        
        public bool AwayFromKeyboard { get; set; }

        public bool LeaveTableNextHand { get; set; }

        public int StartingStack { get; set; }

        public bool AddOnPossible { get; set; }
        public bool ReEntryPossible { get; set; }

        public PlayerOnTable(Player player, int chipAmount, Seat seat = null)
        {
            Player = player;
            ChipAmount = chipAmount;
            Seat = seat;
            State = PlayerOnTableState.None;
            HoleCards = new List<Card>();
            GameState = PlayerGameState.None;
            Combination = Combination.None;

            DefaultPlay = () => { };
            
            _turnTimer = new Timer()
            {
                Interval = Seat?.Table.TimeToAct ?? 1,
                AutoReset = false,
            };

            _stopwatch = new Stopwatch();

            _turnTimer.Elapsed += (sender, args) =>
            {
                Console.WriteLine("Default Play");
                DefaultPlay();
                AwayFromKeyboard = true;
                _stopwatch.Reset();
                Seat.Table.CurrentHand.ContinueGame();
                Seat.Table.InvokeTableUpdateHandler();
            };
        }

        public void ChangeState(PlayerOnTableState state)
        {
            State = state;
        }

        public void PostBlind(int amount)
        {
            Bet(amount);
            HasActedThisRound = false;
            Seat.Table.CurrentHand.LastRaiser = null;
        }

        public void AddSeat(Seat seat)
        {
            Seat = seat;
            _turnTimer.Interval = Seat.Table.TimeToAct;
        }

        public void Bet(int amount)
        {
            AwayFromKeyboard = false;
            if (amount >= ChipAmount)
            {
                amount = ChipAmount;
                GameState = PlayerGameState.Allin;
            }
            
            ChipAmount -= amount;
            CurrentRoundBetAmount += amount;
            CurrentHandTotalBetAmount += amount;

            Seat.Table.CurrentHand.CurrentBetAmount = CurrentRoundBetAmount;
            //Console.WriteLine($"current round bet amount: {CurrentRoundBetAmount}");
            Seat.Table.CurrentHand.MinRaise = amount;

            HasActedThisRound = true;
            Seat.Table.CurrentHand.LastRaiser = this;
            
            Seat.Table.CurrentHand.LastAggressivePlayer = this;
            Seat.Table.CurrentHand.AggressiveActionOccured = true;
        }

        public void Call()
        {
            AwayFromKeyboard = false;
            var amountToCall = Seat.Table.CurrentHand.CurrentBetAmount - CurrentRoundBetAmount;

            if (ChipAmount <= amountToCall)
            {
                GameState = PlayerGameState.Allin;
                amountToCall = ChipAmount;
            }

            ChipAmount -= amountToCall;
            CurrentRoundBetAmount += amountToCall;
            CurrentHandTotalBetAmount += amountToCall;
            
            HasActedThisRound = true;
        }

        public void Check()
        {
            HasActedThisRound = true;
        }

        public void Raise(int amount)
        {
            // Console.WriteLine($"amount to call: {amount} minraise: {MinRaiseAmount()}");
            AwayFromKeyboard = false;
            if (amount >= MinRaiseAmount())
            {
                Seat.Table.CurrentHand.MinRaise = amount + CurrentRoundBetAmount - Seat.Table.CurrentHand.CurrentBetAmount;
                Seat.Table.CurrentHand.LastRaiser = this;
            }
            
            Seat.Table.CurrentHand.CurrentBetAmount = amount + CurrentRoundBetAmount;
            
            if (amount >= ChipAmount)
            {
                amount = ChipAmount;
                GameState = PlayerGameState.Allin;
            }
            
            ChipAmount -= amount;
            CurrentRoundBetAmount += amount;
            CurrentHandTotalBetAmount += amount;

            HasActedThisRound = true;

            Seat.Table.CurrentHand.LastAggressivePlayer = this;
            Seat.Table.CurrentHand.AggressiveActionOccured = true;
        }

        public void Fold()
        {    
            AwayFromKeyboard = false;
            HasActedThisRound = true;
            GameState = PlayerGameState.Folded;
            HoleCards.Clear();
            
            Seat.Table.CurrentHand.RemoveFromAllPots(this);
        }

        public void GetWinningPot(int amount)
        {
            ChipAmount += amount;
        }

        public void SitOut()
        {
            AwayFromKeyboard = false;
            if (State == PlayerOnTableState.Playing)
            {
                SitOutNextHand = true;
            }
            else
            {
                State = PlayerOnTableState.SittingOut;
            }
        }

        public void SitIn()
        {
            AwayFromKeyboard = false;
            State = PlayerOnTableState.WaitingNextHandToStart;
            
            if (Seat.Table.TableState == TableState.WaitingGame)
            {
                Seat.Table.MainTimer.Start();
            }
        }

        public void SitOutNextBigBlind(bool sitOut)
        {
            AwayFromKeyboard = false;
            SitOutNextBB = sitOut;
        }

        public void ReceiveCard(Card card)
        {
            HoleCards.Add(card);
        }

        public List<ActionType> GetActions()
        {
            return Seat.Table.CurrentHand.GetAvailableActions(this);
        }

        public int AmountToCall()
        {
            return Math.Min(ChipAmount, Seat.Table.CurrentHand.GetCallAmount(this));
        }

        public void ResetPlayer()
        {
            GameState = PlayerGameState.None;
        }

        public void PrepareForNextRound()
        {
            HasActedThisRound = false;
            Seat.Table.CurrentHand.ActivePlayers.Add(this);
        }

        public int MinBetAmount()
        {
            return Seat.Table.GetStakes().BigBlind;
        }

        public int MinRaiseAmount()
        {
            return Seat.Table.CurrentHand.CurrentBetAmount - CurrentRoundBetAmount + Seat.Table.CurrentHand.MinRaise;
        }
        
        public bool Equals(PlayerOnTable x, PlayerOnTable y)
        {
            return x?.Player.Id == y?.Player.Id;
        }

        public int GetHashCode(PlayerOnTable obj)
        {
            return obj.Player.Id.GetHashCode();
        }

        public void StartTurnTimer()
        {
            _stopwatch.Start();
            _turnTimer.Start();
        }

        public void StopTurnTimer()
        {
            _stopwatch.Reset();
            _turnTimer.Stop();
        }

        public long GetTimeToAct()
        {
            var result = Seat.Table.TimeToAct - _stopwatch.ElapsedMilliseconds;
            return result < 0 ? 0 : result;
        }

        public void OpenCards()
        {
            CardsClosed = false;
        }
    }
}

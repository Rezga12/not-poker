using System;
using System.Collections.Generic;
using System.Text;
using GameLogic.Enums;

namespace GameLogic
{
    public class PlayerOnTable
    {
        private event EventHandler PlayerTurnEventHandler;
        
        public string ConnectionId { get; set; }
        
        public Player Player { get; }

        public Seat Seat { get; }

        public int ChipAmount { get; private set; }

        public int CurrentHandTotalBetAmount { get; set; }

        public int CurrentRoundBetAmount { get; set; }

        public List<Card> HoleCards { get; }

        public PlayerOnTableState State { get; set; }

        public bool IsAllin { get; set; }

        public PlayerOnTable(Player player, int chipAmount, Seat seat)
        {
            Player = player;
            ChipAmount = chipAmount;
            Seat = seat;
            State = PlayerOnTableState.None;
            HoleCards = new List<Card>();
        }

        public void ChangeState(PlayerOnTableState state)
        {
            State = state;
        }

        public void Bet(int amount)
        {
            ChipAmount -= amount;
            CurrentRoundBetAmount += amount;
            CurrentHandTotalBetAmount += amount;

            Seat.Table.CurrentHand.CurrentBetAmount = amount;
        }

        public void Call()
        {
            var amountToCall = Seat.Table.CurrentHand.CurrentBetAmount - CurrentRoundBetAmount;

            if (ChipAmount <= amountToCall)
            {
                IsAllin = true;
                amountToCall = ChipAmount;
            }

            ChipAmount -= amountToCall;
            CurrentRoundBetAmount += amountToCall;
            CurrentHandTotalBetAmount += amountToCall;
        }

        public void SitOut()
        {
            throw new NotImplementedException();
        }

        public void SitOutNextBigBlind()
        {
            throw new NotImplementedException();
        }

        public void ReceiveCard(Card card)
        {
            HoleCards.Add(card);
        }

        public void WaitForPlayTurn()
        {
            Seat.Table.NotifyPlayerAboutHisTurn(this);
        }

        public List<ActionType> GetActions()
        {
            return Seat.Table.CurrentHand.GetAvailableActions(this);
        }

        public int AmountToCall()
        {
            return Seat.Table.CurrentHand.GetCallAmount(this);
        }

        public void ResetPlayer()
        {
            IsAllin = true;
        }
    }
}

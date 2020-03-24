using System;
using System.Collections.Generic;
using System.Linq;
using GameLogic.Achievement.Enums;
using GameLogic.Enums;
using GameLogic.Table;

namespace GameLogic
{
    public class Hand
    {
        public delegate void NotifyObserver(PlayerOnTable playerOnTable, EventType eventType);
        public event NotifyObserver Observers;
        
        public PlayerOnTable Dealer { get; set; }

        public PlayerOnTable SmallBlindPlayer { get; set; }
        
        public PlayerOnTable BigBlindPlayer { get; set; }

        public PlayerOnTable PlayerToAct { get; set; }

        public TableBase Table { get; }
        
        public PokerGame PokerGame { get; }

        public Random Random { get; set; }
        
        public bool IsEarlyShowdown { get; set; }

        public int CurrentBetAmount { get; set; }

        public List<Pot> Pots { get; set; }

        public int Rake { get; set; }

        public List<PlayerOnTable> ActivePlayers { get; set; }

        public int MinRaise { get; set; }

        public int NumActivePlayers { get; set; }

        public PlayerOnTable LastRaiser { get; set; }
        
        public PlayerOnTable LastAggressivePlayer { get; set; }

        public bool AggressiveActionOccured { get; set; }

        public Hand(TableBase table, PokerGame pokerGame)
        {
            Table = table;
            PokerGame = pokerGame;
            Random = new Random();
            Pots = new List<Pot> {new Pot()};
            ActivePlayers = new List<PlayerOnTable>();
        }

        public void Start()
        {    
            PokerGame.CurrentBettingRound = BettingRound.PreFlop;
            PokerGame.Deck.Reset();
            
            SetActivePlayerStatuses();
            PrepareActivePlayers();
            DefineDealer();

            if (Table.HasAntes)
            {
                PostAntes();
            }
            
            DefineBlinds();
            PostBlinds();

            PokerGame.ShuffleDeck();
            DealHoleCards();
            
            ProceedGameAfterAction();
            
            Table.InvokeTableUpdateHandler();
        }

        private PlayerOnTable GetNextPlayerToOpenCards()
        {
            var nextPlayer = PlayerToAct;
            var firstNumber = nextPlayer.Seat.Number;

            do
            {    
                nextPlayer = Table.GetNextPlayer(nextPlayer.Seat);
                if (nextPlayer.State == PlayerOnTableState.Playing && (nextPlayer.GameState == PlayerGameState.Active || nextPlayer.GameState == PlayerGameState.Allin))
                {
                    return nextPlayer;
                }
            } while (firstNumber != nextPlayer.Seat.Number);

            return null;
        }

        private PlayerOnTable GetNextPlayerToAct(out bool gameFinished)
        {
            var playerToAct = Dealer;
            gameFinished = false;

            if (PokerGame.CurrentBettingRound == BettingRound.PreFlop)
            {
                playerToAct = BigBlindPlayer;
            }

            if (PlayerToAct != null)
            {
                playerToAct = PlayerToAct;
            }

            var firstPlayerId = playerToAct.Player.Id;
            
            do
            {
                playerToAct = Table.GetNextReadyPlayer(playerToAct.Seat);

            } while (playerToAct.Player.Id != firstPlayerId && playerToAct.GameState != PlayerGameState.Active);

            var playersLeft = Table.Seats.Count(seat => seat.PlayerOnTable != null &&
                               seat.PlayerOnTable.State == PlayerOnTableState.Playing &&
                               seat.PlayerOnTable.GameState != PlayerGameState.Folded);
            gameFinished = playersLeft == 1;

            return playerToAct;
        }

        private void SetActivePlayerStatuses()
        {
            var nextPlayer = Table.GetFirstPlayer();
            var firstPlayerId = nextPlayer.Player.Id;

            do
            {
                nextPlayer.Seat.IsDealer = false;
                nextPlayer.HoleCards.Clear();
                nextPlayer.IsWinner = false;
                nextPlayer.CardsClosed = true;

                if (nextPlayer.ChipAmount == 0 || 
                    nextPlayer.Disconnected || 
                    nextPlayer.LeaveTableNextHand ||
                    nextPlayer.AwayFromKeyboard)
                {
                    nextPlayer.State = PlayerOnTableState.SittingOut;
                }

                if (nextPlayer.State == PlayerOnTableState.WaitingNextHandToStart)
                {
                    nextPlayer.State = PlayerOnTableState.Playing;
                }

                if (nextPlayer.State == PlayerOnTableState.Playing)
                {
                    nextPlayer.GameState = PlayerGameState.Active;
                    NumActivePlayers++;
                    nextPlayer.Combination = Combination.None;
                }

                nextPlayer = Table.GetNextPlayer(nextPlayer.Seat);

            } while (firstPlayerId != nextPlayer.Player.Id);
        }

        private void PrepareActivePlayers()
        {
            Table.ActivePlayersMap(playerOnTable =>
            {
                playerOnTable.StartingStack = playerOnTable.ChipAmount;
                playerOnTable.CurrentRoundBetAmount = 0;
                playerOnTable.Seat.Table.MinStack = playerOnTable.Seat.Table.MinStack == 0 ? 
                    playerOnTable.StartingStack : Math.Min(playerOnTable.Seat.Table.MinStack, playerOnTable.StartingStack);
                playerOnTable.Seat.Table.MaxStack = Math.Max(playerOnTable.Seat.Table.MaxStack, playerOnTable.StartingStack);
            });
        }

        public void DefineDealer()
        {
            if (Table.DealerSeat is null)
            {
                ChooseDealerRandomly();
            }
            else
            {
                Dealer = Table.GetNextReadyPlayer(Table.DealerSeat);
                //Console.WriteLine("Dealer: " + Dealer.Player.Nickname);
                Table.DealerSeat = Dealer.Seat;
            }

            Dealer.Seat.IsDealer = true;
        }

        public void DefineBlinds()
        {
            DefineSmallBLind();
            DefineBigBlind();
        }

        private void ChooseDealerRandomly()
        {
            var steps = Random.Next() % Table.Seats.Length;
            var nextPlayer = Table.GetFirstPlayer();
            
            for (var i=0; i<steps; i++)
            {
                nextPlayer = Table.GetNextReadyPlayer(nextPlayer.Seat);
            }

            Dealer = nextPlayer;
            Table.DealerSeat = nextPlayer.Seat;
        }

        private void PostBlinds()
        {
            if (NumActivePlayers == 2)
            {
                var tempPlayer = SmallBlindPlayer;
                SmallBlindPlayer = BigBlindPlayer;
                BigBlindPlayer = tempPlayer;
            }
            
            PostSmallBlind(SmallBlindPlayer);
            PostBigBlind(BigBlindPlayer);

            if (PlayersWithEligibleChipAmountNum() > 1)
            {
                CurrentBetAmount = Table.GetStakes().BigBlind + (Table.HasAntes ? Table.GetStakes().Ante : 0);
            }
            MinRaise = Table.GetStakes().BigBlind;
        }

        public void PostSmallBlind(PlayerOnTable player)
        {
            player.PostBlind(Table.GetStakes().SmallBlind);
        }

        public void PostBigBlind(PlayerOnTable player)
        {
            player.PostBlind(Table.GetStakes().BigBlind);
        }

        public void DefineSmallBLind()
        {
            SmallBlindPlayer = Table.GetNextReadyPlayer(Dealer.Seat);
        }

        public void DefineBigBlind()
        {
            BigBlindPlayer = Table.GetNextPlayer(SmallBlindPlayer.Seat);
            while (BigBlindPlayer.State != PlayerOnTableState.Playing && BigBlindPlayer.State != PlayerOnTableState.WaitingBigBlindToStart)
            {
                if (BigBlindPlayer.State == PlayerOnTableState.WaitingBigBlindToSitOut)
                {
                    BigBlindPlayer.State = PlayerOnTableState.SittingOut;
                }
                
                BigBlindPlayer = Table.GetNextPlayer(BigBlindPlayer.Seat);
            }

            if (BigBlindPlayer.State == PlayerOnTableState.WaitingBigBlindToStart)
            {
                BigBlindPlayer.State = PlayerOnTableState.Playing;
            }
        }

        public void PostAntes()
        {
            Table.ActivePlayersMap(playerOnTable =>
            {
                playerOnTable.PostBlind(Table.GetStakes().Ante);
            });
        }

        public void DealHoleCards()
        {
            for (int i = 0; i < PokerGame.HoleCardCount; i++)
            {
                var playerOnTable = Table.GetNextReadyPlayer(Dealer.Seat);
                var firstPlayerSeatNumber = playerOnTable.Seat.Number;

                do
                {
                    var card = PokerGame.GetNextCard();
                    playerOnTable.ReceiveCard(card);
                    playerOnTable = Table.GetNextReadyPlayer(playerOnTable.Seat);
                    
                } while (firstPlayerSeatNumber != playerOnTable.Seat.Number);
            }
        }

        private void CalculateCombinationsForPlayers()
        {
            Table.ActivePlayersMap((player) =>
            {
                if (player.GameState != PlayerGameState.Folded)
                {
                    var container = new CombinationContainer(PokerGame.WindowCards, player.HoleCards);
                    player.Combination = container.Combination;
                    
                    // TODO notify observers here
                    Observers?.Invoke(player, EventType.CombinationChanged);
                }
            });
        }

        public void ContinueGame()
        {
            Console.WriteLine("Continue Game!");
            if (PokerGame.CurrentBettingRound == BettingRound.Showdown)
            {
                Console.WriteLine("Showdown ?");
                PlayerToAct = GetNextPlayerToOpenCards();
                if (!PlayerToAct.CardsClosed)
                {
                    PlayerToAct = null;
                    CashOutWinners();
                    Table.MainTimer.Start();
                }
                else
                {
                    if (PlayerToAct.IsWinner)
                    {
                        PlayerToAct.OpenCards();
                        ContinueGame();
                    }
                    else
                    {
                        Table.NotifyPlayerAboutHisTurn(PlayerToAct);
                    }
                }
            }
            else
            {
                Console.WriteLine("Process Game after action");
                ProceedGameAfterAction();
            }
        }
        
        public void ProceedGameAfterAction()
        {
            Console.WriteLine("Process game after action");
            Table.InvokeTableUpdateHandler();

            if (EarlyShowdown() && PlayersHaveToCallNum() == 0 || IsRoundFinished())
            {
                PrepareForNextRound();
                var allPlayersFolded = AllPlayersFolded();

                if (!allPlayersFolded)
                {
                    PokerGame.DealWindowCards();
                    CalculateCombinationsForPlayers();
                }
                
                Table.InvokeTableUpdateHandler();

                if (EarlyShowdown())
                {
                    var lastAggressivePlayer = LastAggressivePlayer;
                    IsEarlyShowdown = true;
                    while (PokerGame.CurrentBettingRound != BettingRound.Showdown)
                    {
                        PrepareForNextRound();
                        PokerGame.DealWindowCards();
                        CalculateCombinationsForPlayers();
                        Table.InvokeTableUpdateHandler();
                    }

                    LastAggressivePlayer = lastAggressivePlayer;
                }

                if (allPlayersFolded)
                {
                    DetermineWinners();
                    CashOutWinners();
                    Table.MainTimer.Start();
                    return;
                }

                if (PokerGame.CurrentBettingRound == BettingRound.Showdown)
                {
                    DetermineWinners();
                    DetermineFirstCardOpenerPlayer();
                    PlayerToAct.OpenCards();
                    Table.InvokeTableUpdateHandler();
                    ContinueGame();
                    return;
                }
            }
            
            NextPlayerTurn();
        }

        private void DetermineFirstCardOpenerPlayer()
        {
            if (LastAggressivePlayer == null)
            {
                PlayerToAct = Dealer;
                PlayerToAct = GetNextPlayerToOpenCards();
            }
            else
            {
                PlayerToAct = LastAggressivePlayer;
            }
        }

        private bool EarlyShowdown()
        {
            return GetUnfoldedPlayerCount() > 1 && GetActivePlayerCount() <= 1;
        }

        public void NextPlayerTurn()
        {
            PlayerToAct = GetNextPlayerToAct(out var handFinished);
            Table.NotifyPlayerAboutHisTurn(PlayerToAct);
        }

        public void Finish()
        {
            PokerGame.WindowCards.Clear();
            SetActivePlayerStatuses();
        }

        private void DetermineWinners()
        {
            foreach (var pot in Pots)
            {
                DetermineWinnerForPot(pot);
            }
        }

        private void DetermineWinnerForPot(Pot pot)
        {
            var activeContestantPlayers = pot.ContestantPlayers.Where(player => player.GameState != PlayerGameState.Folded).ToList();

            if (pot.TotalAmount == 0)
            {
                return;
            }
            
            if (activeContestantPlayers.Count == 1)
            {
                pot.Winners.Add(activeContestantPlayers.First());
            }
            else
            {
                var maxPlayer = activeContestantPlayers.OrderBy(player => new CombinationContainer(PokerGame.WindowCards, player.HoleCards)).Last();
                pot.Winners = activeContestantPlayers.Where(player =>
                    new CombinationContainer(PokerGame.WindowCards, player.HoleCards) ==
                    new CombinationContainer(PokerGame.WindowCards, maxPlayer.HoleCards)).ToList();

                foreach (var winner in pot.Winners)
                {
                    winner.IsWinner = true;
                }
            }
        }

        private void CashOutWinners()
        {
            foreach (var pot in Pots)
            {
                foreach (var winner in pot.Winners)
                {
                    winner.GetWinningPot(pot.TotalAmount / pot.Winners.Count);
                    winner.IsWinner = true;
                }
                pot.TotalAmount = 0;
            }
        }

        private void PrepareForNextRound()
        {
            if (PokerGame.CurrentBettingRound != BettingRound.Showdown && GetUnfoldedPlayerCount() > 1)
            {
                PokerGame.CurrentBettingRound = PokerGame.CurrentBettingRound.Next();
            }

            if (!AggressiveActionOccured)
            {
                LastAggressivePlayer = null;
            }
            
            AggressiveActionOccured = false;
            PlayerToAct = null;
            LastRaiser = null;
            CurrentBetAmount = 0;
            MinRaise = 0;
            Table.ActivePlayersMap((player) =>
            {
                player.PrepareForNextRound();
            });
            
            PopulatePots();
        }
        
        private void PopulatePots()
        {    
            // Players Who have non-zero bet this round:
            ActivePlayers = Table.Seats.Where(seat => seat.Status == SeatState.IsOccupied && (seat.PlayerOnTable?.CurrentRoundBetAmount ?? 0) > 0)
                .OrderBy(seat => seat.PlayerOnTable.CurrentRoundBetAmount)
                .Select(seat => seat.PlayerOnTable)
                .ToList();

            if (ActivePlayers.Count == 0)
            {
                return;
            }

            if (ActivePlayers.Count == 1)
            {
                ActivePlayers[0].ChipAmount += ActivePlayers[0].CurrentRoundBetAmount;
                ActivePlayers[0].CurrentRoundBetAmount = 0;
                return;
            }
            
            // Return Change To Player With Biggest Bet
            if (ActivePlayers[^1].CurrentRoundBetAmount > ActivePlayers[^2].CurrentRoundBetAmount)
            {
                var change = ActivePlayers[^1].CurrentRoundBetAmount - ActivePlayers[^2].CurrentRoundBetAmount;
                ActivePlayers[^1].CurrentRoundBetAmount -= change;
                ActivePlayers[^1].ChipAmount += change;
            }

            var unfoldedPlayers = ActivePlayers.Where(p => p.GameState != PlayerGameState.Folded).ToList();
            var foldedPlayers = ActivePlayers.Where(p => p.GameState == PlayerGameState.Folded).ToList();
            var allPlayersFolded = unfoldedPlayers.Count == 1;
            
            // While Someone has different bet create new pots
            while (unfoldedPlayers.Count > 0) {
                if (Pots.Last().IsClosed)
                {
                    Pots.Add(new Pot());
                }
                
                var minimalBet = unfoldedPlayers.First().CurrentRoundBetAmount;
                //Console.WriteLine(minimalBet);
                var unRakedTotalAmount = 0;
                Pots.Last().PlayerLimitAmount += minimalBet;
                
                foreach (var playerOnTable in unfoldedPlayers)
                {
                    unRakedTotalAmount += minimalBet;
                    playerOnTable.CurrentRoundBetAmount -= minimalBet;
                    Pots.Last().AddContestantPlayer(playerOnTable);
                    Pots.Last().IsClosed = playerOnTable.GameState == PlayerGameState.Allin;
                }

                foreach (var playerOnTable in foldedPlayers)
                {
                    unRakedTotalAmount += Math.Min(Pots.Last().PlayerLimitAmount, playerOnTable.CurrentRoundBetAmount);
                    playerOnTable.CurrentRoundBetAmount -= Pots.Last().PlayerLimitAmount;
                }

                Pots.Last().TotalAmount += unRakedTotalAmount;
                
                // Rake Logic:
                if (!allPlayersFolded)
                {
                    var rake = GetRake(unRakedTotalAmount);
                    Pots.Last().TotalAmount -= rake;
                    Rake += rake;
                }

                unfoldedPlayers = unfoldedPlayers.Where(player => player.CurrentRoundBetAmount != 0).ToList();
                foldedPlayers = foldedPlayers.Where(player => player.CurrentRoundBetAmount > 0).ToList();
            }
        }
        
        // Get Rake amount taken from the total pot amount specified in this function.
        private int GetRake(int amount)
        {
            if (PokerGame.CurrentBettingRound == BettingRound.PreFlop)
            {
                return 0;
            }
            
            int roundedRake;
            double realRake = amount * Table.GetStakes().RakePercent;

            if ((int)Math.Floor(realRake) % 2 == 0)
            {
                roundedRake = (int)Math.Floor(realRake);
            }
            else
            {
                roundedRake = (int) Math.Ceiling(realRake);
            }

            return roundedRake;

        }

        public List<ActionType> GetAvailableActions(PlayerOnTable playerOnTable)
        {
            var actionList = new List<ActionType>();

            if (PokerGame.CurrentBettingRound != BettingRound.Showdown)
            {
                actionList.Add(ActionType.Fold);

                if (playerOnTable.ChipAmount + playerOnTable.CurrentRoundBetAmount > CurrentBetAmount && 
                    (LastRaiser is null || LastRaiser.Player.Id != playerOnTable.Player.Id))
                {
                    actionList.Add(CurrentBetAmount == 0 ? ActionType.Bet : ActionType.Raise);
                }

                actionList.Add(playerOnTable.CurrentRoundBetAmount == CurrentBetAmount ? ActionType.Check : ActionType.Call);
                
                if (playerOnTable.CurrentRoundBetAmount == CurrentBetAmount)
                {
                    playerOnTable.DefaultPlay = playerOnTable.Check;
                }
                else
                {
                    playerOnTable.DefaultPlay = playerOnTable.Fold;
                }
            }
            else
            {
                actionList.Add(ActionType.Muck);
            }

            return actionList;
        }

        private int GetUnfoldedPlayerCount()
        {
            return Table.Seats.Count(seat =>
            {
                var player = seat.PlayerOnTable;
                return player != null &&
                       player.State == PlayerOnTableState.Playing &&
                       player.GameState != PlayerGameState.Folded;
            });
        }

        private int GetActivePlayerCount()
        {
            return Table.Seats.Count(seat =>
            {
                var player = seat.PlayerOnTable;
                return player != null &&
                       player.State == PlayerOnTableState.Playing &&
                       player.GameState == PlayerGameState.Active;
            });
        }

        private bool AllPlayersFolded()
        {
            var a = GetUnfoldedPlayerCount();
            Console.WriteLine(a);
            return a == 1;
        }

        public void RemoveFromAllPots(PlayerOnTable playerOnTable)
        {
            foreach (var pot in Pots)
            {
                pot.ContestantPlayers.Remove(playerOnTable);
            }
        }

        private int PlayersWithEligibleChipAmountNum()
        {
            return Table.Seats.Count(seat =>
            {
                var player = seat.PlayerOnTable;
                return player != null &&
                       player.State == PlayerOnTableState.Playing &&
                       player.CurrentRoundBetAmount + player.ChipAmount >= Table.GetStakes().BigBlind &&
                       player.GameState == PlayerGameState.Active;
            });
        }

        private int PlayersHaveToCallNum()
        {
            return Table.Seats.Count(seat =>
            {
                var player = seat.PlayerOnTable;
                return player != null &&
                       player.State == PlayerOnTableState.Playing &&
                       player.CurrentRoundBetAmount < Table.CurrentHand.CurrentBetAmount &&
                       player.GameState == PlayerGameState.Active;
            });
        }

        public bool IsRoundFinished() 
        {    
            //Console.WriteLine($"Early Showdown: {EarlyShowdown()}");
            
            var playersToActCount = Table.Seats.Count(seat =>
            {
                var player = seat.PlayerOnTable;
                return player != null && 
                       player.State == PlayerOnTableState.Playing &&
                       (player.CurrentRoundBetAmount < Table.CurrentHand.CurrentBetAmount &&
                       player.GameState == PlayerGameState.Active ||
                       !player.HasActedThisRound && player.GameState != PlayerGameState.Allin) && 
                       player.GameState != PlayerGameState.Folded;
            });
            
            //Console.WriteLine("count : " + playersToActCount);

            var unfoldedPlayerCount = GetUnfoldedPlayerCount();
            
            // Console.WriteLine("unfolded player count: " + unfoldedPlayerCount);

            return unfoldedPlayerCount == 1 || playersToActCount == 0;
        }
        

        public int GetCallAmount(PlayerOnTable playerOnTable)
        {
            //Console.WriteLine(Table.CurrentHand.CurrentBetAmount + " + " + playerOnTable.CurrentRoundBetAmount);
            return Table.CurrentHand.CurrentBetAmount -  playerOnTable.CurrentRoundBetAmount;
        }

        public long TimeToAct()
        {
            return PlayerToAct?.GetTimeToAct() ?? 0;
        }

    }
}
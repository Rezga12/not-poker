using System.IO;
using Newtonsoft.Json.Linq;

namespace GameLogic.Tournament.Config
{
    public class TournamentConfigCreator
    {
        private const string IdField = "id";
        private const string NameField = "name";
        private const string StartingChipsField = "startingChips";
        private const string BuyInField = "buyIn";
        private const string RakeAmountField = "rakeAmount";
        private const string MaxPlayerPerTableField = "maxPlayersPerTable";
        private const string TimeBankInMsField = "timeBankInMs";
        private const string AwardStructurePercentageField = "AwardStructurePercentage";
        private const string MaxPlayersField = "maxPlayers";
        
        public static TournamentConfig GetTournamentMethod()
        {
            var myJsonString = File.ReadAllText("C:/Users/BS-Dev/Desktop/poker 4/not-poker/Lobby/tournamentConfig.json");
            var json = JToken.Parse(myJsonString);
            
            var result = new TournamentConfig()
            {
                Id = json[IdField].Value<long>(),
                Name = json[NameField].Value<string>(),
                BuyInAmount = json[BuyInField].Value<int>(),
                MaxPlayers = json[MaxPlayersField].Value<int>(),
                PlayersPerTable = json[MaxPlayerPerTableField].Value<int>(),
                TourneyRakeAmount = json[RakeAmountField].Value<int>(),
            };

            return result;
        }
    }
}
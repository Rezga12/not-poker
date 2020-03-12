using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;

namespace GameLogic.Tournament.Config
{
    public class TournamentConfigCreator
    {
        private const string NameField = "name";
        private const string StartingChipsField = "startingChips";
        private const string BuyInField = "buyIn";
        private const string RakeAmountField = "rakeAmount";
        private const string MaxPlayerPerTableField = "maxPlayersPerTable";
        private const string TimeBankInMsField = "timeBankInMs";
        private const string AwardStructurePercentageField = "AwardStructurePercentage";
        private const string MaxPlayersField = "maxPlayers";
        private const string LevelField = "levels";
        private const string AwardField = "awards";
        
        public static TournamentConfig GetTournamentMethod()
        {
            var myJsonString = File.ReadAllText("C:/Users/BS-Dev/Desktop/poker 4/not-poker/Lobby/tournamentConfig.json");
            var json = JToken.Parse(myJsonString);

            var jsonLevels = json[LevelField].Value<JArray>().Select(e => e.Value<JArray>().ToList()).ToList();
            var jsonAwards = json[AwardField].Value<JArray>().Select(e => e.Value<JArray>()).ToList();
            var levelList = new List<Level>();
            var awardList = new List<Award>();
            for (var i=0;i<jsonLevels.Count;i++)
            {
                var levelModel = jsonLevels[i];
                var level = new Level()
                {
                    Stakes = new Stakes((int)levelModel[0], (int)levelModel[1], 0, (int)levelModel[2]),
                    Number = i+1,
                    LengthMs = (long)levelModel[3],
                };
                levelList.Add(level);
            }

            for (var i=0;i<jsonAwards.Count;i++)
            {
                var jsonModel = jsonAwards[i];
                var award = new Award()
                {
                    Place = i+1,
                    AwardPercentage = (decimal)jsonModel[0],
                };
                
                awardList.Add(award);
            }
            
            var result = new TournamentConfig()
            {
                Name = json[NameField].Value<string>(),
                BuyInAmount = json[BuyInField].Value<int>(),
                MaxPlayers = json[MaxPlayersField].Value<int>(),
                MaxPlayersPerTable = json[MaxPlayerPerTableField].Value<int>(),
                TourneyRakeAmount = json[RakeAmountField].Value<int>(),
                StartingChips = json[StartingChipsField].Value<int>(),
                Levels = levelList,
                Awards = awardList,
            };

            return result;
        }
    }
}
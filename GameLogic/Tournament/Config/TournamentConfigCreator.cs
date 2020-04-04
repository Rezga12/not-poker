using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GameLogic.Tournament.Enums;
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
        private const string AwardField = "awardStructure";
        private const string BreakField = "breaks";
        private const string StartsInField = "startsTimeMs";
        private const string MinPlayersField = "minPlayers";
        private const string StartTypeField = "startType";
        private const string UnregistrationLimitField = "unregistrationLimit";
        private const string PlacesPaidField = "placesPayed";
        private const string LateRegistrationTimeField = "lateRegistrationTime";
        private const string LateRegistrationField = "lateRegistration";
        private const string ReEntryField = "reEntry";
        private const string ReEntryAmountField = "reEntryAmount";
        private const string ReEntryPriceField = "reEntryPrice";

        private const string AddOnField = "addOn";
        private const string AddOnPriceField = "addOnPrice";
        private const string AddOnChipsField = "addOnChips";

        private const string ReBuyField = "reBuy";
        private const string ReBuyPriceField = "reBuyPrice";
        private const string ReBuyAmountField = "reBuyAmount";
        private const string ReBuyTimeField = "reBuyTime";
        
        public static TournamentConfig GetTournamentMethod(string jsonFile)
        {
            var myJsonString = File.ReadAllText(jsonFile);
            var json = JToken.Parse(myJsonString);

            var jsonLevels = json[LevelField].Value<JArray>().Select(e => e.Value<JArray>().ToList()).ToList();
            var jsonAwards = json[AwardField].Value<JArray>();
            var jsonBreaks = json[BreakField].Value<JArray>().Select(e => e.Value<JArray>()).ToList();
            var jsonPlaces = json[PlacesPaidField].Value<JArray>();
            
            var levelList = new List<Level>();
            var numEntriesList = new List<int>();
            var placesPaidList = new List<int>();
            var breakList = new List<Break>();

            var startType = (TournamentStartType)(int)json[StartTypeField];
            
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
                var numPla = (int)jsonAwards[i];
                var placesPaid = (int) jsonPlaces[i];
                
                numEntriesList.Add(numPla);
                placesPaidList.Add(placesPaid);
            }

            for (var i=0;i<jsonBreaks.Count;i++)
            {
                var jsonModel = jsonBreaks[i];
                var _break = new Break()
                {
                    DurationMs = (long)jsonModel[1],
                    StartIntervalMs = (long)jsonModel[0],
                };
                
                breakList.Add(_break);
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
                Breaks = breakList,
                NumEntries = numEntriesList,
                PlacesPaid = placesPaidList,
                ReEntry = json[ReEntryField].Value<bool>(),
                ReBuy = json[ReEntryField].Value<bool>()
            };

            if (startType == TournamentStartType.Scheduled)
            {
                var startsInMs = json[StartsInField];
                var minPlayers = json[MinPlayersField];

                result.StartsIn = (long) startsInMs;
                result.MinPlayers = (int) minPlayers;
                result.UnregistrationLimit = (long) json[UnregistrationLimitField];
            }

            result.LateRegistration = json[LateRegistrationField].Value<bool>();

            if (result.LateRegistration)
            {
                result.LateRegistrationTime = json[LateRegistrationTimeField].Value<long>();
            }

            result.AddOn = json[AddOnField].Value<bool>();
            if (result.AddOn)
            {
                result.AddOnPrice = json[AddOnPriceField].Value<int>();
                result.AddOnChips = json[AddOnChipsField].Value<int>();
            }

            if (result.ReEntry)
            {
                result.ReEntryAmount = json[ReEntryAmountField].Value<int>();
                result.ReEntryPrice = json[ReEntryAmountField].Value<int>();
            }

            if (result.ReBuy)
            {
                result.ReBuyAmount = json[ReBuyAmountField].Value<int>();
                result.ReBuyPrice = json[ReBuyPriceField].Value<int>();
                result.ReBuyTime = json[ReBuyTimeField].Value<int>();
            }

            return result;
        }

        public static List<double> PrizePoolDistribution(int maxPlayers, int placesPaid)
        {
            if (placesPaid > maxPlayers)
            {
                return new List<double>();
            }
            
            var result = new List<double>();
            double gap = 1.5 / maxPlayers;
            double x = gap / 2;
            double sum = 0;

            for (int i=0;i<placesPaid;i++)
            {
                var f = F(x);
                sum += f;
                result.Add(f);
                x += gap;
            }

            return result.Select(item => item / sum).ToList();

        }

        private static double F(double x)
        {
            return 2 / (x + 0.5) - 1;
        }
    }
}
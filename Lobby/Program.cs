using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Lobby.Communication;
using Lobby.Managers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Lobby
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var webHost = CreateHostBuilder(args).Build();
            
            //create worker thread
            var backgroundWorker = new Thread(UpdateLobbyHandler)
            {
                IsBackground = true
            };
            
            backgroundWorker.Start();
            webHost.Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder => { webBuilder.UseStartup<Startup>(); });

        private static void UpdateLobbyHandler()
        {
            while (true)
            {
                var tournamentList = GameManager.TournamentManager.GetTournamentList();
                Parallel.ForEach(tournamentList, (tournament) =>
                {
                    var tournamentMap = GameManager.CommunicationManager.ConnectedPlayersByTournament[tournament.Id];
                    Parallel.ForEach(tournamentMap.Keys, (key) =>
                    {
                        GameManager.HubContext.Clients.Client(key).SendAsync("TournamentInfoUpdate",
                            ResponseGenerator.GetTournamentInfo(tournament, tournamentMap[key]));
                    });
                });

                Thread.Sleep(TimeSpan.FromSeconds(2));
            }
        }
        
        
    }
}
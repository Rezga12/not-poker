using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace GameLogic
{
    public static class GameManager
    {
        public static TableManager TableManager { get; }

        public static PlayerManager PlayerManager { get; }

        static GameManager()
        {
            TableManager = new TableManager();
            PlayerManager = new PlayerManager();
        }

        public static void Run()
        {
            foreach (var table in TableManager.Tables.Values)
            {
                table.Run();
            }
        }
    }
}

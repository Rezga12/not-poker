using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace GameLogic
{
    public static class GameManager
    {
        public static TableManager TableManager { get; set; }

        public static void Init()
        {
            TableManager = new TableManager();
            Console.WriteLine("init successful");

            Table table = new Table("Minnesota II", new NoLimitTexasHoldem(new Stakes(5, 10), false, false), 6, 40, 100);
            TableManager.AddTable(table);
        }
    }
}

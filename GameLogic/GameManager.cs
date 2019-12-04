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
        
        public static CommunicationManager CommunicationManager { get; }

        static GameManager()
        {
            TableManager = new TableManager();
            PlayerManager = new PlayerManager();
            CommunicationManager = new CommunicationManager();
        }

        
    }
}

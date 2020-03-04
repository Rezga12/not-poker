using System;
using System.Collections.Generic;
using System.Text;

namespace GameLogic
{
    public class Stakes
    {
        public int SmallBlind { get; set; }

        public int BigBlind { get; set; }

        public int Ante { get; set; }

        public double RakePercent { get; set; }

        public Stakes(int smallBLind, int bigBlind, double rakePercent , int ante = 0)
        {
            SmallBlind = smallBLind;
            BigBlind = bigBlind;
            Ante = ante;
            RakePercent = rakePercent;
        }
    }
}

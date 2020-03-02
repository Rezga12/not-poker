using System;

namespace GameLogic.Tournament
{
    public class Level
    {
        public int Number { get; set; }
        public Stakes Stakes { get; set; }
        public long Ante { get; set; }
        public long TimeBankToAddMs { get; set; }
        public long LengthMs { get; set; }
    }
}
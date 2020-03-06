using System.Collections.Generic;

namespace GameLogic.Tournament
{
    public class BlindStructure
    {
        Queue<Level> Levels { get; set; }

        public BlindStructure(List<Level> levels)
        {
            Levels = new Queue<Level>(levels);
        }

        public Stakes GetCurrentStakes()
        {
            return Levels.Peek().Stakes;
        }

        public void ChangeLevel()
        {
            if (Levels.Count > 1)
            {
                Levels.Dequeue();
            }
        }

        public long CurrentLevelPeriod()
        {
            return Levels.Peek().LengthMs;
        }
    }
}
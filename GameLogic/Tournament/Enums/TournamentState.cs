﻿using System;
using System.Collections.Generic;
using System.Text;

namespace PokerTournamentLibrary
{
    public enum TournamentState
    {
        None,
        Announced,
        Canceled,
        Registering,
        Seating,
        LateRegistration,
        Running,
        Completed
    }
}

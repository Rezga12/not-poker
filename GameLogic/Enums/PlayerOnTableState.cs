using System;
using System.Collections.Generic;
using System.Text;

namespace GameLogic.Enums
{
    public enum PlayerOnTableState
    {
        None,
        WaitingNextHandToStart,
        WaitingBigBlindToStart,
        Playing,
        WaitingNextHandToSitOut,
        WaitingBigBlindToSitOut,
        SittingOut
    }
}

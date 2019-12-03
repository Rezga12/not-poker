using System;
using System.Collections.Generic;
using System.Text;

namespace GameLogic.Enums
{
    public enum PlayerOnTableState
    {
        None,
        IsWaitingForNextHand,
        IsWaitingForBigBlind,
        IsPlaying,
        IsWaitingForNextHandToSitOut,
        IsWaitingForBigBlindToSitOut,
        IsSittingOut
    }
}

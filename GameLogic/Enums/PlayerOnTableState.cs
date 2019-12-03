using System;
using System.Collections.Generic;
using System.Text;

namespace GameLogic.Enums
{
    public enum PlayerOnTableState
    {
        None,
        IsWaitingForNextHandToStart,
        IsWaitingForBigBlindToStart,
        IsPlaying,
        IsWaitingForNextHandToSitOut,
        IsWaitingForBigBlindToSitOut,
        IsSittingOut
    }
}

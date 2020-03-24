using GameLogic.Achievement.Enums;

namespace GameLogic.Achievement.Interfaces
{
    public interface IObserver
    {
        void OnNotify(PlayerOnTable playerOnTable, EventType eventType);
    }
}
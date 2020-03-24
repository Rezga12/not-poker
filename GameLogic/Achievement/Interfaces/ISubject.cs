namespace GameLogic.Achievement.Interfaces
{
    public interface ISubject
    {
        int Id { get; }
        void AddObserver(IObserver observer);
        void RemoveObserver(int id);
    }
}
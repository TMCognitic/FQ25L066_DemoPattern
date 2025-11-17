namespace BStorm.Tools.Pattern.ObserverPattern
{
    public interface IObservable
    {
        event Action<IObservable>? NotifyHandler;
    }
}
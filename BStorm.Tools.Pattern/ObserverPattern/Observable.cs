namespace BStorm.Tools.Pattern.ObserverPattern
{
    public abstract class Observable : IObservable
    {        
        public event Action<IObservable>? NotifyHandler;

        protected void Notify()
        {
            Action<IObservable>? notifyHandler = NotifyHandler; //Thread safe
            notifyHandler?.Invoke(this);
        }
    }
}

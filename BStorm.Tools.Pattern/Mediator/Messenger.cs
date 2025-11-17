using System;
using System.Collections.Generic;
using System.Text;

namespace BStorm.Tools.Pattern.Mediator
{
    public class Messenger<TMessage>
    {
        public static Messenger<TMessage> Instance = new Messenger<TMessage>();

        private Messenger()
        {

        }

        private Action<object, TMessage>? _broadcast;

        public void Register(Action<object, TMessage> action)
        {
            _broadcast += action;
        }

        public void Unregister(Action<object, TMessage> action)
        {
            _broadcast -= action;
        }

        public void Send(object sender, TMessage message)
        {
            Action<object, TMessage>? broadcast = _broadcast;
            broadcast?.Invoke(sender, message);
        }
    }
}

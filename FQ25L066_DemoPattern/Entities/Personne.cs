
using BStorm.Tools.Pattern.Mediator;

namespace FQ25L066_DemoPattern.Entities
{
    public class Personne
    {
        public string Nom { get; }

        public Personne(string nom)
        {
            Nom = nom;
            Messenger<string>.Instance.Register(OnNewMessage);
        }

        private void OnNewMessage(object sender, string message)
        {
            if(sender is Personne p && p != this)
            {
                Console.WriteLine($"{Nom} a recu un message de {p.Nom} : {message}");
            }
        }

        public void EcrireUnMessage(string message)
        {
            Messenger<string>.Instance.Send(this, message);
        }
    }
}

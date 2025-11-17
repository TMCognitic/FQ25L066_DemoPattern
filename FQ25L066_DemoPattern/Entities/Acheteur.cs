using BStorm.Tools.Pattern.ObserverPattern;

namespace FQ25L066_DemoPattern.Entities
{
    public class Acheteur
    {
        public string Nom { get; }

        public Acheteur(string nom)
        {
            Nom = nom;
        }

        public void Reagir(IObservable observable)
        {
            if(observable is Produit p)
            {
                Console.WriteLine($"{Nom} : Le produit {p.Nom} a changé de prix => {p.Prix}");
            }
        }
    }
}

using BStorm.Tools.Pattern.Mediator;
using BStorm.Tools.Pattern.ObserverPattern;
using FQ25L066_DemoPattern.Entities;
using System.ComponentModel;

Acheteur lucas = new Acheteur("Lucas");
Acheteur thierry = new Acheteur("Thierry");

Produit soupe = new Produit("Soupe 20cl");
soupe.NotifyHandler += lucas.Reagir;
soupe.NotifyHandler += thierry.Reagir;

soupe.Prix = .5;

soupe.NotifyHandler -= lucas.Reagir;
soupe.Prix = .51;

Subject subject = new Subject();
subject.PropertyChanged += OnPropertyChanged;

subject.Field = 52;


Personne anthony = new Personne("Anthony");
Personne aziza = new Personne("Aziza");
Personne pierre = new Personne("Pierre");

anthony.EcrireUnMessage("Coucou");
aziza.EcrireUnMessage("Ha salut, comment vas-tu?");


void OnPropertyChanged(object? sender, PropertyChangedEventArgs e)
{
    if(sender is Subject s)
    {
        Console.WriteLine($"la propriété '{e.PropertyName}' a changé");
        Console.WriteLine(s.Field);
    }
}

class Subject : ObservableObject
{
    private int _field;

    public int Field
    {
        get
        {
            return _field;
        }

        set
        {
            Set(ref _field, value);
        }
    }
}

public class Singleton
{
    public static Singleton Instance = new Singleton();

    private Singleton()
    {
        
    }
}

public class SingletonAvecPropriete
{
    private static SingletonAvecPropriete? _instance;

    public static SingletonAvecPropriete Instance
    {
        get
        {
            return _instance ??= new SingletonAvecPropriete();
        }
    }

    private SingletonAvecPropriete()
    {

    }
}


public class Gladiateur
{
    public string Nom { get; }

    public int PV { get; private set; }

    public Gladiateur(string nom)
    {
        Nom = nom;
        PV = 100;        
    }

    public void Frappe(Gladiateur cible)
    {
        //Retirer des PV sur base d'un random Random.Shared.Next(4)
        cible.PV -= Random.Shared.Next(4);
    }
}




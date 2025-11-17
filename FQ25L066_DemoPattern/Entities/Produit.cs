using BStorm.Tools.Pattern.ObserverPattern;
using System;
using System.Collections.Generic;
using System.Text;

namespace FQ25L066_DemoPattern.Entities
{
    public class Produit : Observable
    {
        private double _prix;
        public string Nom { get; }

        public double Prix
        {
            get
            {
                return _prix;
            }

            set
            {
                if(value != _prix)
                {
                    _prix = value;
                    Notify();
                }
            }
        }

        public Produit(string nom)
        {
            Nom = nom;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using TP1_Xnasroussama;

namespace TP1_Xnasroussama
{
    internal class Capteur
    {
        public int Id;
        public string Nom;
        public string Type;
        public double ValeurMesuree;
        public string Unite;
        public double Seuil;

        public Capteur(int Id, string Nom, string type, string unite, double seuil)
        {
            this.Id = Id;
            this.Nom = Nom;
            Type = type;
            ValeurMesuree = 0;
            Unite = unite;
            Seuil = seuil;
        }

        public Capteur()
        {
            Id = 0;
            Nom = "";
            Type = "";
            ValeurMesuree = 0;
            Unite = "";
            Seuil = 0;
        }

        public void Mesurer(double valeur)
        {
            ValeurMesuree = valeur;
        }

        public bool EstActif()
        {
            if (ValeurMesuree == 0)
            {
                return false;
            }
            else return true;
        }

        public void Afficher()
        {
            Console.WriteLine("Capteur ID: " + Id);
            Console.WriteLine("Nom: " + Nom);
            Console.WriteLine("Type: " + Type);
            Console.WriteLine("Valeur Mesurée: " + ValeurMesuree + " " + Unite);
        }

        public int GetId()
        {
            return Id;
        }
        public string GetNom()
        {
            return Nom;
        }
        public string GetType()
        { return Type; }
        public double GetValeurMesuree()
        { return ValeurMesuree; }
        public int GetUnite()
        {
            return Id;
        }
        public void setNom(string nom)
        { Nom = nom; }
        public void SetType(string type)
        { Type = type; }
        public void SetUnite(string unite)
        { Unite = unite; }
        public void SetValeurMesuree(double valeurMesuree)
        {
            if ((Type == "Tension" || Type == "Courant") && valeurMesuree < 0)
            {
                Console.WriteLine("erreur la valeur ");
                Console.WriteLine("la valeur a été remise a 0");
                ValeurMesuree = 0;
            }
            else ValeurMesuree = valeurMesuree;
        }
        public void Test()
        {
            Capteur capteur1 = new Capteur(1, "capteure de temperature", "thermo", " c", 100);
            capteur1.ValeurMesuree = -1000;
            capteur1.Id = 999;
            capteur1.GetNom();
            capteur1.SetValeurMesuree(-800);
        }

        public void Reset()
        {
            ValeurMesuree = 0;
        }
        public bool DepasseSeuil()
        {
            return ValeurMesuree >= Seuil ? true : false;
        }
    }


}






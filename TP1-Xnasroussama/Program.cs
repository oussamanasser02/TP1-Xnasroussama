using System.Text.RegularExpressions;

namespace TP1_Xnasroussama
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*  bool ageValide = false;
          Console.WriteLine("Hello GE3 !!!");
          Console.WriteLine("Donnez votre nom : ");
          string nom = Console.ReadLine();
          while (ageValide == false)
          {
              {
                  Console.WriteLine("Donnez votre age : ");
                  try
                  {
                      int age = Int32.Parse(Console.ReadLine());
                      Console.WriteLine("Bonjour " + nom + ", vous avez " + age + " ans");  // Concaténation
                      ageValide = true;
                  }
                  catch (FormatException)
                  {
                      Console.WriteLine("L'âge doit être un nombre entier.");
                  }
              }
          }*/

            Capteur capteur1 = new Capteur(1, "Capteur de température", "Température", "°C", 100);
            Console.WriteLine(capteur1.GetNom);
            capteur1.Mesurer(25.5);
            capteur1.Afficher();
            Console.WriteLine(capteur1.EstActif());

            Capteur capteur2 = new Capteur(2, "Capteur de tenion", "Tension", "v", 200);
            capteur2.Mesurer(220);
            capteur2.Afficher();
            Console.WriteLine(capteur2.EstActif());

            Capteur capteur3 = new Capteur(3, "Capteur d'humidité", "Humidité", "%", 300);
            capteur3.Mesurer(30); //capteur3.ValeurMesuree = 30;                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                           
            capteur3.Afficher();
            Console.WriteLine(capteur3.EstActif());

            Capteur capteur4 = new Capteur(4, "Capteur de luminosité", "Luminosité", "lux", 400);
            capteur4.Afficher();
            Console.WriteLine(capteur4.EstActif());

            Capteur capteur5 = new Capteur();
            capteur5.Nom = "ABC";
            capteur5.Afficher();
            Console.WriteLine(capteur5.EstActif());
            Console.WriteLine(capteur1.GetId());
            capteur1.Afficher();

            //Tension invalide
            capteur2.SetValeurMesuree(-100);
            capteur2.Afficher();

            //Temperature
            capteur1.SetValeurMesuree(-30);
            capteur1.Afficher();

            //Tension Valide
            capteur2.SetValeurMesuree(100);
            //capteur2.Id = 0;
            capteur2.Afficher();

            List<Capteur> ListCapteurs = new List<Capteur>();
            ListCapteurs.Add(capteur1);
            ListCapteurs.Add(capteur2);
            ListCapteurs.Add(capteur3);
            ListCapteurs.Add(capteur4);
            ListCapteurs.Add(capteur5);
            ListCapteurs.Add(new Capteur(6, "Capteur de presion", "Pression", "Pa", 200));

            Console.WriteLine("\nAffichage de tous les capteurs de la list: \n");
            //for (int i = 0; i < ListCapteurs.Count; i++)
            //{
            //    ListCapteurs[i].Afficher();
            //}
          //ListCapteurs.Remove(capteur3);

            foreach (Capteur capteur in ListCapteurs)
            {
                // if(capteur.DepasseSeuil())
                capteur.Afficher();
                Console.WriteLine(capteur.DepasseSeuil() ? "Seuil dépassé" : "Seuil non dépassé");
                // capteur.Reset();
                // capteur.Afficher();
            }
            for(int i=0; i <ListCapteurs.Count;i++) 
            {
                if (ListCapteurs[i].GetId() % 2 == 0)
                {
                ListCapteurs.RemoveAt(i);
                    i--;
                }
            }
            Console.WriteLine("****************************************");

            foreach (Capteur capteur in ListCapteurs)
            {
                // if(capteur.DepasseSeuil())
                capteur.Afficher();
               
            }

        }

    }
}

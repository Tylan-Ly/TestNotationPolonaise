using System;
using System.Globalization;

namespace TestNotationPolonaise
{
    class Program
    {
        /// <summary>
        /// saisie d'une réponse d'un caractère parmi 2
        /// </summary>
        /// <param name="message">message à afficher</param>
        /// <param name="carac1">premier caractère possible</param>
        /// <param name="carac2">second caractère possible</param>
        /// <returns>caractère saisi</returns>
        static char saisie(string message, char carac1, char carac2)
        {
            char reponse;
            do
            {
                Console.WriteLine();
                Console.Write(message + " (" + carac1 + "/" + carac2 + ") ");
                reponse = Console.ReadKey().KeyChar;
            } while (reponse != carac1 && reponse != carac2);
            return reponse;
        }

        /// <summary>
        /// Calcule une formule en notation polonaise
        /// </summary>
        /// <param name="formule">éléments séparés par un espace</param>
        /// <returns>résultat du calcul, ou NaN si la formule est incorrecte</returns>
        static float Polonaise(string formule)
        {
            try
            {
                // A. découpage
                string[] t = formule.Split(' ');

                // B. contrôle
                foreach (string element in t)
                {
                    if (element != "+" && element != "-" && element != "*" && element != "/"
                        && !uint.TryParse(element, NumberStyles.None, CultureInfo.InvariantCulture, out _))
                    {
                        return float.NaN;
                    }
                }

                // C. boucle de la fin vers le début
                for (int n = t.Length - 1; n >= 0; n--)
                {
                    if (t[n] == "+" || t[n] == "-" || t[n] == "*" || t[n] == "/")
                    {
                        // D. calcul
                        float a = float.Parse(t[n + 1]);
                        float b = float.Parse(t[n + 2]);
                        float resultat = 0;
                        switch (t[n])
                        {
                            case "+": resultat = a + b; break;
                            case "-": resultat = a - b; break;
                            case "*": resultat = a * b; break;
                            case "/":
                                if (b == 0)
                                {
                                    return float.NaN;
                                }
                                resultat = a / b;
                                break;
                        }

                        // E. rangement et décalage
                        t[n] = resultat.ToString("R");
                        for (int k = n + 1; k < t.Length - 2; k++)
                        {
                            t[k] = t[k + 2];
                        }
                        t[t.Length - 2] = " ";
                        t[t.Length - 1] = " ";
                    }
                }

                // F. réponse finale
                if (t.Length > 1 && t[1] != " ")
                {
                    return float.NaN;
                }
                return float.Parse(t[0]);
            }
            catch
            {
                return float.NaN;
            }
        }

        /// <summary>
        /// Saisie de formules en notation polonaise pour tester la fonction de calcul
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
        {
            char reponse;
            // boucle sur la saisie de formules
            do
            {
                Console.WriteLine();
                Console.WriteLine("entrez une formule polonaise en séparant chaque partie par un espace = ");
                string laFormule = Console.ReadLine();
                // affichage du résultat
                Console.WriteLine("Résultat =  " + Polonaise(laFormule));
                reponse = saisie("Voulez-vous continuer ?", 'O', 'N');
            } while (reponse == 'O');
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercices
{
    public static class Search
    {
        public static int LinearSearch(int[] tableau, int valeur)
        {
            if (tableau == null || tableau.Length == 0)
            {
                return -1;
            }

            for (int i = 0; i < tableau.Length; i++)
            {
                if (tableau[i] == valeur)
                {
                    return i; // La valeur est trouvée, on renvoie son indice
                }
            }

            return -1; // La valeur n'a pas été trouvée
        }

        public static int BinarySearch(int[] tableau, int valeur)
        {
            if (tableau == null || tableau.Length == 0)
            {
                return -1;
            }

            int debut = 0;
            int fin = tableau.Length - 1;

            while (debut <= fin)
            {
                int milieu = (debut + fin) / 2;

                if (tableau[milieu] == valeur)
                {
                    return milieu; // Valeur trouvée                       [____X____]
                }
                else if (tableau[milieu] < valeur)
                {
                    debut = milieu + 1; // Recherche dans la moitié droite [____X(____)]
                }
                else
                {
                    fin = milieu - 1; // Recherche dans la moitié gauche   [(____)X____]
                }
            }

            return -1; // Valeur non trouvée
        }
    }
}

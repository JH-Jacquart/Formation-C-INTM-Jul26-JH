using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercices
{
    public static class TasksTables
    {
        public static int SumTab(int[] tab)
        {
            if (tab == null)
            {
                return -1;
            }

            int somme = 0;

            for (int i = 0; i < tab.Length; i++)
            {
                somme = somme + tab[i];
            }

            return somme;
        }

        public static int[] OpeTab(int[] tab, char ope, int b)
        {
            if (tab == null)
            {
                return null;
            }

            int[] resultat = new int[tab.Length];

            for (int i = 0; i < tab.Length; i++)
            {
                switch (ope)
                {
                    case '+':
                        resultat[i] = tab[i] + b;
                        break;

                    case '-':
                        resultat[i] = tab[i] - b;
                        break;

                    case '*':
                        resultat[i] = tab[i] * b;
                        break;

                    default:
                        return null; // opérateur non reconnu
                }
            }

            return resultat;
        }

        public static int[] ConcatTab(int[] tab1, int[] tab2)
        {
            if (tab1 == null || tab2 == null)
            {
                return null;
            }

            int[] resultat = new int[tab1.Length + tab2.Length];

            // Copie les éléments de tab1
            for (int i = 0; i < tab1.Length; i++)
            {
                resultat[i] = tab1[i];
            }

            // Copie les éléments de tab2
            for (int i = 0; i < tab2.Length; i++)
            {
                resultat[tab1.Length + i] = tab2[i];
            }

            return resultat;
        }
    }
}

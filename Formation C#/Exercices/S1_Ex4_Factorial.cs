using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercice
{
    public static class Factorial
    {
        public static int Factorial_(int n)
        {
            if (n < 0)
            {
                throw new ArgumentException("n est négatif, no bueno.");
            }

            int resultat = 1;

            for (int i = 2; i <= n; i++)
            {
                resultat *= i;
            }

            return resultat;
        }

        public static int FactorialRecursive(int n)
        {
            // Cas n négatif
            if (n < 0)
            {
                throw new ArgumentException("n est négatif, no bueno.");
            }

            // Cas n = 0 ou 1
            if (n == 0 || n == 1)
            {
                return 1;
            }

            // Appel récursif
            return n * FactorialRecursive(n - 1);
        }

    }


}

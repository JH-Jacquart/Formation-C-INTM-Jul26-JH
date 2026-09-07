using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//


namespace Exercice
{
    public static class Pyramid
    {
        public static void PyramidConstruction(int n, bool isSmooth)
        {
            if (isSmooth)
            {
                for (int j = 1; j <= n; j++)
                {
                    // Affiche _ (n - j) fois
                    for (int i = 0; i < n - j; i++)
                    {
                        Console.Write(" ");
                    }

                    // Affiche +ou- (2j - 1) fois
                    for (int i = 0; i < 2 * j - 1; i++)
                    {

                            Console.Write("A");
                    }

                    Console.WriteLine();
                }
            }

            if (!isSmooth)
            {
                for (int j = 1; j <= n; j++)
                {
                    // Affiche _ (n - j) fois
                    for (int i = 0; i < n - j; i++)
                    {
                        Console.Write(" ");
                    }

                    // Affiche +ou- (2j - 1) fois
                    for (int i = 0; i < 2 * j - 1; i++)
                    {
                        if ((j + 1) % 2 == 0)
                            Console.Write("+");
                        else
                            Console.Write("-");
                    }

                    Console.WriteLine();
                }
            }
        }
    }
}

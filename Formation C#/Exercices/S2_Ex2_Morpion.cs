using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercices
{
    public static class Morpion
    {
        public static void DisplayMorpion(char[,] grille)
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Console.Write(grille[i, j]);

                    if (j < 2)
                    {
                        Console.Write(" ");
                    }
                }

                Console.WriteLine();
            }
        }

        public static int CheckMorpion(char[,] grille)
        {
            if (grille == null)
            {
                return -1;
            }

            // Vérification des lignes
            for (int i = 0; i < 3; i++)
            {
                if ((grille[i, 0] == 'X') || (grille[i, 0] == 'O') &&
                    grille[i, 0] == grille[i, 1] &&
                    grille[i, 1] == grille[i, 2])
                {
                    return grille[i, 0] == 'X' ? 1 : 2;
                }
            }

            // Vérification des colonnes
            for (int j = 0; j < 3; j++)
            {
                if ((grille[0, j] == 'X') || (grille[0, j] == 'O') &&
                    grille[0, j] == grille[1, j] &&
                    grille[1, j] == grille[2, j])
                {
                    return grille[0, j] == 'X' ? 1 : 2;
                }
            }

            // Vérification de la diagonale principale
            if ((grille[0, 0] == 'X') || (grille[0, 0] == 'O') &&
                grille[0, 0] == grille[1, 1] &&
                grille[1, 1] == grille[2, 2])
            {
                return grille[0, 0] == 'X' ? 1 : 2;
            }

            // Vérification de la diagonale secondaire
            if ((grille[0, 2] == 'X') || (grille[0, 2] == 'O') &&
                grille[0, 2] == grille[1, 1] &&
                grille[1, 1] == grille[2, 0])
            {
                return grille[0, 2] == 'X' ? 1 : 2;
            }

            // Vérification si la grille est pleine
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if ((grille[i, j] != 'X') || (grille[i, j] != 'O'))
                    {
                        return -1; // La partie continue
                    }
                }
            }

            // Grille pleine sans vainqueur
            return 0;
        }
    }
}

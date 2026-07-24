using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercices
{
    public static class Deux
    {
        public static int[,] BuildingMatrix(int[] LeftVector, int[] RightVector)
        {
            if (LeftVector == null || RightVector == null)
            {
                return null;
            }

            int[,] matrice = new int[LeftVector.Length, RightVector.Length];

            for (int i = 0; i < LeftVector.Length; i++)
            {
                for (int j = 0; j < RightVector.Length; j++)
                {
                    matrice[i, j] = LeftVector[i] * RightVector[j];
                }
            }

            return matrice;
        }
    }
}

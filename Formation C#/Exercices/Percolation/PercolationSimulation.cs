using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Percolation
{
    public struct PclData
    {
        /// <summary>
        /// Moyenne 
        /// </summary>
        public double Mean { get; set; }
        /// <summary>
        /// Ecart-type
        /// </summary>
        public double StandardDeviation { get; set; }
        /// <summary>
        /// Fraction
        /// </summary>
        public double Fraction { get; set; }
    }

    public class PercolationSimulation
    {
        public PclData MeanPercolationValue(int size, int t)
        {
            double SommeRapports = 0;
            double std = 0;
            int cnt = 0;
            int n = 10;
            //PercolationSimulation simulation = new PercolationSimulation();
            while (cnt < t)
            {
                double value = PercolationValue(n);
                SommeRapports = SommeRapports + value;

                std += Math.Pow(value, 2);

                cnt = cnt + 1;
            }

            SommeRapports = SommeRapports / t;
            std = Math.Sqrt(Math.Abs(std / t - Math.Pow(SommeRapports, 2)));
            PclData result = new PclData
            { Mean = SommeRapports, StandardDeviation = Math.Abs(std) / SommeRapports };

            return result;
        }

        public double PercolationValue(int size)
        {
            Percolation grille = new Percolation(size);
            Random rand = new Random();

            int nbCasesOuvertes = 0;

            while (!grille.Percolate())
            {
                int i = rand.Next(size);
                int j = rand.Next(size);

                if (!grille.IsOpen(i, j))
                {
                    grille.Open(i, j);
                    nbCasesOuvertes = nbCasesOuvertes + 1;
                }
            }

            return (double)nbCasesOuvertes / (size * size);
        }
    }
}

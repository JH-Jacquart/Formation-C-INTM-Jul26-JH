using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Percolation
{
    class Program
    {
        //5
        static void Main(string[] args)
        {
            Console.WriteLine("---");
            int n = 30;
            PercolationSimulation simulation = new PercolationSimulation();
            //double resultat = simulation.PercolationValue(n);
            //Console.WriteLine($"rapport (CasesOuvertes / CasesTotales = {resultat}");

            PclData data = simulation.MeanPercolationValue(n, 50);
            Console.WriteLine($"moyenne : {data.Mean} , ecart-type : {data.StandardDeviation} ");

            // Keep the console window open
            Console.WriteLine("----------------------");
            Console.WriteLine("Press any key to exit.");
            Console.ReadKey();
        }
    }
}

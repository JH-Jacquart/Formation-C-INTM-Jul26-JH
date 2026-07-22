using Exercice;
using Exercices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercices
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ElementaryOperations.BasicOperation(11, 2,'/');
            ElementaryOperations.IntegerDivision(10, 0);
            ElementaryOperations.Pow(2, 0);
            SpeakingClock.GoodDay(19);
            Pyramid.PyramidConstruction(5, false);
        }
    }
}

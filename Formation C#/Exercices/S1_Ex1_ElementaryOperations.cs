using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercices
{
    public static class ElementaryOperations
    {
        
        public static void BasicOperation(int a, int b, char operation)
        {
            float x = 0;
            switch (operation)
            {
                case '+':
                    x = a + b;
                    Console.WriteLine(a + " + " + b + " = " + x);
                    break;
                case '-':
                    x = a - b;
                    Console.WriteLine(a + " - " + b + " = " + x);
                    break;
                case char n when n == '/' && b != 0:
                    x = a / b;
                    Console.WriteLine(a + " / " + b + " = " + x);
                    break;
                case '*':
                    x = a * b;
                    Console.WriteLine(a + " * " + b + " = " + x);
                    break;
                default:
                    Console.WriteLine(a + " " + operation + " " + b + " = " +  " opération invalide");
                    break;
            }
        }
        

        public static void IntegerDivision(int a, int b)
        {
            if (b == 0)
            {
                Console.WriteLine($"{a} / {b} = opération invalide");
                return;
            }

            int q = a / b;
            int r = a % b;

            if (r != 0)
            {
                Console.WriteLine($"{a} = {q} * {b} + {r}");
            }
            else
            {
                Console.WriteLine($"{a} = {q} * {b}");
            }
        }

        public static void Pow(int a, int b)
        {
            int resultat = 1;

            if (b < 0)
            {
                Console.WriteLine("diviseur inferieur à 0 : operation invalide");
                return;
            }
            else if (b == 0)
            {
                Console.WriteLine(1);
                return;
            }

            else
            { 
                for (int i = 0; i < b; i++)
                {
                    resultat = resultat * a;
                }
            }
            Console.WriteLine(resultat);
        }

    }
}

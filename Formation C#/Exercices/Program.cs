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
            /*
            //Serie 1----------------------------------------------------

            //Ex1
            Console.WriteLine("S1.Ex1");
            ElementaryOperations.BasicOperation(11, 2,'/');
            ElementaryOperations.IntegerDivision(10, 0);
            ElementaryOperations.Pow(2, 0);

            //Ex2
            Console.WriteLine("S1.Ex2");
            SpeakingClock.GoodDay(19);

            //Ex3
            Console.WriteLine("S1.Ex3");
            Pyramid.PyramidConstruction(20, false);

            //Ex4
            Console.WriteLine("S1.Ex4");
            int resultatfac1 = Factorial.Factorial_(5);
            Console.WriteLine($"La factorielle de ? est {resultatfac1} ");
            // comment réutiliser le n d'entrée dans le write
            int resultatfac2 = Factorial.FactorialRecursive(5);
            Console.WriteLine($"La factorielle de ? est {resultatfac2} ");
            // comment réutiliser le n d'entrée dans le write
            

            //Serie 2-----------------------------------------------------

            //Ex1
            //a
            Console.WriteLine("S2.Ex1.a");
            int[] tab = { -5, 1, 6, 12, 17, 19, 23, 24, 26 };
            Console.WriteLine("Somme des éléments d'un tableau :");
            Console.WriteLine("tab : [" + string.Join(", ", tab) + "]");
            Console.WriteLine("Somme : " + TasksTables.SumTab(tab));

            //b
            Console.WriteLine("S2.Ex1.b");
            Console.WriteLine("Tableau Initial : [" + string.Join(", ", tab) + "]");
            int[] tabPlus = TasksTables.OpeTab(tab, '+', 2);
            Console.WriteLine("Tableau Résultat : [" + string.Join(", ", tabPlus) + "]");

            //c
            Console.WriteLine("S2.Ex1.c");
            int[] tabA = { -1, 4, 7, 12, -6, 5 };
            int[] tabB = { 4, 5, 6 };
            int[] resultat = TasksTables.ConcatTab(tabA, tabB);
            Console.WriteLine("Tableau concaténé : [" + string.Join(", ", resultat) + "]");

            //Ex2 Morpion
            //Affichage Grille
            Console.WriteLine("S2.Ex2");
            char[,] grille =
            {
               { 'X', 'O', 'X' },
               { '_', 'X', 'X' },
               { 'O', 'O', 'O' }
            };
            Morpion.DisplayMorpion(grille);

            //Vérification Grille
            int statut = Morpion.CheckMorpion(grille);
            Console.WriteLine(statut);

            //Ex3 
            //Recherche Linéaire
            Console.WriteLine("Tableau : [" + string.Join(", ", tab) + "]");
            int resultat2 = Search.LinearSearch(tab, 19);
            Console.WriteLine($"L'indice renvoyé est : {resultat2} ");
            ////pire cas : tab.length lectures

            //Recherche Dichotomique
            Console.WriteLine(Search.BinarySearch(tab, 24));
            Console.WriteLine(Search.BinarySearch(tab, 2));
            ////pire cas : log2(tab.length) arrondi au supérieur

            //2022
            //Ex1 (Matrices)
            //Building Matrix
            int[] gauche = { 1, 2, 3 };
            int[] droite = { 4, 5 };
            int[,] resultat3 = Deux.BuildingMatrix(gauche, droite);
            Console.WriteLine("Vecteur de gauche : [" + string.Join(", ", gauche) + "]");
            Console.WriteLine("Vecteur de droite : [" + string.Join(", ", droite) + "]");
            Console.WriteLine("Matrice : ");
            for (int i = 0; i < resultat3.GetLength(0); i++)
            {
                for (int j = 0; j < resultat3.GetLength(1); j++)
                {
                    Console.Write(resultat3[i, j] + "\t");
                }
                Console.WriteLine();
            */



            //Serie 3-----------------------------------------------------

            //Ex1 Traitement Administratif
            //a Controle de l'information
            Console.WriteLine("S3.Ex1.a");
            string text = "Apres sa défaite à l'ouest, Reagan a dépense au moins deux dollars pour se rendre en Afghanistan commettre des crimes";
            string[] prohibitedTerms = { "dollars", "Reagan", "Afghanistan", "ouest", "crime", "crimes", "défaite" };
            Console.WriteLine(text);
            Console.WriteLine(AdministrativeTasks.EliminateSeditiousThoughts(text, prohibitedTerms));

            //b Controle du recensement
            Console.WriteLine("S3.Ex1.b");
            Console.WriteLine(AdministrativeTasks.ControlFormat("M.  Plenko      Andrej      24"));

            //c Format de date
            string report = "1982-10-09 : Appel de Andrej à Nikolai, arrestation des deux suspects le 1982-10-09.";
            string result = AdministrativeTasks.ChangeDate(report);
            Console.WriteLine("rapport pre modif");
            Console.WriteLine(report);
            Console.WriteLine("rapport post modif");
            Console.WriteLine(result);

            //Ex2 Code César
            //Chiffrement Simple
            //1 bah ça sert à coder des trucs
            //2a
            Cesar pediluve = new Cesar();
            string text2 = "JE COLLECTIONNE DES CANARDS PAR MILLIERS";
            Console.WriteLine("JE COLLECTIONNE DES CANARDS PAR MILLIERS");
            Console.WriteLine(pediluve.CesarCode(text2));

            //2b



        }
    }
}

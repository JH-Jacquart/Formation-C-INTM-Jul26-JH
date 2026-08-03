using System;
using System.Collections.Generic;
using ProjetBanque.DTO;
using ProjetBanque.IO;
using ProjetBanque.Metier;

namespace ProjetBanque
{
    internal class Program
    {

        static void Main(string[] args)
                      
        {
            Console.WriteLine(
                "=== Traitement bancaire ===");
                                        
        //Chemins des fichiers CSV
        
        string fichierCartes =
                "C:\\Users\\Formation\\Desktop\\Repertoires Visual Studio JH\\Formation C#\\Exercices\\Projet Argent\\cartes.csv";
                //"cartes.csv";

            string fichierComptes =
                "C:\\Users\\Formation\\Desktop\\Repertoires Visual Studio JH\\Formation C#\\Exercices\\Projet Argent\\comptes.csv";
                //"comptes.csv";

            string fichierTransactions =
                "C:\\Users\\Formation\\Desktop\\Repertoires Visual Studio JH\\Formation C#\\Exercices\\Projet Argent\\transactions.csv";
                //"transactions.csv";

            string fichierSortie =
                "C:\\Users\\Formation\\Desktop\\Repertoires Visual Studio JH\\Formation C#\\Exercices\\Projet Argent\\statuts.csv";
                //"statuts.csv";



            
             //Création de la banque
             
            Banque banque =
                new Banque();



            
             //* ============================
             //* Chargement des cartes
             //* ============================
             

            CarteReader carteReader =
                new CarteReader();


            List<CarteCsv> cartes =
                carteReader.Lire(
                    fichierCartes);


            banque.ChargerCartes(
                cartes);


            Console.WriteLine(
                cartes.Count +
                " carte(s) chargée(s).");



            
             //* ============================
             //* Chargement des comptes
             //* ============================
             

            CompteReader compteReader =
                new CompteReader();


            List<CompteCsv> comptes =
                compteReader.Lire(
                    fichierComptes);


            banque.ChargerComptes(
                comptes);


            Console.WriteLine(
                comptes.Count +
                " compte(s) chargé(s).");



            
             //* ============================
             //* Chargement des transactions
             //* ============================
             

            TransactionReader transactionReader =
                new TransactionReader();


            List<TransactionCsv> transactions =
                transactionReader.Lire(
                    fichierTransactions);


            Console.WriteLine(
                transactions.Count +
                " transaction(s) chargée(s).");



            
             //* ============================
             //* Exécution des transactions
             //* ============================
             

            List<StatutCsv> statuts =
                banque.ExecuterTransactions(
                    transactions);



            
             //* ============================
             //* Écriture du fichier résultat
             //* ============================
             

            StatutWriter statutWriter =
                new StatutWriter();


            statutWriter.Ecrire(
                fichierSortie,
                statuts);



            Console.WriteLine(
                "Fichier Statuts.csv généré.");



            Console.WriteLine(
                "=== Fin du traitement ===");
        }
    }
}
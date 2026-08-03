//using Banque;
using ProjetBanque.Metier;
using System;
using System.Collections.Generic;
using System.IO;
using ProjetBanque.DTO;

namespace ProjetBanque.IO
//namespace PA
{
    public class CompteReader
    {
        /// Lecture du fichier Comptes.csv     
        /// Format :
        /// Identifiant;
        /// NuméroCarte;
        /// TypeCompte;
        /// SoldeInitial
        public List<CompteCsv> Lire(string chemin)
        {
            List<CompteCsv> comptes =
                new List<CompteCsv>();

            HashSet<int> identifiants =
                new HashSet<int>();


            if (!File.Exists(chemin))
                return comptes;


            foreach (string ligne in File.ReadLines(chemin))
            {
                if (string.IsNullOrWhiteSpace(ligne))
                    continue;


                string[] champs =
                    ligne.Split(';');


                if (champs.Length < 3)
                    continue;


                if (!int.TryParse(
                    champs[0],
                    out int identifiant))
                {
                    continue;
                }


                if (identifiant <= 0)
                    continue;


                if (identifiants.Contains(identifiant))
                    continue;


                string numeroCarte =
                    champs[1].Trim();


                if (string.IsNullOrWhiteSpace(numeroCarte))
                    continue;



                if (!Enum.TryParse(
                    champs[2],
                    true,
                    out TypeCompte type))
                {
                    continue;
                }



                decimal solde = 0m;


                // Solde optionnel
                if (champs.Length >= 4 &&
                    !string.IsNullOrWhiteSpace(champs[3]))
                {
                    if (!decimal.TryParse(
                        champs[3],
                        out solde))
                    {
                        continue;
                    }


                    if (solde < 0)
                        continue;
                }


                identifiants.Add(identifiant);


                comptes.Add(
                    new CompteCsv
                    {
                        Identifiant = identifiant,
                        NumeroCarte = numeroCarte,
                        TypeCompte = type,
                        SoldeInitial = solde
                    });
            }


            return comptes;
        }
    }
}
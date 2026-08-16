using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using ProjetBanque.DTO;

namespace ProjetBanque.IO
{
    public class TransactionReader
    {
        /// Lecture du fichier Transactions.csv   
        /// Format :
        /// Identifiant;
        /// Horodatage;
        /// Montant;
        /// Expéditeur;
        /// Destinataire
        public List<TransactionCsv> Lire(string chemin)
        {
            List<TransactionCsv> transactions =
                new List<TransactionCsv>();


            HashSet<int> identifiants =
                new HashSet<int>();


            if (!File.Exists(chemin))
                return transactions;



            foreach (string ligne in File.ReadLines(chemin))
            {
                if (string.IsNullOrWhiteSpace(ligne))
                    continue;


                string[] champs =
                    ligne.Split(';');


                if (champs.Length < 5)
                    continue;



                if (!int.TryParse(
                    champs[0],
                    out int identifiant))
                {
                    continue;
                }


                if (identifiant <= 0 ||
                    identifiants.Contains(identifiant))
                {
                    continue;
                }



                if (!DateTime.TryParseExact(
                    champs[1].Trim(),
                    "dd/MM/yyyy HH :mm :ss",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime date))
                {
                    continue;
                }



                if (!decimal.TryParse(
                    champs[2],
                    out decimal montant))
                {
                    continue;
                }


                if (montant <= 0)
                    continue;



                if (!int.TryParse(
                    champs[3],
                    out int expediteur))
                {
                    continue;
                }



                if (!int.TryParse(
                    champs[4],
                    out int destinataire))
                {
                    continue;
                }

                // Bonne vérification

                if (expediteur < 0 ||
                    destinataire < 0)
                {
                    continue;
                }


                if (expediteur == 0 &&
                    destinataire == 0)
                {
                    continue;
                }



                identifiants.Add(identifiant);



                transactions.Add(
                    new TransactionCsv
                    {
                        Identifiant = identifiant,
                        Horodatage = date,
                        Montant = montant,
                        Expediteur = expediteur,
                        Destinataire = destinataire
                    });
            }


            return transactions;
        }
    }
}
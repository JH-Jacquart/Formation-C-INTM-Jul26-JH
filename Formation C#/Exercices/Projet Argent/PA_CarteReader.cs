using System.Collections.Generic;
using System.IO;
using ProjetBanque.DTO;

namespace ProjetBanque.IO
{
    public class CarteReader
    {
        /// Lecture du fichier Cartes.csv
        /// Format :
        /// NuméroCarte;PlafondMaximal
        public List<CarteCsv> Lire(string chemin)
        {
            List<CarteCsv> cartes =
                new List<CarteCsv>();
            // Intéressant !
            HashSet<string> numerosExistants =
                new HashSet<string>();


            if (!File.Exists(chemin))
                return cartes;

            // Pourquoi pas FileStream/StreamReader ?
            foreach (string ligne in File.ReadLines(chemin))
            {
                if (string.IsNullOrWhiteSpace(ligne))
                    continue;


                string[] champs =
                    ligne.Split(';');


                if (champs.Length < 1)
                    continue;


                string numeroCarte =
                    champs[0].Trim();


                // Vérification numéro 16 chiffres
                if (numeroCarte.Length != 16)
                    continue;

                // si ne peut être converti en long => exit boucle
                if (!long.TryParse(numeroCarte, out _))
                    continue;


                // Doublon
                if (numerosExistants.Contains(numeroCarte))
                    continue;


                decimal plafond = 500m;


                // Plafond optionnel
                if (champs.Length >= 2 &&
                    !string.IsNullOrWhiteSpace(champs[1]))
                {
                    if (!decimal.TryParse(
                        champs[1],
                        out plafond))
                    {
                        continue;
                    }

                    // Vérification du Plafond !!
                    if (plafond < 500 ||
                        plafond > 3000)
                    {
                        continue;
                    }
                }


                numerosExistants.Add(numeroCarte);


                cartes.Add(
                    new CarteCsv
                    {
                        NumeroCarte = numeroCarte,
                        Plafond = plafond
                    });
            }

            // Tout est vérifié !
            return cartes;
        }
    }
}
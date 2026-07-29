using Banque;
using System.Collections.Generic;
using System.IO;

namespace Banque
{
    public class StatutWriter
    {
        /// <summary>
        /// Écrit le fichier Statuts.csv
        ///
        /// Format :
        /// Identifiant;Statut
        /// </summary>
        public void Ecrire(
            string chemin,
            List<StatutCsv> statuts)
        {
            if (statuts == null)
                return;


            using StreamWriter writer =
                new StreamWriter(chemin);


            foreach (StatutCsv statut in statuts)
            {
                writer.WriteLine(
                    $"{statut.Identifiant};{statut.Statut}");
            }
        }
    }
}
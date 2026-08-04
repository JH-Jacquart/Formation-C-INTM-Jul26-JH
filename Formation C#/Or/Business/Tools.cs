using Or.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Or.Business;

namespace Or.Business
{
    /// <summary>
    /// Enumération décrivant le type de transaction
    /// Facilite la prise en charge par GestionBancaire
    /// </summary>
    public enum Operation
    {
        DepotSimple = 0,
        RetraitSimple = 1,
        InterCompte = 2
    }

    public static class Tools
    {
        ////////////////////////////////////////////////////////////////

        /// Calcule le montant maximal pouvant être retiré actuellement
        /// en tenant compte du plafond de retrait de la carte et du solde du compte courant.
        /// <param name="date">Date de la demande de retrait</param>
        /// <param name="numCarte">Numéro de carte</param>
        /// <returns>Montant maximal retirable</returns>
        public static decimal SoldeCarteActuel(DateTime date, long numCarte)
        {
            Carte carte = SqlRequests.InfosCarte(numCarte);

            if (carte == null)
            {
                return 0;
            }

            // Comptes associés à la carte
            List<Compte> comptes = SqlRequests.ListeComptesAssociesCarte(numCarte);

            Compte compteCourant = comptes
                .Find(x => x.TypeDuCompte == TypeCompte.Courant);

            if (compteCourant == null)
            {
                return 0;
            }

            // Historique des transactions de la carte
            List<Transaction> historique =
                SqlRequests.ListeTransactionsAssociesCarte(numCarte);


            // Somme des retraits effectués pendant la période du plafond
            decimal retraitsEffectues = historique
                .Where(x =>
                    x.Horodatage > date.AddDays(-10)
                    && x.Expediteur != 0
                    && x.Destinataire == 0)
                .Sum(x => x.Montant);


            // Montant encore possible selon le plafond carte
            decimal plafondDisponible = carte.Plafond - retraitsEffectues;

            if (plafondDisponible < 0)
            {
                plafondDisponible = 0;
            }


            // retrait limité par le solde bancaire
            return Math.Min(plafondDisponible, compteCourant.Solde);
        }


        ////////////////////////////////////////////////////////////////

        public static DateTime ConversionDate(string horodatage)
        {
            CultureInfo culture = CultureInfo.CurrentCulture;
            return DateTime.ParseExact(horodatage, "dd/MM/yyyy HH:mm:ss", culture);
        }

        /// <summary>
        /// Est ce que l'identifiant désigne l'extérieur ?
        /// </summary>
        /// <param name="identifiant"></param>
        /// <returns></returns>
        private static bool EstExterieur(int identifiant)
        {
            return identifiant == 0;
        }

        /// <summary>
        /// Est ce que la transaction est Extérieur -> Extérieur ?
        /// Si oui, elle est invalide
        /// </summary>
        /// <param name="expediteur"></param>
        /// <param name="destinataire"></param>
        /// <returns></returns>
        public static bool EstTransactionExterieure(int expediteur, int destinataire)
        {
            return expediteur + destinataire == 0;
        }


        public static Operation TypeTransaction(int expediteur, int destinataire)
        {
            // 0 -> Compte
            if (EstExterieur(expediteur))
            {
                return Operation.DepotSimple;
            }
            // Compte -> Compte
            else if (EstExterieur(destinataire))
            {
                return Operation.RetraitSimple;
            }
            // Compte -> Compte
            else
            {
                return Operation.InterCompte;
            }
        }
    }


}

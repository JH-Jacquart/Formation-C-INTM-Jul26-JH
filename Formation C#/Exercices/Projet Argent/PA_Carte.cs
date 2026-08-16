using System;
using System.Collections.Generic;
using System.Linq;

namespace ProjetBanque.Metier
{
    /// Représente une carte bancaire.
    public class Carte
    {
        /// Numéro de carte à 16 chiffres.
        public string NumeroCarte { get; }


        /// Plafond maximal de débit autorisé.
        public decimal Plafond { get; }


        /// Liste des comptes associés à cette carte.
        private readonly List<Compte> comptes;


        /// Historique des transactions valides.
        /// Seules les transactions OK sont ajoutées.
        private readonly List<Transaction> historique;


        /// Accès en lecture seule aux comptes associés.
        public IReadOnlyList<Compte> Comptes
        {
            get { return comptes.AsReadOnly(); }
        } // Intéressant


        /// Accès en lecture seule à l'historique.
        public IReadOnlyList<Transaction> Historique
        {
            get { return historique.AsReadOnly(); }
        }


        /// Constructeur d'une carte bancaire. - bonne idée défensive les if 
        public Carte(
            string numeroCarte,
            decimal plafond)
        {
            if (string.IsNullOrWhiteSpace(numeroCarte))
                throw new ArgumentException(
                    "Le numéro de carte est obligatoire.");


            if (numeroCarte.Length != 16)
                throw new ArgumentException(
                    "Une carte doit posséder 16 chiffres.");


            if (!numeroCarte.All(char.IsDigit))
                throw new ArgumentException(
                    "Le numéro de carte doit être numérique.");


            if (plafond < 500 || plafond > 3000)
                throw new ArgumentException(
                    "Le plafond doit être compris entre 500 et 3000 €.");


            NumeroCarte = numeroCarte;
            Plafond = plafond;

            comptes = new List<Compte>();
            historique = new List<Transaction>();
        }


        #region Gestion des comptes


        /// Ajoute un compte associé à cette carte.
        public bool AjouterCompte(Compte compte)
        {
            if (compte == null)
                return false;

            //check si un compte existe pas deja (pour eviter doublon)
            if (comptes.Any(c =>
                c.Identifiant == compte.Identifiant))
                return false;


            comptes.Add(compte);

            return true;
        }


        /// Vérifie si un compte appartient à cette carte.
        public bool PossedeCompte(Compte compte)
        {
            if (compte == null)
                return false;


            return comptes.Any(c =>
                c.Identifiant == compte.Identifiant);
        }


        #endregion



        #region Gestion historique


        /// Ajoute une transaction validée dans l'historique.
        public void AjouterTransaction(Transaction transaction)
        {
            if (transaction == null)
                return;


            if (transaction.Statut != Statut.OK)
                return;


            historique.Add(transaction);
        }


        /// Retourne les transactions de débit
        /// réalisées dans les 10 derniers jours.
        public decimal TotalDebitDesDixDerniersJours(
            DateTime dateReference)
        {
            decimal total = 0;


            foreach (Transaction transaction in historique)
            {
                if (transaction.Statut != Statut.OK)
                    continue;


                // Seuls les retraits et virements
                // diminuant le solde sont concernés.
                if (!transaction.EstRetrait()
                    && !transaction.EstVirement())
                    continue;


                TimeSpan difference =
                    dateReference - transaction.Horodatage;


                if (difference.TotalDays >= 0
                    && difference.TotalDays <= 10)
                {
                    total += transaction.Montant;
                }
            }


            return total;
        }


        /// Vérifie que l'ajout d'un nouveau débit
        /// respecte le plafond.
        public bool PlafondDisponible(
            decimal montant,
            DateTime dateTransaction)
        {
            if (montant <= 0)
                return false;


            decimal debitActuel =
                TotalDebitDesDixDerniersJours(
                    dateTransaction);

            // Bien
            return debitActuel + montant <= Plafond;
        }


        #endregion



        /// Retourne les informations de la carte.
        public override string ToString()
        {
            return $"Carte {NumeroCarte} - Plafond : {Plafond} €";
        }
    }
}
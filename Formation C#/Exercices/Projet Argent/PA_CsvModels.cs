using System;
using ProjetBanque.Metier;

namespace ProjetBanque.DTO
//namespace PA.DTO
//Namespace PA
{
    /// Représente une ligne du fichier Cartes.csv.
    /// Format :
    /// NuméroCarte;PlafondMaximal
    public class CarteCsv
    {
        /// Numéro de carte bancaire.
        public string NumeroCarte { get; set; }


        /// Plafond maximal de débit.
        public decimal Plafond { get; set; }
    }



    /// Représente une ligne du fichier Comptes.csv.
    /// Format :
    /// Identifiant;NuméroCarte;TypeCompte;SoldeInitial
    public class CompteCsv
    {
        /// Identifiant unique du compte.
        public int Identifiant { get; set; }


        /// Numéro de carte associée.
        public string NumeroCarte { get; set; }


        /// Type du compte bancaire.
        public TypeCompte TypeCompte { get; set; }


        /// Solde initial.
        public decimal SoldeInitial { get; set; }
    }



    /// Représente une ligne du fichier Transactions.csv.
    /// Format :
    /// Identifiant;Horodatage;Montant;Expéditeur;Destinataire
    public class TransactionCsv
    {
        /// Identifiant unique de la transaction.
        public int Identifiant { get; set; }


        /// Date et heure d'exécution.
        public DateTime Horodatage { get; set; }


        /// Montant transféré.
        public decimal Montant { get; set; }


        /// Compte expéditeur.
        /// 0 représente l'environnement.
        public int Expediteur { get; set; }


        /// Compte destinataire.
        /// 0 représente l'environnement.
        public int Destinataire { get; set; }
    }



    /// Représente une ligne du fichier Statuts.csv.
    /// Format :
    /// Identifiant;Statut
    public class StatutCsv
    {
        /// Identifiant de la transaction.
        public int Identifiant { get; set; }


        /// Résultat de l'exécution.
        public Statut Statut { get; set; }
    }
}
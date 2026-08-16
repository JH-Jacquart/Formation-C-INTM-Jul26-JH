using System;

namespace ProjetBanque.Metier
{
    /// Représente une transaction bancaire.
    /// Une transaction décrit un flux monétaire entre
    /// un expéditeur et un destinataire.
    /// 
    /// La valeur 0 représente l'environnement bancaire :
    /// - expéditeur = 0 : dépôt
    /// - destinataire = 0 : retrait
    public class Transaction
    {
        /// Identifiant unique de la transaction.
        public int Identifiant { get; }


        /// Date et heure d'exécution de la transaction.
        public DateTime Horodatage { get; }


        /// Montant absolu transféré.
        public decimal Montant { get; }


        /// Identifiant du compte expéditeur.
        /// La valeur 0 représente l'environnement.
        public int Expediteur { get; }


        /// Identifiant du compte destinataire.
        /// La valeur 0 représente l'environnement.
        public int Destinataire { get; }


        /// Statut d'exécution de la transaction.
        public Statut Statut { get; set; }


        /// Constructeur d'une transaction.
        public Transaction(
            int identifiant,
            DateTime horodatage,
            decimal montant,
            int expediteur,
            int destinataire)
        {
            if (identifiant <= 0)
                throw new ArgumentException(
                    "L'identifiant doit être positif.");

            if (montant <= 0)
                throw new ArgumentException(
                    "Le montant doit être strictement positif.");

            if (expediteur < 0)
                throw new ArgumentException(
                    "L'expéditeur doit être positif ou égal à 0.");

            if (destinataire < 0)
                throw new ArgumentException(
                    "Le destinataire doit être positif ou égal à 0.");

            if (expediteur == 0 && destinataire == 0)
                throw new ArgumentException(
                    "Une transaction ne peut pas avoir l'environnement comme expéditeur et destinataire.");


            Identifiant = identifiant;
            Horodatage = horodatage;
            Montant = montant;
            Expediteur = expediteur;
            Destinataire = destinataire;

            // Une transaction est KO tant qu'elle
            // n'a pas été validée par la banque.
            Statut = Statut.KO;
        }


        #region Identification du type de transaction


        /// Vérifie si la transaction est un dépôt.
        /// Exemple :
        /// 0 -> Compte
        public bool EstDepot()
        {
            return Expediteur == 0
                && Destinataire != 0;
        }


        /// Vérifie si la transaction est un retrait.
        /// Exemple :
        /// Compte -> 0
        public bool EstRetrait()
        {
            return Expediteur != 0
                && Destinataire == 0;
        }
        public bool EstVirement()
        {
            return Expediteur != 0
                && Destinataire != 0;
        }

        /// Vérifie si la transaction est un transfert.
        /// Exemple :
        /// Compte -> Compte
        /// Correspond aux virements
        /// et prélèvements.
        public bool EstTransfert()//sert à rien
        {
            return Expediteur != 0
                && Destinataire != 0;
        }


        #endregion


        /// Indique si la transaction est cohérente.
        public bool EstValide()
        {
            return Montant > 0
                && !(Expediteur == 0 && Destinataire == 0);
        }


        /// Retourne une représentation textuelle.
        public override string ToString()
        {
            return
                $"Transaction {Identifiant} : " +
                $"{Montant} € " +
                $"({Expediteur} -> {Destinataire}) " +
                $"[{Statut}]";
        }
    }
}
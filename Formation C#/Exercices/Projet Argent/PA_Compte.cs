using System;

namespace ProjetBanque.Metier
{
    /// Représente un compte bancaire.
    public class Compte
    {
        /// Identifiant unique et immuable du compte.
        public int Identifiant { get; }

        /// Numéro de la carte associée au compte.
        public string NumeroCarte { get; }

        /// Type du compte (Courant ou Livret).
        public TypeCompte Type { get; }

        /// Solde actuel du compte.
        public decimal Solde { get; private set; }


        /// Constructeur du compte.
        public Compte(
            int identifiant,
            string numeroCarte,
            TypeCompte type,
            decimal soldeInitial)
        {
            if (identifiant <= 0)
                throw new ArgumentException(
                    "L'identifiant du compte doit être positif.");

            if (string.IsNullOrWhiteSpace(numeroCarte))
                throw new ArgumentException(
                    "Un compte doit posséder une carte.");

            if (soldeInitial < 0)
                throw new ArgumentException(
                    "Le solde initial ne peut pas être négatif.");

            Identifiant = identifiant;
            NumeroCarte = numeroCarte;
            Type = type;
            Solde = soldeInitial;
        }


        #region Dépôt

        /// Dépose de l'argent sur le compte.
        /// montant Montant positif à déposer
        /// returns True si l'opération réussit
        public bool Deposer(decimal montant)
        {
            if (montant <= 0)
                return false;

            Solde += montant;

            return true;
        }

        #endregion


        #region Retrait

        /// Retire de l'argent du compte.
        /// Le contrôle du plafond carte est effectué ailleurs.
        /// montant Montant positif
        /// returns True si l'opération réussit.
        public bool Retirer(decimal montant)
        {
            if (montant <= 0)
                return false;

            if (Solde < montant)
                return false;

            Solde -= montant;

            return true;
        }

        #endregion


        #region Transfert

        /// Effectue un transfert vers un autre compte.
        /// destinataire
        /// Compte recevant l'argent.
        /// montant
        /// Montant transféré.
        /// True si le transfert réussit.
        public bool EffectuerTransfert(
            Compte destinataire,
            decimal montant)
        {
            if (destinataire == null)
                return false;

            if (montant <= 0)
                return false;


            // On vérifie d'abord que l'expéditeur peut payer.
            if (!Retirer(montant))
                return false;


            // Le dépôt doit réussir.
            bool depot = destinataire.Deposer(montant);


            // Sécurité : restauration du solde
            // si le dépôt échoue.
            if (!depot)
            {
                Solde += montant;
                return false;
            }

            return true;
        }

        #endregion


        /// Retourne les informations principales du compte.
        public override string ToString()
        {
            return $"Compte {Identifiant} - {Type} - Solde : {Solde} €";
        }
    }
}



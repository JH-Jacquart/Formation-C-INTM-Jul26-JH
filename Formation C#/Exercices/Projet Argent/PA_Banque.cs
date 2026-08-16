using ProjetBanque.DTO;
using System;
using System.Collections.Generic;

namespace ProjetBanque.Metier
{
    /// <summary>
    /// Types de comptes bancaires.
    /// </summary>
    public enum TypeCompte
    {
        Courant,
        Livret
    }

    /// <summary>
    /// Statut d'exécution d'une transaction.
    /// </summary>
    public enum Statut
    {
        OK,
        KO
    }

    /// <summary>
    /// Classe principale du système bancaire.
    /// </summary>
    public class Banque
    {
        private readonly Dictionary<int, Compte> comptes;

        private readonly Dictionary<string, Carte> cartes;



        public Banque()
        {
            comptes = new Dictionary<int, Compte>();

            cartes = new Dictionary<string, Carte>();

        }



        #region Chargement depuis les DTO


        /// Charge les cartes provenant du fichier CSV.
        public void ChargerCartes(List<CarteCsv> donnees)
        {
            foreach (CarteCsv ligne in donnees)
            {
                Carte carte =
                    new Carte(
                        ligne.NumeroCarte,
                        ligne.Plafond);

                AjouterCarte(carte);
            }
        }


        /// Charge les comptes provenant du fichier CSV.
        public void ChargerComptes(List<CompteCsv> donnees)
        {
            foreach (CompteCsv ligne in donnees)
            {
                Compte compte =
                    new Compte(
                        ligne.Identifiant,
                        ligne.NumeroCarte,
                        ligne.TypeCompte,
                        ligne.SoldeInitial);

                AjouterCompte(compte);
            }
        }


        /// Convertit un DTO en objet métier.
        public Transaction ConvertirTransaction(
            TransactionCsv ligne)
        {
            return new Transaction(
                ligne.Identifiant,
                ligne.Horodatage,
                ligne.Montant,
                ligne.Expediteur,
                ligne.Destinataire);
        }

        #endregion

        #region Gestion des cartes


        /// Ajoute une carte à la banque.
        public bool AjouterCarte(Carte carte)
        {
            if (carte == null)
                return false;

            if (cartes.ContainsKey(carte.NumeroCarte))
                return false;

            cartes.Add(
                carte.NumeroCarte,
                carte);
           
            return true;
        }


        /// Retourne une carte à partir de son numéro.
        public Carte ObtenirCarte(string numeroCarte)
        {
            if (numeroCarte == null)
                return null;

            cartes.TryGetValue(
                numeroCarte,
                out Carte carte);

            return carte;
        }


        #endregion



        #region Gestion des comptes

        /// Ajoute un compte à la banque.
        public bool AjouterCompte(Compte compte)
        {
            if (compte == null)
                return false;

            if (comptes.ContainsKey(compte.Identifiant))
                return false;

            Carte carte =
                ObtenirCarte(compte.NumeroCarte);

            // Un compte doit obligatoirement
            // être associé à une carte existante.
            if (carte == null)
                return false;

            comptes.Add(
                compte.Identifiant,
                compte);

            carte.AjouterCompte(compte);

            return true;
        }


        /// Recherche un compte par son identifiant.
        public Compte ObtenirCompte(int identifiant)
        {
            comptes.TryGetValue(
                identifiant,
                out Compte compte);

            return compte;
        }


        #endregion

        #region Vérifications métier


        /// Vérifie si deux comptes appartiennent
        /// à la même carte bancaire.
        private bool MemeCarte(
            Compte compte1,
            Compte compte2)
        {
            return compte1.NumeroCarte ==
                   compte2.NumeroCarte;
        }



        /// Vérifie si un transfert est autorisé.
        /// Même carte :
        /// toutes les opérations sont autorisées.
        /// Cartes différentes :
        /// uniquement entre deux comptes Courant.
        private bool TransfertAutorise(
            Compte expediteur,
            Compte destinataire)
        {
            if (MemeCarte(
                expediteur,
                destinataire))
            {
                return true;
            }

            return expediteur.Type ==
                   TypeCompte.Courant
                   &&
                   destinataire.Type ==
                   TypeCompte.Courant;
        }



        /// Vérifie que le plafond de la carte
        /// n'est pas dépassé.
        private bool PlafondRespecte(
            Compte compte,
            decimal montant,
            DateTime date)
        {
            Carte carte =
                ObtenirCarte(
                    compte.NumeroCarte);

            if (carte == null)
                return false;

            return carte.PlafondDisponible(
                montant,
                date);
        }


        #endregion

        #region Exécution des opérations


        /// Exécute un dépôt (expéditeur = 0).
        private bool ExecuterDepot(Transaction transaction)
        {
            Compte destinataire =
                ObtenirCompte(
                    transaction.Destinataire);

            if (destinataire == null)
                return false;

            return destinataire.Deposer(
                transaction.Montant);
        }



        /// Exécute un retrait (destinataire = 0).
        private bool ExecuterRetrait(Transaction transaction)
        {
            Compte expediteur =
                ObtenirCompte(
                    transaction.Expediteur);

            if (expediteur == null)
                return false;

            if (!PlafondRespecte(
                expediteur,
                transaction.Montant,
                transaction.Horodatage))
            {
                return false;
            }

            bool resultat =
                expediteur.Retirer(
                    transaction.Montant);

            if (resultat)
            {
                Carte carte =
                    ObtenirCarte(
                        expediteur.NumeroCarte);

                if (carte != null)
                {
                    carte.AjouterTransaction(
                        transaction);
                }
            }

            return resultat;
        }



        /// Exécute un transfert entre deux comptes.
        private bool ExecuterTransfert(Transaction transaction)
        {
            Compte expediteur =
                ObtenirCompte(
                    transaction.Expediteur);

            Compte destinataire =
                ObtenirCompte(
                    transaction.Destinataire);

            if (expediteur == null ||
                destinataire == null)
            {
                return false;
            }

            if (!TransfertAutorise(
                expediteur,
                destinataire))
            {
                return false;
            }

            if (!PlafondRespecte(
                expediteur,
                transaction.Montant,
                transaction.Horodatage))
            {
                return false;
            }

            bool resultat =
                expediteur.EffectuerTransfert(
                    destinataire,
                    transaction.Montant);

            if (resultat)
            {
                Carte carte =
                    ObtenirCarte(
                        expediteur.NumeroCarte);

                if (carte != null)
                {
                    carte.AjouterTransaction(
                        transaction);
                }
            }

            return resultat;
        }


        #endregion

        #region Traitement des transactions


        /// Exécute une transaction et retourne son statut.
        public Statut ExecuterTransaction(Transaction transaction)
        {
            if (transaction == null)
                return Statut.KO;


            bool resultat = false;

            // Les trois types d'opérations
            if (transaction.EstDepot())
            {
                resultat = ExecuterDepot(transaction);
            }
            else if (transaction.EstRetrait())
            {
                resultat = ExecuterRetrait(transaction);
            }
            else if (transaction.EstTransfert())
            {
                resultat = ExecuterTransfert(transaction);
            }

            transaction.Statut =
                resultat ? Statut.OK : Statut.KO;

            return transaction.Statut;
        }



        /// Exécute toutes les transactions dans l'ordre
        /// de déclaration et génère la liste des statuts.
        public List<StatutCsv> ExecuterTransactions(
            List<TransactionCsv> transactions)
        {
            List<StatutCsv> statuts =
                new List<StatutCsv>();

            foreach (TransactionCsv ligne in transactions)
            {
                Transaction transaction =
                    ConvertirTransaction(ligne);

                Statut statut =
                    ExecuterTransaction(transaction);

                statuts.Add(
                    new StatutCsv
                    {
                        Identifiant = transaction.Identifiant,
                        Statut = statut
                    });
            }

            return statuts;
        }


        #endregion



        #region Accesseurs


        /// Retourne tous les comptes.
        public Dictionary<int, Compte> Comptes
        {
            get
            {
                return comptes;
            }
        }



        /// Retourne toutes les cartes.
        public Dictionary<string, Carte> Cartes
        {
            get
            {
                return cartes;
            }
        }


        #endregion
    }
}




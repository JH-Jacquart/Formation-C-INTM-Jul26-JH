using Banque;
using System;
using System.Collections.Generic;

namespace ProjetBanque.Metier
{
    /// Classe principale du système bancaire.
    /// Elle gère les cartes, comptes et transactions.
    public class Banque
    {
        private readonly Dictionary<int, Compte> comptes;

        private readonly Dictionary<string, Carte> cartes;

        private readonly HashSet<int> transactionsTraitees;



        public Banque()
        {
            comptes = new Dictionary<int, Compte>();

            cartes = new Dictionary<string, Carte>();

            transactionsTraitees =
                new HashSet<int>();
        }



        #region Chargement depuis DTO


        /// Création des cartes depuis les données CSV.
        public void ChargerCartes(
            List<CarteCsv> donnees)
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


        /// Création des comptes depuis les données CSV.
        public void ChargerComptes(
            List<CompteCsv> donnees)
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


        /// Conversion DTO -> objet métier.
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



        #region Gestion cartes


        public bool AjouterCarte(
            Carte carte)
        {
            if (carte == null)
                return false;


            if (cartes.ContainsKey(
                carte.NumeroCarte))
            {
                return false;
            }


            cartes.Add(
                carte.NumeroCarte,
                carte);


            return true;
        }



        public Carte ObtenirCarte(
            string numeroCarte)
        {
            if (numeroCarte == null)
                return null;


            cartes.TryGetValue(
                numeroCarte,
                out Carte carte);


            return carte;
        }


        #endregion



        #region Gestion comptes


        public bool AjouterCompte(
            Compte compte)
        {
            if (compte == null)
                return false;


            if (comptes.ContainsKey(
                compte.Identifiant))
            {
                return false;
            }


            Carte carte =
                ObtenirCarte(
                    compte.NumeroCarte);


            // Un compte doit appartenir
            // à une carte existante.
            if (carte == null)
                return false;



            comptes.Add(
                compte.Identifiant,
                compte);



            carte.AjouterCompte(
                compte);


            return true;
        }



        public Compte ObtenirCompte(
            int identifiant)
        {
            comptes.TryGetValue(
                identifiant,
                out Compte compte);


            return compte;
        }


        #endregion



        #region Vérifications métier


        private bool MemeCarte(
            Compte compte1,
            Compte compte2)
        {
            return compte1.NumeroCarte ==
                   compte2.NumeroCarte;
        }



        /// Règles cartes :
        /// - même carte : autorisé
        /// - cartes différentes :
        ///   uniquement Courant -> Courant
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



        #region Exécution opérations


        private bool ExecuterDepot(
            Transaction transaction)
        {
            Compte destinataire =
                ObtenirCompte(
                    transaction.Destinataire);


            if (destinataire == null)
                return false;


            return destinataire.Deposer(
                transaction.Montant);
        }



        private bool ExecuterRetrait(
            Transaction transaction)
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



            return expediteur.Retirer(
                transaction.Montant);
        }



        private bool ExecuterTransfert(
            Transaction transaction)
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



            return expediteur.EffectuerTransfert(
                destinataire,
                transaction.Montant);
        }


        #endregion



        #region Traitement transactions


        public Statut ExecuterTransaction(
            Transaction transaction)
        {
            if (transaction == null)
                return Statut.KO;



            if (transactionsTraitees.Contains(
                transaction.Identifiant))
            {
                return Statut.KO;
            }



            bool resultat = false;



            if (transaction.EstDepot())
            {
                resultat =
                    ExecuterDepot(transaction);
            }
            else if (transaction.EstRetrait())
            {
                resultat =
                    ExecuterRetrait(transaction);
            }
            else if (transaction.EstTransfert())
            {
                resultat =
                    ExecuterTransfert(transaction);
            }



            if (resultat)
            {
                transaction.Statut =
                    Statut.OK;


                AjouterHistorique(
                    transaction);
            }
            else
            {
                transaction.Statut =
                    Statut.KO;
            }



            transactionsTraitees.Add(
                transaction.Identifiant);



            return transaction.Statut;
        }



        public List<StatutCsv> ExecuterTransactions(
            List<TransactionCsv> transactions)
        {
            List<StatutCsv> resultats =
                new List<StatutCsv>();



            foreach (TransactionCsv ligne in transactions)
            {
                Transaction transaction =
                    ConvertirTransaction(ligne);



                Statut statut =
                    ExecuterTransaction(transaction);



                resultats.Add(
                    new StatutCsv
                    {
                        Identifiant =
                            transaction.Identifiant,

                        Statut =
                            statut
                    });
            }



            return resultats;
        }


        #endregion



        #region Historique cartes


        private void AjouterHistorique(
            Transaction transaction)
        {
            if (transaction.Expediteur == 0)
                return;


            Compte compte =
                ObtenirCompte(
                    transaction.Expediteur);



            if (compte == null)
                return;



            Carte carte =
                ObtenirCarte(
                    compte.NumeroCarte);



            if (carte != null)
            {
                carte.AjouterTransaction(
                    transaction);
            }
        }


        #endregion



        #region Accesseurs


        public Dictionary<int, Compte> Comptes
        {
            get
            {
                return comptes;
            }
        }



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


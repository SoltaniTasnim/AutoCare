using System;
using System.Data;
using System.Data.SqlClient;
namespace AutoCare.DAL
{
    // Outils SQL communs. Les règles métier restent dans le DAO de chaque module.
    internal static class AtelierSql
    {
        internal static SqlParameter Parametre(string nom, object valeur)
        {
            return new SqlParameter(nom, valeur ?? DBNull.Value);
        }
        internal static SqlCommand Commande(SqlConnection connexion, SqlTransaction transaction, string sql, params SqlParameter[] parametres)
        {
            var commande = new SqlCommand(sql, connexion, transaction);
            commande.Parameters.AddRange(parametres);
            return commande;
        }
        internal static T TransactionGarage<T>(int utilisateur, Func<SqlConnection, SqlTransaction, T> action)
        {
            using (var connexion = Connexion.Creer())
            {
                connexion.Open();
                using (var transaction = connexion.BeginTransaction(IsolationLevel.Serializable))
                {
                    CompteDao.Session(connexion, transaction, utilisateur, true);
                    T resultat = action(connexion, transaction);
                    transaction.Commit();
                    return resultat;
                }
            }
        }
        internal static string Texte(string valeur, string nom, int maximum, bool requis = true)
        {
            valeur = (valeur ?? "").Trim();
            if ((requis && valeur.Length == 0) || valeur.Length > maximum)
            {
                throw new ArgumentException(nom + " : " + (requis ? "champ obligatoire, " : "") + maximum + " caractères maximum.");
            }
            return valeur;
        }
        internal static void VerifierUneLigne(int nombre, string message)
        {
            if (nombre != 1)
            {
                throw new InvalidOperationException(message);
            }
        }
        internal static void Journal(SqlConnection connexion, SqlTransaction transaction, int reparation, int auteur, string action, string commentaire)
        {
            using (var commande = Commande(connexion, transaction, @"
INSERT dbo.JournalReparation(IdReparation, IdAuteur, Action, Commentaire)
VALUES(@Reparation, @Auteur, @Action, @Commentaire);",
                Parametre("@Reparation", reparation), Parametre("@Auteur", auteur),
                Parametre("@Action", action), Parametre("@Commentaire", commentaire)))
            {
                commande.ExecuteNonQuery();
            }
        }
    }
}

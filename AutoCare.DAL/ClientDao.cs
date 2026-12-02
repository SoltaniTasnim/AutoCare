using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using AutoCare.Models;
namespace AutoCare.DAL
{
    public class ClientDao
    {
        public List<Client> Lister(string recherche = "", bool inclureArchives = false)
        {
            var resultat = new List<Client>();
            const string sql = @"SELECT IdClient,Nom,Prenom,Telephone,Email,Adresse,DateCreation,Actif,DateArchivage
FROM dbo.Client WHERE (@InclureArchives=1 OR Actif=1) AND (@Filtrer=0 OR Nom LIKE @Recherche OR Prenom LIKE @Recherche
OR Telephone LIKE @Recherche OR Email LIKE @Recherche OR (Nom+N' '+Prenom) LIKE @Recherche)
ORDER BY Nom,Prenom,IdClient;";
            using (var connexion = Connexion.Creer())
            using (var commande = new SqlCommand(sql, connexion))
            {
                commande.Parameters.Add("@InclureArchives", SqlDbType.Bit).Value = inclureArchives;
                recherche = (recherche ?? "").Trim();
                if (recherche.Length > 150)
                    throw new ArgumentException("Recherche limitée à 150 caractères.");
                string motif = recherche.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");
                commande.Parameters.Add("@Filtrer", SqlDbType.Bit).Value = recherche.Length > 0;
                commande.Parameters.Add("@Recherche", SqlDbType.NVarChar, 1000).Value = "%" + motif + "%";
                connexion.Open();
                using (var lecteur = commande.ExecuteReader())
                    while (lecteur.Read())
                        resultat.Add(new Client
                        {
                            IdClient = (int)lecteur["IdClient"],
                            Nom = (string)lecteur["Nom"],
                            Prenom = (string)lecteur["Prenom"],
                            Telephone = (string)lecteur["Telephone"],
                            Email = lecteur["Email"] == DBNull.Value ? "" : (string)lecteur["Email"],
                            Adresse = lecteur["Adresse"] == DBNull.Value ? "" : (string)lecteur["Adresse"],
                            DateCreation = (DateTime)lecteur["DateCreation"],
                            Actif = (bool)lecteur["Actif"],
                            DateArchivage = lecteur["DateArchivage"] == DBNull.Value ? (DateTime?)null : (DateTime)lecteur["DateArchivage"]
                        });
            }
            return resultat;
        }
        public int Ajouter(Client client)
        {
            const string sql = @"INSERT INTO dbo.Client(Nom,Prenom,Telephone,Email,Adresse)
OUTPUT INSERTED.IdClient VALUES(@Nom,@Prenom,@Telephone,@Email,@Adresse);";
            using (var connexion = Connexion.Creer())
            using (var commande = new SqlCommand(sql, connexion))
            {
                Parametres(commande, client);
                connexion.Open();
                client.IdClient = (int)commande.ExecuteScalar();
                return client.IdClient;
            }
        }
        public void Modifier(Client client)
        {
            const string sql = @"UPDATE dbo.Client SET Nom=@Nom,Prenom=@Prenom,Telephone=@Telephone,
Email=@Email,Adresse=@Adresse WHERE IdClient=@IdClient AND Actif=1;";
            using (var connexion = Connexion.Creer())
            using (var commande = new SqlCommand(sql, connexion))
            {
                Parametres(commande, client);
                commande.Parameters.Add("@IdClient", SqlDbType.Int).Value = client.IdClient;
                connexion.Open();
                if (commande.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("Ce client n'existe plus. Actualisez la liste.");
            }
        }
        // Compatibilité : supprimer une fiche signifie maintenant l'archiver.
        public void Supprimer(int idClient)
        {
            Archiver(idClient);
        }
        public void Archiver(int idClient)
        {
            using (var cn = Connexion.Creer())
            {
                cn.Open();
                using (var tr = cn.BeginTransaction(IsolationLevel.Serializable))
                {
                    using (var c = new SqlCommand("SELECT COUNT(*) FROM dbo.Client WITH(UPDLOCK,HOLDLOCK) WHERE IdClient=@Id AND Actif=1;", cn, tr))
                    {
                        c.Parameters.Add("@Id", SqlDbType.Int).Value = idClient;
                        if ((int)c.ExecuteScalar() != 1)
                            throw new InvalidOperationException("Client introuvable ou déjà archivé.");
                    }
                    using (var c = new SqlCommand("SELECT COUNT(*) FROM dbo.RendezVous WITH(UPDLOCK,HOLDLOCK) WHERE IdClient=@Id AND DateFin>SYSDATETIME() AND Statut IN(N'Demandé',N'Confirmé');", cn, tr))
                    {
                        c.Parameters.Add("@Id", SqlDbType.Int).Value = idClient;
                        if ((int)c.ExecuteScalar() > 0)
                            throw new InvalidOperationException("Annulez d'abord les rendez-vous à venir de ce client avant de l'archiver.");
                    }
                    using (var verification = new SqlCommand("SELECT COUNT(*) FROM dbo.Reparation WHERE IdClient=@Id AND Statut NOT IN(N'Livré',N'Annulé');", cn, tr))
                    {
                        verification.Parameters.Add("@Id", SqlDbType.Int).Value = idClient;
                        if ((int)verification.ExecuteScalar() > 0)
                            throw new InvalidOperationException("Clôturez ou annulez les réparations ouvertes avant d’archiver ce client.");
                    }
                    using (var c = new SqlCommand(@"UPDATE dbo.Client SET Actif=0,DateArchivage=SYSDATETIME() WHERE IdClient=@Id;
UPDATE dbo.Utilisateur SET Actif=0 WHERE IdClient=@Id AND Role=N'Client';
UPDATE dbo.ActivationCompte SET UtiliseUtc=SYSUTCDATETIME() WHERE IdClient=@Id AND UtiliseUtc IS NULL;", cn, tr))
                    {
                        c.Parameters.Add("@Id", SqlDbType.Int).Value = idClient;
                        c.ExecuteNonQuery();
                    }
                    tr.Commit();
                }
            }
        }
        public void Restaurer(int idClient)
        {
            using (var cn = Connexion.Creer())
            using (var c = new SqlCommand("UPDATE dbo.Client SET Actif=1,DateArchivage=NULL WHERE IdClient=@Id AND Actif=0;", cn))
            {
                c.Parameters.Add("@Id", SqlDbType.Int).Value = idClient;
                cn.Open();
                if (c.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("Ce client n'est pas archivé ou n'existe plus.");
            }
        }
        private static void Parametres(SqlCommand c, Client client)
        {
            Texte(c, "@Nom", client.Nom, 100);
            Texte(c, "@Prenom", client.Prenom, 100);
            Texte(c, "@Telephone", client.Telephone, 20);
            Texte(c, "@Email", client.Email, 150);
            Texte(c, "@Adresse", client.Adresse, 250);
        }
        private static void Texte(SqlCommand c, string nom, string valeur, int taille)
        {
            c.Parameters.Add(nom, SqlDbType.NVarChar, taille).Value = string.IsNullOrWhiteSpace(valeur) ? (object)DBNull.Value : valeur;
        }
    }
}

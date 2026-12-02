using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using AutoCare.Models;
namespace AutoCare.DAL
{
    public class DonneesConnexion
    {
        public int IdUtilisateur
        {
            get; set;
        }
        public string Hash
        {
            get; set;
        }
        public bool Actif
        {
            get; set;
        }
        public DateTime? BloqueJusquaUtc
        {
            get; set;
        }
    }
    public class CompteDao
    {
        internal static SqlCommand Cmd(SqlConnection cn, SqlTransaction tr, string sql)
        {
            var cmd = new SqlCommand(sql, cn, tr);
            return cmd;
        }
        internal static void P(SqlCommand c, string n, SqlDbType t, object v, int taille = 0)
        {
            var p = taille > 0 ? c.Parameters.Add(n, t, taille) : c.Parameters.Add(n, t);
            p.Value = v ?? DBNull.Value;
        }
        internal static SessionUtilisateur Session(SqlConnection cn, SqlTransaction tr, int id, bool garage = false)
        {
            using (var cmd = Cmd(cn, tr, "SELECT IdUtilisateur,Identifiant,NomAffiche,Role,IdClient FROM dbo.Utilisateur WHERE IdUtilisateur=@Id AND Actif=1 AND (IdClient IS NULL OR EXISTS(SELECT 1 FROM dbo.Client c WHERE c.IdClient=dbo.Utilisateur.IdClient AND c.Actif=1));"))
            {
                P(cmd, "@Id", SqlDbType.Int, id);
                using (var dr = cmd.ExecuteReader())
                {
                    if (!dr.Read())
                        throw new UnauthorizedAccessException("Votre session n'est plus active. Reconnectez-vous.");
                    var s = new SessionUtilisateur { IdUtilisateur = (int)dr[0], Identifiant = (string)dr[1], NomAffiche = (string)dr[2], Role = (string)dr[3], IdClient = dr[4] == DBNull.Value ? (int?)null : (int)dr[4] };
                    if (garage && !s.EstGarage)
                        throw new UnauthorizedAccessException("Cette action est réservée au garage.");
                    return s;
                }
            }
        }
        public SessionUtilisateur ChargerSession(int id)
        {
            using (var cn = Connexion.Creer())
            {
                cn.Open();
                return Session(cn, null, id);
            }
        }
        public bool PremierGarageRequis()
        {
            using (var cn = Connexion.Creer())
            using (var c = new SqlCommand("SELECT COUNT(*) FROM dbo.Utilisateur WHERE Role=N'Garage';", cn))
            {
                cn.Open();
                return (int)c.ExecuteScalar() == 0;
            }
        }
        public void CreerPremierGarage(string login, string nom, string hash)
        {
            using (var cn = Connexion.Creer())
            {
                cn.Open();
                using (var tr = cn.BeginTransaction(IsolationLevel.Serializable))
                {
                    using (var c = Cmd(cn, tr, "SELECT COUNT(*) FROM dbo.Utilisateur WITH(UPDLOCK,HOLDLOCK) WHERE Role=N'Garage';"))
                        if ((int)c.ExecuteScalar() > 0)
                            throw new InvalidOperationException("Le compte garage est déjà créé. Utilisez la connexion.");
                    Inserer(cn, tr, login, nom, hash, "Garage", null);
                    tr.Commit();
                }
            }
        }
        private static int Inserer(SqlConnection cn, SqlTransaction tr, string login, string nom, string hash, string role, int? client)
        {
            using (var c = Cmd(cn, tr, "INSERT dbo.Utilisateur(Identifiant,NomAffiche,MotDePasseHash,Role,IdClient) OUTPUT INSERTED.IdUtilisateur VALUES(@Login,@Nom,@Hash,@Role,@Client);"))
            {
                P(c, "@Login", SqlDbType.NVarChar, login, 100);
                P(c, "@Nom", SqlDbType.NVarChar, nom, 150);
                P(c, "@Hash", SqlDbType.NVarChar, hash, 512);
                P(c, "@Role", SqlDbType.NVarChar, role, 10);
                P(c, "@Client", SqlDbType.Int, client);
                return (int)c.ExecuteScalar();
            }
        }
        public DonneesConnexion ChercherConnexion(string login)
        {
            using (var cn = Connexion.Creer())
            using (var c = new SqlCommand("SELECT IdUtilisateur,MotDePasseHash,Actif,BloqueJusquaUtc FROM dbo.Utilisateur WHERE Identifiant=@Login;", cn))
            {
                P(c, "@Login", SqlDbType.NVarChar, login, 100);
                cn.Open();
                using (var dr = c.ExecuteReader())
                    return !dr.Read() ? null : new DonneesConnexion { IdUtilisateur = (int)dr[0], Hash = (string)dr[1], Actif = (bool)dr[2], BloqueJusquaUtc = dr[3] == DBNull.Value ? (DateTime?)null : (DateTime)dr[3] };
            }
        }
        public void EchecConnexion(int id)
        {
            using (var cn = Connexion.Creer())
            using (var c = new SqlCommand(@"UPDATE dbo.Utilisateur SET
BloqueJusquaUtc=CASE WHEN Echecs+1>=5 THEN DATEADD(minute,15,SYSUTCDATETIME()) ELSE BloqueJusquaUtc END,
Echecs=CASE WHEN Echecs+1>=5 THEN 0 ELSE Echecs+1 END WHERE IdUtilisateur=@Id;", cn))
            {
                P(c, "@Id", SqlDbType.Int, id);
                cn.Open();
                c.ExecuteNonQuery();
            }
        }
        public void ConnexionReussie(int id)
        {
            using (var cn = Connexion.Creer())
            using (var c = new SqlCommand("UPDATE dbo.Utilisateur SET Echecs=0,BloqueJusquaUtc=NULL,DerniereConnexionUtc=SYSUTCDATETIME() WHERE IdUtilisateur=@Id;", cn))
            {
                P(c, "@Id", SqlDbType.Int, id);
                cn.Open();
                c.ExecuteNonQuery();
            }
        }
        public void EmettreActivation(int auteur, int client, string hash)
        {
            using (var cn = Connexion.Creer())
            {
                cn.Open();
                using (var tr = cn.BeginTransaction(IsolationLevel.Serializable))
                {
                    Session(cn, tr, auteur, true);
                    using (var c = Cmd(cn, tr, "SELECT COUNT(*) FROM dbo.Client WHERE IdClient=@Client AND Actif=1;"))
                    {
                        P(c, "@Client", SqlDbType.Int, client);
                        if ((int)c.ExecuteScalar() != 1)
                            throw new ArgumentException("Choisissez un client existant.");
                    }
                    using (var c = Cmd(cn, tr, "SELECT COUNT(*) FROM dbo.Utilisateur WITH(UPDLOCK,HOLDLOCK) WHERE IdClient=@Client;"))
                    {
                        P(c, "@Client", SqlDbType.Int, client);
                        if ((int)c.ExecuteScalar() > 0)
                            throw new InvalidOperationException("Ce client possède déjà un compte. Vous pouvez le réactiver si nécessaire.");
                    }
                    using (var c = Cmd(cn, tr, @"UPDATE dbo.ActivationCompte SET UtiliseUtc=SYSUTCDATETIME() WHERE IdClient=@Client AND UtiliseUtc IS NULL;
INSERT dbo.ActivationCompte(IdClient,CodeHash,ExpirationUtc,IdEmetteur) VALUES(@Client,@Hash,DATEADD(hour,48,SYSUTCDATETIME()),@Auteur);"))
                    {
                        P(c, "@Client", SqlDbType.Int, client);
                        P(c, "@Hash", SqlDbType.Char, hash, 64);
                        P(c, "@Auteur", SqlDbType.Int, auteur);
                        c.ExecuteNonQuery();
                    }
                    tr.Commit();
                }
            }
        }
        public bool ActivationValide(int auteur, int client, string hash)
        {
            using (var cn = Connexion.Creer())
            {
                cn.Open();
                Session(cn, null, auteur, true);
                using (var c = Cmd(cn, null, "SELECT COUNT(*) FROM dbo.ActivationCompte a JOIN dbo.Client c ON c.IdClient=a.IdClient WHERE a.IdClient=@Client AND a.CodeHash=@Hash AND a.UtiliseUtc IS NULL AND a.ExpirationUtc>SYSUTCDATETIME() AND c.Actif=1;"))
                {
                    P(c, "@Client", SqlDbType.Int, client);
                    P(c, "@Hash", SqlDbType.Char, hash, 64);
                    return (int)c.ExecuteScalar() == 1;
                }
            }
        }
        public SessionUtilisateur Activer(string codeHash, string login, string passwordHash)
        {
            using (var connexion = Connexion.Creer())
            {
                connexion.Open();
                using (var transaction = connexion.BeginTransaction(IsolationLevel.Serializable))
                {
                    int client;
                    string nom;
                    bool codeUtilise;
                    bool codeExpire;
                    bool clientActif;
                    using (var commande = Cmd(connexion, transaction, @"
SELECT a.IdClient, c.Prenom+N' '+c.Nom, a.UtiliseUtc,
CASE WHEN a.ExpirationUtc<=SYSUTCDATETIME() THEN 1 ELSE 0 END, c.Actif
FROM dbo.ActivationCompte a WITH(UPDLOCK,HOLDLOCK)
JOIN dbo.Client c ON c.IdClient=a.IdClient WHERE a.CodeHash=@Hash;"))
                    {
                        P(commande, "@Hash", SqlDbType.Char, codeHash, 64);
                        using (var lecteur = commande.ExecuteReader())
                        {
                            if (!lecteur.Read())
                            {
                                throw new ArgumentException("Code inconnu. Copiez le dernier code reçu du garage dans Activer mon compte.");
                            }
                            client = (int)lecteur[0];
                            nom = (string)lecteur[1];
                            codeUtilise = lecteur[2] != DBNull.Value;
                            codeExpire = (int)lecteur[3] == 1;
                            clientActif = (bool)lecteur[4];
                        }
                    }
                    if (!clientActif)
                    {
                        throw new InvalidOperationException("La fiche client est archivée. Contactez le garage pour la restaurer.");
                    }
                    using (var verification = Cmd(connexion, transaction, "SELECT COUNT(*) FROM dbo.Utilisateur WHERE IdClient=@Client;"))
                    {
                        P(verification, "@Client", SqlDbType.Int, client);
                        if ((int)verification.ExecuteScalar() > 0)
                        {
                            throw new InvalidOperationException("Ce compte est déjà activé. Utilisez Connexion avec l’identifiant et le mot de passe choisis lors de l’activation.");
                        }
                    }
                    if (codeUtilise)
                    {
                        throw new ArgumentException("Ce code n’est plus valable. Utilisez le dernier code reçu ; une nouvelle émission invalide le précédent.");
                    }
                    if (codeExpire)
                    {
                        throw new ArgumentException("Ce code a expiré après 48 heures. Demandez un nouveau code au garage.");
                    }
                    int utilisateur = Inserer(connexion, transaction, login, nom, passwordHash, "Client", client);
                    using (var commande = Cmd(connexion, transaction, "UPDATE dbo.ActivationCompte SET UtiliseUtc=SYSUTCDATETIME() WHERE CodeHash=@Hash;"))
                    {
                        P(commande, "@Hash", SqlDbType.Char, codeHash, 64);
                        commande.ExecuteNonQuery();
                    }
                    // Le code prouve l’invitation et le client vient de choisir son mot de passe.
                    // La session n’est retournée qu’après validation de toute la transaction.
                    SessionUtilisateur session = Session(connexion, transaction, utilisateur);
                    transaction.Commit();
                    return session;
                }
            }
        }
        public List<CompteClient> ListerComptesClients(int auteur)
        {
            var result = new List<CompteClient>();
            using (var cn = Connexion.Creer())
            {
                cn.Open();
                Session(cn, null, auteur, true);
                using (var c = Cmd(cn, null, "SELECT u.IdUtilisateur,u.IdClient,c.Prenom+N' '+c.Nom,u.Identifiant,u.Actif FROM dbo.Utilisateur u JOIN dbo.Client c ON c.IdClient=u.IdClient WHERE u.Role=N'Client' ORDER BY c.Nom,c.Prenom;"))
                using (var dr = c.ExecuteReader())
                    while (dr.Read())
                        result.Add(new CompteClient { IdUtilisateur = (int)dr[0], IdClient = (int)dr[1], Client = (string)dr[2], Identifiant = (string)dr[3], Actif = (bool)dr[4] });
            }
            return result;
        }
        public void ChangerEtat(int auteur, int compte, bool actif)
        {
            using (var cn = Connexion.Creer())
            {
                cn.Open();
                Session(cn, null, auteur, true);
                using (var c = Cmd(cn, null, "UPDATE dbo.Utilisateur SET Actif=@Actif WHERE IdUtilisateur=@Id AND Role=N'Client' AND (@Actif=0 OR EXISTS(SELECT 1 FROM dbo.Client c WHERE c.IdClient=dbo.Utilisateur.IdClient AND c.Actif=1));"))
                {
                    P(c, "@Actif", SqlDbType.Bit, actif);
                    P(c, "@Id", SqlDbType.Int, compte);
                    if (c.ExecuteNonQuery() != 1)
                        throw new ArgumentException("Compte introuvable ou client archivé. Restaurez d’abord sa fiche dans Clients.");
                }
            }
        }
        public List<Vehicule> VehiculesAutorises(int id)
        {
            SessionUtilisateur s;
            using (var cn = Connexion.Creer())
            {
                cn.Open();
                s = Session(cn, null, id);
            }
            return new VehiculeDao().Lister("", s.EstGarage ? (int?)null : s.IdClient);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using AutoCare.Models;
namespace AutoCare.DAL
{
    public class VehiculeDao
    {
        public List<Vehicule> Lister(string recherche = "", int? idClient = null, bool inclureArchives = false)
        {
            var result = new List<Vehicule>();
            const string sql = @"SELECT v.IdVehicule,v.Immatriculation,v.Marque,v.Modele,v.Annee,v.Motorisation,
v.Kilometrage,v.IdClient,v.DateCreation,v.Actif,v.DateArchivage,c.Actif AS ProprietaireActif,c.Prenom+N' '+c.Nom AS Proprietaire
FROM dbo.Vehicule v INNER JOIN dbo.Client c ON v.IdClient=c.IdClient
WHERE (@Archives=1 OR (v.Actif=1 AND c.Actif=1)) AND (@IdClient IS NULL OR v.IdClient=@IdClient) AND (@Filtrer=0 OR v.Immatriculation LIKE @Plaque
OR v.Marque LIKE @Recherche OR v.Modele LIKE @Recherche OR c.Nom LIKE @Recherche OR c.Prenom LIKE @Recherche
OR (c.Prenom+N' '+c.Nom) LIKE @Recherche) ORDER BY v.DateCreation DESC,v.IdVehicule DESC;";
            using (var cn = Connexion.Creer())
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.Add("@Archives", SqlDbType.Bit).Value = inclureArchives;
                recherche = (recherche ?? "").Trim();
                if (recherche.Length > 150)
                    throw new ArgumentException("Recherche limitée à 150 caractères.");
                cmd.Parameters.Add("@IdClient", SqlDbType.Int).Value = (object)idClient ?? DBNull.Value;
                cmd.Parameters.Add("@Filtrer", SqlDbType.Bit).Value = recherche.Length > 0;
                cmd.Parameters.Add("@Recherche", SqlDbType.NVarChar, 1000).Value = "%" + Echapper(recherche) + "%";
                string plaque = System.Text.RegularExpressions.Regex.Replace(recherche.ToUpperInvariant(), @"[\s-]+", "");
                cmd.Parameters.Add("@Plaque", SqlDbType.NVarChar, 1000).Value = "%" + Echapper(plaque.Length > 0 ? plaque : recherche) + "%";
                cn.Open();
                using (var dr = cmd.ExecuteReader())
                    while (dr.Read())
                        result.Add(new Vehicule
                        {
                            IdVehicule = (int)dr["IdVehicule"],
                            Actif = (bool)dr["Actif"],
                            ProprietaireActif = (bool)dr["ProprietaireActif"],
                            DateArchivage = dr["DateArchivage"] == DBNull.Value ? (DateTime?)null : (DateTime)dr["DateArchivage"],
                            Immatriculation = (string)dr["Immatriculation"],
                            Marque = (string)dr["Marque"],
                            Modele = (string)dr["Modele"],
                            Annee = (int)dr["Annee"],
                            Motorisation = (string)dr["Motorisation"],
                            Kilometrage = (int)dr["Kilometrage"],
                            IdClient = (int)dr["IdClient"],
                            Proprietaire = (string)dr["Proprietaire"],
                            DateCreation = (DateTime)dr["DateCreation"]
                        });
            }
            return result;
        }
        private static string Echapper(string s)
        {
            return s.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");
        }
        public int Ajouter(Vehicule v)
        {
            const string sql = @"INSERT INTO dbo.Vehicule(Immatriculation,Marque,Modele,Annee,Motorisation,Kilometrage,IdClient)
OUTPUT INSERTED.IdVehicule SELECT @Immatriculation,@Marque,@Modele,@Annee,@Motorisation,@Kilometrage,@IdClient FROM dbo.Client WHERE IdClient=@IdClient AND Actif=1;";
            using (var cn = Connexion.Creer())
            using (var cmd = new SqlCommand(sql, cn))
            {
                Parametres(cmd, v);
                cn.Open();
                var id = cmd.ExecuteScalar();
                if (id == null)
                    throw new InvalidOperationException("Choisissez un propriétaire actif.");
                v.IdVehicule = (int)id;
                return v.IdVehicule;
            }
        }
        public void Modifier(Vehicule v)
        {
            const string sql = @"UPDATE dbo.Vehicule SET Immatriculation=@Immatriculation,Marque=@Marque,
Modele=@Modele,Annee=@Annee,Motorisation=@Motorisation,Kilometrage=@Kilometrage,IdClient=@IdClient WHERE IdVehicule=@IdVehicule AND Actif=1 AND EXISTS(SELECT 1 FROM dbo.Client c WHERE c.IdClient=@IdClient AND c.Actif=1) AND EXISTS(SELECT 1 FROM dbo.Client c WHERE c.IdClient=dbo.Vehicule.IdClient AND c.Actif=1);";
            using (var cn = Connexion.Creer())
            using (var cmd = new SqlCommand(sql, cn))
            {
                Parametres(cmd, v);
                cmd.Parameters.Add("@IdVehicule", SqlDbType.Int).Value = v.IdVehicule;
                cn.Open();
                if (cmd.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("Ce véhicule n'existe plus. Actualisez la liste.");
            }
        }
        // Conservée pour les anciens appels : aucune suppression physique de véhicule.
        public void Supprimer(int id)
        {
            Archiver(id);
        }

        public void Archiver(int id)
        {
            using (var connexion = Connexion.Creer())
            {
                connexion.Open();
                using (var transaction = connexion.BeginTransaction(IsolationLevel.Serializable))
                {
                    using (var verification = new SqlCommand(@"SELECT COUNT(*) FROM dbo.RendezVous
WHERE IdVehicule=@Id AND DateFin>SYSDATETIME() AND Statut IN(N'Demandé',N'Confirmé');", connexion, transaction))
                    {
                        verification.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                        if ((int)verification.ExecuteScalar() > 0)
                        {
                            throw new InvalidOperationException("Annulez les rendez-vous en cours ou à venir avant d’archiver ce véhicule.");
                        }
                    }
                    using (var verification = new SqlCommand("SELECT COUNT(*) FROM dbo.Reparation WHERE IdVehicule=@Id AND Statut NOT IN(N'Livré',N'Annulé');", connexion, transaction))
                    {
                        verification.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                        if ((int)verification.ExecuteScalar() > 0)
                        {
                            throw new InvalidOperationException("Clôturez ou annulez la réparation ouverte avant d’archiver ce véhicule.");
                        }
                    }
                    using (var commande = new SqlCommand("UPDATE dbo.Vehicule SET Actif=0,DateArchivage=SYSDATETIME() WHERE IdVehicule=@Id AND Actif=1;", connexion, transaction))
                    {
                        commande.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                        if (commande.ExecuteNonQuery() != 1)
                        {
                            throw new InvalidOperationException("Véhicule introuvable ou déjà archivé.");
                        }
                    }
                    transaction.Commit();
                }
            }
        }
        public void Restaurer(int id)
        {
            using (var connexion = Connexion.Creer())
            using (var commande = new SqlCommand(@"UPDATE dbo.Vehicule SET Actif=1,DateArchivage=NULL
WHERE IdVehicule=@Id AND Actif=0 AND EXISTS(SELECT 1 FROM dbo.Client c WHERE c.IdClient=dbo.Vehicule.IdClient AND c.Actif=1);", connexion))
            {
                commande.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                connexion.Open();
                if (commande.ExecuteNonQuery() != 1)
                {
                    throw new InvalidOperationException("Restaurez d’abord le propriétaire du véhicule, ou actualisez la liste.");
                }
            }
        }
        private static void Parametres(SqlCommand c, Vehicule v)
        {
            c.Parameters.Add("@Immatriculation", SqlDbType.NVarChar, 20).Value = v.Immatriculation;
            c.Parameters.Add("@Marque", SqlDbType.NVarChar, 60).Value = v.Marque;
            c.Parameters.Add("@Modele", SqlDbType.NVarChar, 80).Value = v.Modele;
            c.Parameters.Add("@Annee", SqlDbType.Int).Value = v.Annee;
            c.Parameters.Add("@Motorisation", SqlDbType.NVarChar, 30).Value = v.Motorisation;
            c.Parameters.Add("@Kilometrage", SqlDbType.Int).Value = v.Kilometrage;
            c.Parameters.Add("@IdClient", SqlDbType.Int).Value = v.IdClient;
        }
    }
}

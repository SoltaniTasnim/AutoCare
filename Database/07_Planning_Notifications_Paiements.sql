USE AutoCareDB;
GO
SET XACT_ABORT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;
GO
IF COL_LENGTH(N'dbo.RendezVous',N'IdMecanicien') IS NULL
    ALTER TABLE dbo.RendezVous ADD IdMecanicien INT NULL CONSTRAINT FK_Rdv_Mecanicien REFERENCES dbo.Mecanicien(IdMecanicien);
IF COL_LENGTH(N'dbo.Reparation',N'IdRendezVous') IS NULL
    ALTER TABLE dbo.Reparation ADD IdRendezVous INT NULL CONSTRAINT FK_Reparation_Rdv REFERENCES dbo.RendezVous(IdRendezVous);
GO
IF EXISTS(SELECT 1 FROM sys.check_constraints WHERE name=N'CK_Rdv_Statut' AND parent_object_id=OBJECT_ID(N'dbo.RendezVous'))
    ALTER TABLE dbo.RendezVous DROP CONSTRAINT CK_Rdv_Statut;
ALTER TABLE dbo.RendezVous WITH CHECK ADD CONSTRAINT CK_Rdv_Statut
    CHECK(Statut IN(N'Demandé',N'Confirmé',N'Reçu',N'Refusé',N'Annulé'));
IF EXISTS(SELECT 1 FROM sys.check_constraints WHERE name=N'CK_Facture_Statut' AND parent_object_id=OBJECT_ID(N'dbo.Facture'))
    ALTER TABLE dbo.Facture DROP CONSTRAINT CK_Facture_Statut;
ALTER TABLE dbo.Facture WITH CHECK ADD CONSTRAINT CK_Facture_Statut
    CHECK(Statut IN(N'Non réglée',N'Partiellement réglée',N'Payée'));
GO
IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE name=N'UX_Reparation_Rdv' AND object_id=OBJECT_ID(N'dbo.Reparation'))
    CREATE UNIQUE INDEX UX_Reparation_Rdv ON dbo.Reparation(IdRendezVous) WHERE IdRendezVous IS NOT NULL;
IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE name=N'IX_Rdv_Mecanicien' AND object_id=OBJECT_ID(N'dbo.RendezVous'))
    CREATE INDEX IX_Rdv_Mecanicien ON dbo.RendezVous(IdMecanicien,DateDebut,DateFin,Statut);
IF OBJECT_ID(N'dbo.IndisponibiliteMecanicien',N'U') IS NULL
CREATE TABLE dbo.IndisponibiliteMecanicien(
    IdIndisponibilite INT IDENTITY PRIMARY KEY,
    IdMecanicien INT NOT NULL REFERENCES dbo.Mecanicien(IdMecanicien),
    DateDebut DATETIME2 NOT NULL, DateFin DATETIME2 NOT NULL,
    Motif NVARCHAR(250) NOT NULL, Actif BIT NOT NULL DEFAULT(1),
    IdAuteur INT NOT NULL REFERENCES dbo.Utilisateur(IdUtilisateur), DateRetraitUtc DATETIME2 NULL,
    CONSTRAINT CK_Indisponibilite_Periode CHECK(DateFin>DateDebut)
);
GO
IF OBJECT_ID(N'dbo.Paiement',N'U') IS NULL
CREATE TABLE dbo.Paiement(
    IdPaiement INT IDENTITY PRIMARY KEY,
    IdDevis INT NOT NULL REFERENCES dbo.Devis(IdDevis),
    Montant DECIMAL(18,3) NOT NULL CHECK(Montant>0),
    Mode NVARCHAR(20) NOT NULL, Reference NVARCHAR(100) NOT NULL DEFAULT(N''),
    DatePaiement DATETIME2 NOT NULL DEFAULT(SYSDATETIME()),
    IdAuteur INT NULL REFERENCES dbo.Utilisateur(IdUtilisateur),
    CleOperation UNIQUEIDENTIFIER NOT NULL DEFAULT(NEWID()) UNIQUE,
    Actif BIT NOT NULL DEFAULT(1), DateAnnulation DATETIME2 NULL,
    MotifAnnulation NVARCHAR(250) NULL, IdAnnulateur INT NULL REFERENCES dbo.Utilisateur(IdUtilisateur),
    CONSTRAINT CK_Paiement_Mode CHECK(Mode IN(N'Espèces',N'Carte',N'Virement',N'Chèque',N'Reprise'))
);
IF OBJECT_ID(N'dbo.MigrationAutoCare',N'U') IS NULL
CREATE TABLE dbo.MigrationAutoCare(Nom NVARCHAR(100) PRIMARY KEY,DateApplicationUtc DATETIME2 NOT NULL DEFAULT(SYSUTCDATETIME()));
GO
-- Reprise unique des règlements intégraux de la version précédente, sans modifier leurs montants.
BEGIN TRANSACTION;
IF NOT EXISTS(SELECT 1 FROM dbo.MigrationAutoCare WITH(UPDLOCK,HOLDLOCK) WHERE Nom=N'07_Reprise_Paiements')
BEGIN
    INSERT dbo.Paiement(IdDevis,Montant,Mode,Reference,DatePaiement,IdAuteur)
    SELECT f.IdDevis,d.TotalTTC,N'Reprise',N'Règlement intégral enregistré avant la migration 07',
        ISNULL(f.DateReglement,f.DateCreation),(SELECT TOP(1) IdUtilisateur FROM dbo.Utilisateur WHERE Role=N'Garage' ORDER BY IdUtilisateur)
    FROM dbo.Facture f JOIN dbo.Devis d ON d.IdDevis=f.IdDevis
    WHERE f.Statut=N'Payée' AND d.TotalTTC>0 AND NOT EXISTS(SELECT 1 FROM dbo.Paiement p WHERE p.IdDevis=f.IdDevis);
    INSERT dbo.MigrationAutoCare(Nom) VALUES(N'07_Reprise_Paiements');
END;
COMMIT;
GO
IF OBJECT_ID(N'dbo.NotificationEmail',N'U') IS NULL
CREATE TABLE dbo.NotificationEmail(
    IdNotification INT IDENTITY PRIMARY KEY,
    IdReparation INT NOT NULL REFERENCES dbo.Reparation(IdReparation),
    IdDevis INT NULL REFERENCES dbo.Devis(IdDevis),
    CleEvenement NVARCHAR(100) NOT NULL UNIQUE,
    TypeNotification NVARCHAR(30) NOT NULL,
    Destinataire NVARCHAR(150) NOT NULL DEFAULT(N''),
    Sujet NVARCHAR(200) NOT NULL, Corps NVARCHAR(MAX) NOT NULL,
    Etat NVARCHAR(20) NOT NULL DEFAULT(N'En attente'),
    DateCreationUtc DATETIME2 NOT NULL DEFAULT(SYSUTCDATETIME()),
    DateTentativeUtc DATETIME2 NULL, DateEnvoiUtc DATETIME2 NULL,
    Tentatives INT NOT NULL DEFAULT(0), DerniereErreur NVARCHAR(500) NOT NULL DEFAULT(N''),
    JetonEnvoi UNIQUEIDENTIFIER NULL,
    CONSTRAINT CK_Notification_Etat CHECK(Etat IN(N'En attente',N'En cours',N'Envoyé',N'Échec'))
);
GO

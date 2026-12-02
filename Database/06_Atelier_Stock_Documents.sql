USE AutoCareDB;
GO
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO
IF COL_LENGTH(N'dbo.Vehicule', N'Actif') IS NULL
    ALTER TABLE dbo.Vehicule ADD Actif BIT NOT NULL CONSTRAINT DF_Vehicule_Actif DEFAULT(1) WITH VALUES;
IF COL_LENGTH(N'dbo.Vehicule', N'DateArchivage') IS NULL
    ALTER TABLE dbo.Vehicule ADD DateArchivage DATETIME2 NULL;
GO
IF OBJECT_ID(N'dbo.Mecanicien', N'U') IS NULL
CREATE TABLE dbo.Mecanicien (
    IdMecanicien INT IDENTITY PRIMARY KEY,
    Nom NVARCHAR(100) NOT NULL, Prenom NVARCHAR(100) NOT NULL,
    Telephone NVARCHAR(20) NOT NULL, Specialite NVARCHAR(100) NOT NULL,
    Actif BIT NOT NULL DEFAULT(1), DateArchivage DATETIME2 NULL
);
IF OBJECT_ID(N'dbo.Piece', N'U') IS NULL
CREATE TABLE dbo.Piece (
    IdPiece INT IDENTITY PRIMARY KEY,
    Reference NVARCHAR(50) NOT NULL UNIQUE, Designation NVARCHAR(150) NOT NULL,
    PrixVente DECIMAL(18,3) NOT NULL CHECK(PrixVente >= 0),
    Stock INT NOT NULL DEFAULT(0) CHECK(Stock >= 0),
    SeuilAlerte INT NOT NULL DEFAULT(2) CHECK(SeuilAlerte >= 0),
    Actif BIT NOT NULL DEFAULT(1), DateArchivage DATETIME2 NULL
);
GO
IF OBJECT_ID(N'dbo.Reparation', N'U') IS NULL
CREATE TABLE dbo.Reparation (
    IdReparation INT IDENTITY PRIMARY KEY,
    IdVehicule INT NOT NULL REFERENCES dbo.Vehicule(IdVehicule),
    IdClient INT NOT NULL REFERENCES dbo.Client(IdClient),
    IdMecanicien INT NULL REFERENCES dbo.Mecanicien(IdMecanicien),
    Symptomes NVARCHAR(1000) NOT NULL, Diagnostic NVARCHAR(2000) NOT NULL DEFAULT(N''),
    Statut NVARCHAR(20) NOT NULL DEFAULT(N'Reçu'),
    DateCreation DATETIME2 NOT NULL DEFAULT(SYSDATETIME()),
    Actif BIT NOT NULL DEFAULT(1), DateArchivage DATETIME2 NULL,
    CONSTRAINT CK_Reparation_Statut CHECK(Statut IN(N'Reçu',N'Diagnostic',N'En cours',N'Prêt',N'Livré',N'Annulé'))
);
IF OBJECT_ID(N'dbo.ReparationLigne', N'U') IS NULL
CREATE TABLE dbo.ReparationLigne (
    IdLigne INT IDENTITY PRIMARY KEY,
    IdReparation INT NOT NULL REFERENCES dbo.Reparation(IdReparation),
    IdPiece INT NULL REFERENCES dbo.Piece(IdPiece),
    Designation NVARCHAR(150) NOT NULL,
    Quantite DECIMAL(18,3) NOT NULL CHECK(Quantite > 0),
    PrixUnitaire DECIMAL(18,3) NOT NULL CHECK(PrixUnitaire >= 0),
    Actif BIT NOT NULL DEFAULT(1), DateRetrait DATETIME2 NULL
);
IF OBJECT_ID(N'dbo.JournalReparation', N'U') IS NULL
CREATE TABLE dbo.JournalReparation (
    IdJournal INT IDENTITY PRIMARY KEY,
    IdReparation INT NOT NULL REFERENCES dbo.Reparation(IdReparation),
    IdAuteur INT NOT NULL REFERENCES dbo.Utilisateur(IdUtilisateur),
    Action NVARCHAR(60) NOT NULL, Commentaire NVARCHAR(2000) NOT NULL,
    DateAction DATETIME2 NOT NULL DEFAULT(SYSDATETIME())
);
IF OBJECT_ID(N'dbo.MouvementStock', N'U') IS NULL
CREATE TABLE dbo.MouvementStock (
    IdMouvement INT IDENTITY PRIMARY KEY,
    IdPiece INT NOT NULL REFERENCES dbo.Piece(IdPiece),
    IdReparation INT NULL REFERENCES dbo.Reparation(IdReparation),
    IdAuteur INT NOT NULL REFERENCES dbo.Utilisateur(IdUtilisateur),
    Variation INT NOT NULL CHECK(Variation <> 0),
    Motif NVARCHAR(250) NOT NULL,
    DateAction DATETIME2 NOT NULL DEFAULT(SYSDATETIME())
);
GO
IF OBJECT_ID(N'dbo.Devis', N'U') IS NULL
CREATE TABLE dbo.Devis (
    IdDevis INT IDENTITY PRIMARY KEY,
    IdReparation INT NOT NULL REFERENCES dbo.Reparation(IdReparation),
    DateCreation DATETIME2 NOT NULL DEFAULT(SYSDATETIME()),
    NomClient NVARCHAR(201) NOT NULL, Immatriculation NVARCHAR(30) NOT NULL,
    TotalHT DECIMAL(18,3) NOT NULL CHECK(TotalHT >= 0),
    TauxTVA DECIMAL(5,2) NOT NULL CHECK(TauxTVA BETWEEN 0 AND 100),
    MontantTVA DECIMAL(18,3) NOT NULL, TotalTTC DECIMAL(18,3) NOT NULL,
    Statut NVARCHAR(20) NOT NULL DEFAULT(N'En attente'),
    DateDecision DATETIME2 NULL, IdDecideur INT NULL REFERENCES dbo.Utilisateur(IdUtilisateur),
    CONSTRAINT CK_Devis_Statut CHECK(Statut IN(N'En attente',N'Accepté',N'Refusé'))
);
IF OBJECT_ID(N'dbo.DevisLigne', N'U') IS NULL
CREATE TABLE dbo.DevisLigne (
    IdLigne INT IDENTITY PRIMARY KEY, IdDevis INT NOT NULL REFERENCES dbo.Devis(IdDevis),
    TypeLigne NVARCHAR(20) NOT NULL, Designation NVARCHAR(150) NOT NULL,
    Quantite DECIMAL(18,3) NOT NULL, PrixUnitaire DECIMAL(18,3) NOT NULL
);
IF OBJECT_ID(N'dbo.Facture', N'U') IS NULL
CREATE TABLE dbo.Facture (
    IdFacture INT IDENTITY PRIMARY KEY,
    IdDevis INT NOT NULL UNIQUE REFERENCES dbo.Devis(IdDevis),
    DateCreation DATETIME2 NOT NULL DEFAULT(SYSDATETIME()),
    Statut NVARCHAR(20) NOT NULL DEFAULT(N'Non réglée'), DateReglement DATETIME2 NULL,
    CONSTRAINT CK_Facture_Statut CHECK(Statut IN(N'Non réglée',N'Payée'))
);
GO
IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE name=N'IX_Reparation_Vehicule' AND object_id=OBJECT_ID(N'dbo.Reparation'))
    CREATE INDEX IX_Reparation_Vehicule ON dbo.Reparation(IdVehicule,Statut,Actif);
IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE name=N'IX_Devis_Reparation' AND object_id=OBJECT_ID(N'dbo.Devis'))
    CREATE INDEX IX_Devis_Reparation ON dbo.Devis(IdReparation,Statut);
GO

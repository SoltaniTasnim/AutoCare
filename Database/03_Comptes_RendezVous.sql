SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;
USE AutoCareDB;
GO
IF OBJECT_ID(N'dbo.Utilisateur',N'U') IS NULL
BEGIN
 CREATE TABLE dbo.Utilisateur(
  IdUtilisateur INT IDENTITY PRIMARY KEY, Identifiant NVARCHAR(100) NOT NULL UNIQUE,
  NomAffiche NVARCHAR(150) NOT NULL, MotDePasseHash NVARCHAR(512) NOT NULL,
  Role NVARCHAR(10) NOT NULL, IdClient INT NULL REFERENCES dbo.Client(IdClient), Actif BIT NOT NULL DEFAULT 1,
  Echecs INT NOT NULL DEFAULT 0, BloqueJusquaUtc DATETIME2 NULL, DerniereConnexionUtc DATETIME2 NULL,
  DateCreationUtc DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
  CONSTRAINT CK_Utilisateur_Role CHECK ((Role=N'Garage' AND IdClient IS NULL) OR (Role=N'Client' AND IdClient IS NOT NULL)));

END;
GO
IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.Utilisateur') AND name=N'UX_Utilisateur_Client')
 CREATE UNIQUE INDEX UX_Utilisateur_Client ON dbo.Utilisateur(IdClient) WHERE IdClient IS NOT NULL;
GO
IF OBJECT_ID(N'dbo.ActivationCompte',N'U') IS NULL
 CREATE TABLE dbo.ActivationCompte(
  IdActivation INT IDENTITY PRIMARY KEY, IdClient INT NOT NULL REFERENCES dbo.Client(IdClient),
  CodeHash CHAR(64) NOT NULL UNIQUE, ExpirationUtc DATETIME2 NOT NULL, UtiliseUtc DATETIME2 NULL,
  IdEmetteur INT NOT NULL REFERENCES dbo.Utilisateur(IdUtilisateur));
GO
IF OBJECT_ID(N'dbo.RendezVous',N'U') IS NULL
BEGIN
 CREATE TABLE dbo.RendezVous(
  IdRendezVous INT IDENTITY PRIMARY KEY, IdVehicule INT NOT NULL REFERENCES dbo.Vehicule(IdVehicule),
  IdClient INT NOT NULL CONSTRAINT FK_RendezVous_Client REFERENCES dbo.Client(IdClient),
  DateDebut DATETIME2(0) NOT NULL, DateFin DATETIME2(0) NOT NULL,
  Motif NVARCHAR(500) NOT NULL, Statut NVARCHAR(15) NOT NULL DEFAULT N'Demandé', NoteGarage NVARCHAR(1000) NULL,
  DateCreation DATETIME2 NOT NULL DEFAULT SYSDATETIME(), IdCreateur INT NOT NULL REFERENCES dbo.Utilisateur(IdUtilisateur),
  CONSTRAINT CK_Rdv_Periode CHECK(DateFin> DateDebut),
  CONSTRAINT CK_Rdv_Statut CHECK(Statut IN(N'Demandé',N'Confirmé',N'Refusé',N'Annulé')));
 CREATE INDEX IX_Rdv_Planning ON dbo.RendezVous(DateDebut,DateFin,Statut);
 CREATE INDEX IX_Rdv_Vehicule ON dbo.RendezVous(IdVehicule);
END;
GO
IF OBJECT_ID(N'dbo.JournalRendezVous',N'U') IS NULL
 CREATE TABLE dbo.JournalRendezVous(
  IdJournal INT IDENTITY PRIMARY KEY, IdRendezVous INT NOT NULL REFERENCES dbo.RendezVous(IdRendezVous),
  DateAction DATETIME2 NOT NULL DEFAULT SYSDATETIME(), Action NVARCHAR(30) NOT NULL,
  Commentaire NVARCHAR(1000) NULL, IdAuteur INT NOT NULL REFERENCES dbo.Utilisateur(IdUtilisateur));
GO

USE AutoCareDB;
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF COL_LENGTH('dbo.Reparation','KilometrageReception') IS NULL
    ALTER TABLE dbo.Reparation ADD KilometrageReception INT NULL CHECK(KilometrageReception>=0);
IF COL_LENGTH('dbo.Devis','IdDevisParent') IS NULL
    ALTER TABLE dbo.Devis ADD IdDevisParent INT NULL REFERENCES dbo.Devis(IdDevis), MotifComplement NVARCHAR(1000) NOT NULL DEFAULT(N'');
IF COL_LENGTH('dbo.DevisLigne','IdPiece') IS NULL
    ALTER TABLE dbo.DevisLigne ADD IdPiece INT NULL REFERENCES dbo.Piece(IdPiece);
IF OBJECT_ID('dbo.PhotoReception','U') IS NULL
CREATE TABLE dbo.PhotoReception(
    IdPhoto INT IDENTITY PRIMARY KEY,
    IdReparation INT NOT NULL REFERENCES dbo.Reparation(IdReparation),
    Legende NVARCHAR(200) NOT NULL,
    ImagePng VARBINARY(MAX) NOT NULL CHECK(DATALENGTH(ImagePng) BETWEEN 8 AND 4194304),
    IdAuteur INT NOT NULL REFERENCES dbo.Utilisateur(IdUtilisateur),
    DateAjout DATETIME2 NOT NULL DEFAULT(SYSDATETIME()),
    Actif BIT NOT NULL DEFAULT(1), MotifArchivage NVARCHAR(300) NOT NULL DEFAULT(N'')
);
IF OBJECT_ID('dbo.RappelEntretien','U') IS NULL
CREATE TABLE dbo.RappelEntretien(
    IdRappel INT IDENTITY PRIMARY KEY,
    IdVehicule INT NOT NULL REFERENCES dbo.Vehicule(IdVehicule),
    IdClient INT NOT NULL REFERENCES dbo.Client(IdClient),
    Libelle NVARCHAR(150) NOT NULL,
    DateEcheance DATE NULL, KilometrageEcheance INT NULL CHECK(KilometrageEcheance>=0),
    Statut NVARCHAR(15) NOT NULL DEFAULT(N'Actif') CHECK(Statut IN(N'Actif',N'Terminé',N'Archivé')),
    IdAuteur INT NOT NULL REFERENCES dbo.Utilisateur(IdUtilisateur),
    DateCreation DATETIME2 NOT NULL DEFAULT(SYSDATETIME()),
    EtatEnvoi NVARCHAR(15) NOT NULL DEFAULT(N'En attente'),
    Tentatives INT NOT NULL DEFAULT(0), DateTentativeUtc DATETIME2 NULL,
    JetonEnvoi UNIQUEIDENTIFIER NULL, ErreurEnvoi NVARCHAR(500) NOT NULL DEFAULT(N''),
    CONSTRAINT CK_Rappel_Echeance CHECK(DateEcheance IS NOT NULL OR KilometrageEcheance IS NOT NULL)
);

IF COL_LENGTH('dbo.RappelEntretien','JoursAvant') IS NULL
    ALTER TABLE dbo.RappelEntretien ADD JoursAvant INT NOT NULL DEFAULT(7) CHECK(JoursAvant BETWEEN 0 AND 365);
IF COL_LENGTH('dbo.RappelEntretien','KmAvant') IS NULL
    ALTER TABLE dbo.RappelEntretien ADD KmAvant INT NOT NULL DEFAULT(500) CHECK(KmAvant BETWEEN 0 AND 10000);
-- Nommer et rétablir explicitement la contrainte garantit les libellés Unicode lors d'une relance.
DECLARE @NomContrainte SYSNAME;
SELECT @NomContrainte=name FROM sys.check_constraints
WHERE parent_object_id=OBJECT_ID(N'dbo.RappelEntretien') AND parent_column_id=COLUMNPROPERTY(OBJECT_ID(N'dbo.RappelEntretien'),N'Statut','ColumnId');
IF @NomContrainte IS NOT NULL BEGIN DECLARE @SqlContrainte NVARCHAR(500)=N'ALTER TABLE dbo.RappelEntretien DROP CONSTRAINT '+QUOTENAME(@NomContrainte); EXEC(@SqlContrainte); END;
IF EXISTS(SELECT 1 FROM sys.check_constraints WHERE name=N'CK_Rappel_Statut' AND parent_object_id=OBJECT_ID(N'dbo.RappelEntretien'))
    ALTER TABLE dbo.RappelEntretien DROP CONSTRAINT CK_Rappel_Statut;
ALTER TABLE dbo.RappelEntretien WITH CHECK ADD CONSTRAINT CK_Rappel_Statut CHECK(Statut IN(N'Actif',N'Terminé',N'Archivé'));
COMMIT;

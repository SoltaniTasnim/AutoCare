USE AutoCareDB;
GO
IF OBJECT_ID(N'dbo.Client',N'U') IS NULL
    THROW 50001, 'Executer le script 01_AutoCareDB.sql avant ce script.', 1;
GO
IF OBJECT_ID(N'dbo.Vehicule',N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Vehicule (
        IdVehicule INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Vehicule PRIMARY KEY,
        Immatriculation NVARCHAR(20) NOT NULL,
        Marque NVARCHAR(60) NOT NULL,
        Modele NVARCHAR(80) NOT NULL,
        Annee INT NOT NULL,
        Motorisation NVARCHAR(30) NOT NULL,
        Kilometrage INT NOT NULL,
        IdClient INT NOT NULL,
        DateCreation DATETIME2(0) NOT NULL CONSTRAINT DF_Vehicule_DateCreation DEFAULT SYSDATETIME(),
        CONSTRAINT UQ_Vehicule_Immatriculation UNIQUE (Immatriculation),
        CONSTRAINT FK_Vehicule_Client FOREIGN KEY (IdClient) REFERENCES dbo.Client(IdClient),
        CONSTRAINT CK_Vehicule_Immatriculation CHECK (LEN(Immatriculation) BETWEEN 3 AND 20 AND Immatriculation COLLATE Latin1_General_100_BIN2 NOT LIKE N'%[^A-Z0-9]%'),
        CONSTRAINT CK_Vehicule_Marque CHECK (LEN(LTRIM(RTRIM(Marque)))>0),
        CONSTRAINT CK_Vehicule_Modele CHECK (LEN(LTRIM(RTRIM(Modele)))>0),
        CONSTRAINT CK_Vehicule_Annee CHECK (Annee BETWEEN 1900 AND 2100),
        CONSTRAINT CK_Vehicule_Kilometrage CHECK (Kilometrage>=0),
        CONSTRAINT CK_Vehicule_Motorisation CHECK (Motorisation IN (N'Essence',N'Diesel',N'Hybride',N'Électrique',N'GPL',N'Autre'))
    );
    CREATE INDEX IX_Vehicule_IdClient ON dbo.Vehicule(IdClient);
END;
GO

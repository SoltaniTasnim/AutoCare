USE AutoCareDB;
GO
IF COL_LENGTH(N'dbo.RendezVous',N'IdClient') IS NULL
BEGIN
 ALTER TABLE dbo.RendezVous ADD IdClient INT NULL;
END;
GO
UPDATE r SET IdClient=v.IdClient FROM dbo.RendezVous r JOIN dbo.Vehicule v ON v.IdVehicule=r.IdVehicule WHERE r.IdClient IS NULL;
ALTER TABLE dbo.RendezVous ALTER COLUMN IdClient INT NOT NULL;
GO
IF NOT EXISTS(SELECT 1 FROM sys.foreign_keys WHERE name=N'FK_RendezVous_Client')
 ALTER TABLE dbo.RendezVous ADD CONSTRAINT FK_RendezVous_Client FOREIGN KEY(IdClient) REFERENCES dbo.Client(IdClient);
GO
IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.RendezVous') AND name=N'IX_Rdv_Client')
 CREATE INDEX IX_Rdv_Client ON dbo.RendezVous(IdClient);
GO

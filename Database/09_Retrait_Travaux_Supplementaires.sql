USE AutoCareDB;
SET XACT_ABORT ON;
BEGIN TRANSACTION;

-- Les documents et leurs montants restent conservés. Seules les anciennes
-- propositions non décidées sont clôturées avec une raison explicite.
UPDATE dbo.Devis
SET Statut=N'Refusé', DateDecision=SYSDATETIME(),
    MotifComplement=LEFT(MotifComplement+N' — Proposition clôturée : fonctionnalité Travaux en plus retirée.',1000)
WHERE IdDevisParent IS NOT NULL AND Statut=N'En attente';
DECLARE @Clotures INT=@@ROWCOUNT;

UPDATE n SET Etat=N'Échec',
    DerniereErreur=N'Fonctionnalité Travaux en plus retirée. Proposition clôturée ; aucun nouvel envoi.',
    JetonEnvoi=NULL
FROM dbo.NotificationEmail n JOIN dbo.Devis d ON d.IdDevis=n.IdDevis
WHERE d.IdDevisParent IS NOT NULL AND d.Statut=N'Refusé'
AND n.Etat IN(N'En attente',N'Échec');

COMMIT;
SELECT @Clotures AS PropositionsCloturees;

# AutoCare

Application de gestion d’un garage automobile en C# Windows Forms (.NET Framework 4.8), avec SQL Server et ADO.NET. Chaque écran possède son UserControl et son Designer ; une seule fenêtre principale affiche les différentes pages.

## Démarrer dans Visual Studio

1. Ouvrir `AutoCare.sln`, puis choisir `AutoCare.UI` comme projet de démarrage.
2. Restaurer les packages NuGet si nécessaire et reconstruire la solution.
3. Vérifier la connexion `AutoCareDB` dans `AutoCare.UI/App.config` : serveur localhost, authentification Windows.
4. Sur une nouvelle base, exécuter les migrations de `Database` dans l’ordre numérique, jusqu’à `09_Retrait_Travaux_Supplementaires.sql`. Elles conservent les données existantes.
5. Lancer `AutoCare.UI`. Sur une base vide, Premier démarrage permet de créer le responsable ; aucun mot de passe de production par défaut n’est fourni.

Pour voir un écran sans lancer l’application : ouvrir son fichier dans `AutoCare.UI/Views`, puis Afficher le concepteur (Shift+F7). Le Designer n’ouvre pas de connexion SQL.

## Les trois projets

- `AutoCare.Models` : entités et règles du planning ; aucune référence aux deux autres projets.
- `AutoCare.DAL` : connexion, DAO, requêtes paramétrées, transactions et contrôle des droits ; référence Models.
- `AutoCare.UI` : fenêtre, vues, contrôleurs et services ; références Models et DAL.

Les technologies d’interface restent celles de WinForms. PDFsharp/MigraDoc sert à produire les PDF. Les emails utilisent System.Net.Mail et Windows DPAPI, inclus dans .NET Framework. Aucun framework graphique, service Windows ou système de paiement externe n’a été ajouté.

L’application est une application de bureau locale. Un accès client par téléphone ou Internet demanderait une API et une interface supplémentaires. Les permissions SQL du poste restent à administrer séparément pour un déploiement réel.

## Parcours de l’application

1. Le garage crée le client, son véhicule et une invitation pour activer son compte.
2. Le client utilise le dernier code reçu, choisit son identifiant et son mot de passe. L’activation ouvre son espace ; les connexions suivantes utilisent ces identifiants, jamais le code.
3. Le client demande un rendez-vous. Le garage le confirme avec un mécanicien disponible, ou crée la demande pour le client.
4. À l’arrivée, Réceptionner le véhicule crée le dossier lié au rendez-vous. Une réception sans rendez-vous reste possible dans Réparations.
5. Avant les travaux, le garage enregistre le compteur et les photos de réception, puis le diagnostic, les pièces et la main-d’œuvre.
6. Le devis est émis et le client est prévenu. Il accepte ou refuse dans son espace ; le garage peut aussi enregistrer l’accord reçu.
7. Le garage enregistre les acomptes, réalise les travaux et passe le véhicule à Prêt : le client est prévenu.
8. Le devis accepté est facturé. Les paiements partiels réduisent le solde ; le garage exporte le PDF et livre le véhicule.
9. Le carnet conserve les interventions. Des rappels peuvent être créés avant une vidange, une révision ou une fin de garantie.

L’espace client ne montre que ses données. Les contrôles sont aussi appliqués dans la DAL.

## Rendez-vous et planning

Chaque mécanicien actif possède son planning. Les créneaux d’une heure sont proposés du lundi au samedi : 08:30, 09:30, 10:30, 11:30, 14:00, 15:00 et 16:00, dans les 90 prochains jours. Les horaires sont ceux du poste local.

Sélectionner une ligne affiche son véhicule, sa date, son horaire, son motif et le mécanicien affecté. Les informations d’origine sont consultables ; le garage peut choisir un autre mécanicien pour confirmer ou réaffecter. Le bouton Nouvelle demande ouvre un formulaire distinct et permet de créer le prochain rendez-vous. Actualiser conserve la sélection si elle figure encore dans la liste.

Deux rendez-vous peuvent partager un horaire avec des mécaniciens différents. La confirmation et la réaffectation contrôlent les chevauchements et indisponibilités. Sans préférence laisse le garage affecter un mécanicien à la confirmation. Une demande en attente ne réserve pas définitivement le créneau.

Statuts : Demandé, Confirmé, Reçu, Refusé, Annulé. Un rendez-vous déjà commencé reste réceptionnable mais ne peut plus être confirmé, réaffecté ou annulé depuis cet écran. Les décisions restent dans son journal. Un changement de propriétaire ne transmet pas l’historique privé du précédent client.

## Atelier, stock et règlements

Un seul dossier peut rester ouvert par véhicule. Le dossier conserve le client d’origine après une vente. La progression suit Reçu, Diagnostic, En cours, Prêt puis Livré ; l’annulation conserve le dossier et son journal.

Les pièces sont réservées dès leur ajout au dossier. Retirer une ligne ou annuler avant Prêt restitue les pièces une seule fois. Le stock ne peut pas devenir négatif. Réceptions et corrections exigent un mouvement motivé. Les lignes d’un devis émis sont figées.

Un devis accepté est facturé sans modifier ses montants. Les sommes sont en TND avec trois décimales ; le garage choisit la TVA applicable. Les acomptes et paiements partiels sont conservés, ainsi que les annulations motivées. Carte ou Virement enregistre un paiement déjà reçu ; aucune opération bancaire n’est déclenchée.


Les devis et factures sont exportés directement en PDF A4, avec pagination, TVA, acomptes et solde, sans navigateur ni imprimante.

## Carnet, photos et rappels

Le carnet affiche les interventions, dates, diagnostics, pièces et compteur de réception lorsqu’il est connu. Ce relevé est saisi une fois avant les travaux et ne peut pas diminuer le kilométrage connu. Les anciennes valeurs inconnues restent NULL.

Les photos JPEG/PNG sont normalisées en PNG sans métadonnées, redimensionnées à 1 600 pixels maximum et conservées dans SQL Server. L’ajout et la suppression définitive sont possibles uniquement sur un dossier actif Reçu ou Diagnostic. Supprimer efface la copie en base et conserve une trace sans image dans le journal ; le fichier source sur le PC reste intact. Après le début des travaux, utiliser l’archivage. Le client ne voit pas les archives.

Un rappel exige une date et/ou un kilométrage prévu. L’anticipation vaut initialement 7 jours et 500 km. Il devient dû dès qu’une des conditions est atteinte. Le compteur est mis à jour par le garage ; il n’est pas connecté à la voiture.

Un rappel actif avec le même véhicule, libellé, date et kilométrage ne peut pas être créé deux fois, y compris lors d’enregistrements simultanés. Le libellé est comparé sans distinction de majuscules et les espaces extérieurs sont retirés. Un rappel terminé ou archivé peut être remplacé par une nouvelle échéance. Les doublons déjà présents ne sont pas supprimés automatiquement.

Le garage peut terminer, archiver ou supprimer définitivement un rappel après confirmation. Sa suppression est bloquée pendant une tentative email active. Les rappels déjà envoyés ne sont pas renvoyés automatiquement.

## Paramètres et emails

Le menu Paramètres ouvre la configuration Gmail. Suivi des emails permet de consulter les tentatives et de reprendre un échec ; cet écran n’est pas une étape obligatoire de l’envoi normal. La page existante est réutilisée.

Saisir l’adresse du garage et un mot de passe d’application Google de 16 caractères, après activation de la validation en deux étapes. Ne pas saisir le mot de passe Gmail habituel. Certains comptes professionnels ou protégés peuvent ne pas autoriser les mots de passe d’application.

La configuration est chiffrée avec Windows DPAPI pour le compte Windows courant et enregistrée dans `%LocalAppData%\AutoCare\gmail.settings`. Elle reste disponible en passant de Debug à Release ou en déplaçant l’application. À la première lecture, si cet emplacement est vide, l’ancien fichier à côté de l’exécutable est copié sans déchiffrement intermédiaire ni écrasement d’une configuration déjà présente. L’ancien fichier est conservé. Aucun secret n’est enregistré dans les sources, App.config ou la base.

Les invitations sont envoyées sur demande du garage. L’émission d’un devis et le passage à Prêt préparent les messages dans la transaction métier, puis tentent l’envoi par Gmail hors transaction. Une panne email n’annule pas le devis ou la progression du dossier.

Avec Gmail configuré, une session garage traite automatiquement les notifications encore En attente puis les rappels dus à la connexion et chaque minute. Les traitements ne se chevauchent pas. AutoCare fermé ou sans session garage n’envoie rien. La déconnexion arrête les tentatives suivantes ; un envoi déjà commencé peut finir.

Un message Envoyé n’est pas renvoyé automatiquement. Un Échec se vérifie avant une reprise manuelle, car une erreur SMTP peut survenir après réception. La reprise utilise l’adresse actuelle du client et le contenu du devis/dossier ; un ancien envoi conserve sa trace historique. L’acceptation par Gmail ne prouve pas la présence dans la boîte de réception.

## Conservation des données

Clients, véhicules, mécaniciens et pièces sont archivables/restaurables. Les opérations ouvertes peuvent bloquer l’archivage. Archiver un client désactive son compte et invalide ses codes. Restaurer sa fiche ne réactive pas automatiquement son accès.

Les réparations Livré/Annulé peuvent être archivées. Devis, factures, paiements, mouvements de stock et journaux sont conservés. Les suppressions définitives proposées dans l’interface concernent les photos avant travaux et les rappels, selon les règles précédentes.

Les mots de passe sont hachés avec PBKDF2-HMAC-SHA512, sel aléatoire et 220 000 itérations. Les codes d’activation sont aléatoires, hachés et valables 48 heures pour un seul usage. Après cinq connexions échouées, le compte est bloqué quinze minutes. Une session désactivée ne permet plus l’accès aux données.

## Contenu du dépôt

Le dépôt contient la solution, les trois projets, et les migrations SQL. Pour installer la base, utiliser les scripts SQL numérotés du dossier Database.

## Retrait des travaux supplémentaires

Le menu, la vue, les modèles et les méthodes de création/approbation des compléments ont été retirés. Le passage à Prêt et la facturation ne dépendent plus de propositions supplémentaires. Le parcours utilise les devis habituels et leurs paiements. La migration 09 clôture les anciennes propositions encore en attente ; les documents, lignes, factures, paiements et métadonnées historiques restent conservés en base.

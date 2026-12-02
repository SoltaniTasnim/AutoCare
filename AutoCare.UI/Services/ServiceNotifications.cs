using System;
using System.Net;
using System.Linq;
using System.Text.RegularExpressions;
using System.Net.Mail;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using AutoCare.DAL;

namespace AutoCare.UI.Services
{
    public class ServiceNotifications
    {
        private static readonly SemaphoreSlim verrou = new SemaphoreSlim(1, 1);
        private readonly ITransportEmail transport;
        private readonly Func<ConfigurationGmail> configuration;
        public ServiceNotifications() : this(new TransportGmail(), ConfigurationGmail.Charger)
        {
        }

        public ServiceNotifications(ITransportEmail envoi, Func<ConfigurationGmail> chargerConfiguration = null)
        {
            transport = envoi;
            configuration = chargerConfiguration ?? ConfigurationGmail.Charger;
        }

        public Task<string> EnvoyerDevisAsync(int utilisateur, int devis)
        {
            return EnvoyerAsync(utilisateur, "devis-" + devis, null, 1);
        }

        public Task<string> EnvoyerVehiculePretAsync(int utilisateur, int reparation)
        {
            return EnvoyerAsync(utilisateur, "pret-" + reparation, null, 1);
        }

        public Task<string> EnvoyerEnAttenteAsync(int utilisateur, CancellationToken annulation = default(CancellationToken))
        {
            return EnvoyerAsync(utilisateur, null, null, 10, annulation);
        }

        public Task<string> EnvoyerNotificationAsync(int utilisateur, int notification)
        {
            return EnvoyerAsync(utilisateur, null, notification, 1);
        }

        private async Task<string> EnvoyerAsync(int utilisateur, string cle, int? id, int maximum, CancellationToken annulation = default(CancellationToken))
        {
            await verrou.WaitAsync(annulation);
            try
            {
                var dao = new NotificationDao();
                if (!new CompteDao().ChargerSession(utilisateur).EstGarage)
                {
                    throw new UnauthorizedAccessException("Les notifications sont réservées au garage.");
                }

                ConfigurationGmail reglages;
                try
                {
                    reglages = configuration();
                }
                catch (InvalidOperationException)
                {
                    return "Email en attente : enregistrez à nouveau la configuration Gmail.";
                }

                if (reglages == null)
                {
                    return "Email en attente : configurez Gmail depuis Comptes clients.";
                }

                int envois = 0, echecs = 0;
                for (int numero = 0; numero < maximum; numero++)
                {
                    annulation.ThrowIfCancellationRequested();
                    var notification = dao.Prendre(utilisateur, cle, id);
                    if (notification == null)
                    {
                        break;
                    }

                    bool succes = false;
                    string erreur = "";
                    try
                    {
                        if (!notification.ClientActif)
                        {
                            throw new InvalidOperationException("Client archivé : envoi suspendu.");
                        }

                        if (!notification.EnvoiPertinent)
                        {
                            throw new InvalidOperationException("Le devis a déjà été traité ou le véhicule n’est plus au statut Prêt. Notification non envoyée.");
                        }

                        MailAddress destinataire;
                        try
                        {
                            destinataire = new MailAddress(notification.Destinataire);
                        }
                        catch (FormatException)
                        {
                            throw new InvalidOperationException("Adresse email client manquante ou invalide. Corrigez sa fiche avant de réessayer.");
                        }
                        catch (ArgumentException)
                        {
                            throw new InvalidOperationException("Adresse email client manquante ou invalide. Corrigez sa fiche avant de réessayer.");
                        }

                        using (var message = new MailMessage(new MailAddress(reglages.Adresse, "AutoCare"), destinataire))
                        {
                            message.Subject = notification.Sujet;
                            message.Body = notification.Corps;
                            message.SubjectEncoding = Encoding.UTF8;
                            message.BodyEncoding = Encoding.UTF8;
                            await transport.EnvoyerAsync(message, reglages);
                        }

                        succes = true;
                        envois++;
                    }
                    catch (SmtpException)
                    {
                        erreur = "Gmail n’a pas confirmé l’envoi. Vérifiez la configuration et la connexion avant de réessayer ; le message a peut-être déjà été reçu.";
                        echecs++;
                    }
                    catch (OperationCanceledException)
                    {
                        erreur = "Le délai d’envoi est dépassé. Vérifiez la réception avant de réessayer.";
                        echecs++;
                    }
                    catch (InvalidOperationException exception)
                    {
                        erreur = exception.Message;
                        echecs++;
                    }

                    dao.Terminer(utilisateur, notification.IdNotification, notification.JetonEnvoi.Value, succes, erreur);
                }

                return envois + " email(s) transmis à Gmail · " + echecs + " échec(s). Consultez Notifications pour les détails.";
            }
            finally
            {
                verrou.Release();
            }
        }

        public static MailMessage ComposerActivation(string expediteur, string destinataire, string nom, string code)
        {
            if (!Regex.IsMatch(code ?? "", @"^[A-F0-9]{24}$"))
                throw new ArgumentException("Le code d'activation est invalide.");
            var message = new MailMessage(new MailAddress(expediteur, "AutoCare"), new MailAddress(destinataire));
            message.Subject = "Activez votre compte client AutoCare";
            message.SubjectEncoding = Encoding.UTF8;
            message.BodyEncoding = Encoding.UTF8;
            message.Body = "Bonjour " + (nom ?? "") + ",\n\nLe garage vous invite à activer votre espace client AutoCare.\n\nVotre code personnel : " + code + "\n\nDans AutoCare, ouvrez Activer mon compte, saisissez ce code puis choisissez votre identifiant et votre mot de passe.\n" + "Le code est valable 48 heures après sa création et ne peut être utilisé qu'une fois. Après activation, connectez-vous avec l’identifiant et le mot de passe que vous avez choisis, pas avec ce code.\nNe partagez ce code avec personne.\n\nSi vous n'êtes pas concerné, contactez le garage.\n\nL'équipe AutoCare";
            return message;
        }

        public async Task EnvoyerActivationAsync(string email, string nom, string code)
        {
            var c = configuration();
            if (c == null)
                throw new InvalidOperationException("Configurez Gmail avant l'envoi.");
            using (var message = ComposerActivation(c.Adresse, email, nom, code))
                await transport.EnvoyerAsync(message, c);
        }

        public async Task<string> EnvoyerRappelAsync(int utilisateur, int rappel)
        {
            if (!new CompteDao().ChargerSession(utilisateur).EstGarage)
                throw new UnauthorizedAccessException("Envoi réservé au garage.");
            var reglages = configuration();
            if (reglages == null)
                return "Configurez Gmail depuis Comptes clients avant l’envoi.";
            var dao = new RappelDao();
            var ligne = dao.Prendre(utilisateur, rappel, DateTime.Today);
            if (ligne == null)
                return "Rappel non dû, déjà envoyé, traité ou en cours d’envoi.";
            bool succes = false;
            string erreur = "";
            try
            {
                using (var message = new MailMessage(new MailAddress(reglages.Adresse, "AutoCare"), new MailAddress(ligne.Email)))
                {
                    message.Subject = "AutoCare · Entretien à prévoir : " + ligne.Immatriculation;
                    message.SubjectEncoding = Encoding.UTF8;
                    message.BodyEncoding = Encoding.UTF8;
                    message.Body = "Bonjour,\n\nVotre garage vous rappelle : " + ligne.Libelle + " pour le véhicule " + ligne.Immatriculation + ".\n" + (ligne.DateEcheance.HasValue ? "Échéance : " + ligne.DateEcheance.Value.ToString("dd/MM/yyyy") + ".\n" : "") + (ligne.KilometrageEcheance.HasValue ? "Kilométrage prévu : " + ligne.KilometrageEcheance + " km.\n" : "") + "\nConnectez-vous à AutoCare pour demander un rendez-vous ou contactez le garage.\nL’équipe AutoCare";
                    await transport.EnvoyerAsync(message, reglages);
                }

                succes = true;
            }
            catch (Exception e)
            {
                if (!(e is SmtpException) && !(e is FormatException) && !(e is ArgumentException) && !(e is InvalidOperationException) && !(e is OperationCanceledException))
                    throw;
                erreur = "Envoi non confirmé. Vérifiez l’adresse, Gmail et la réception avant de réessayer.";
            }
            finally
            {
                dao.Terminer(utilisateur, rappel, ligne.JetonEnvoi.Value, succes, erreur);
            }

            return succes ? "Rappel transmis à Gmail." : erreur;
        }

        public virtual async Task<string> TraiterAutomatiquementAsync(int utilisateur, CancellationToken annulation = default(CancellationToken))
        {
            annulation.ThrowIfCancellationRequested();
            if (!new CompteDao().ChargerSession(utilisateur).EstGarage)
                throw new UnauthorizedAccessException("Traitement automatique réservé au garage.");
            if (configuration() == null)
                return "Envoi automatique en attente : configurez Gmail depuis Comptes clients.";
            string bilan = await EnvoyerEnAttenteAsync(utilisateur, annulation);
            annulation.ThrowIfCancellationRequested();
            // Les échecs restent à vérifier manuellement : un SMTP non confirmé peut avoir abouti.
            var dus = new RappelDao().Lister(utilisateur).Where(rappel => rappel.EstDu && rappel.EtatEnvoi == "En attente").OrderBy(rappel => rappel.IdRappel).Take(5).ToList();
            foreach (var rappel in dus)
            {
                annulation.ThrowIfCancellationRequested();
                await EnvoyerRappelAsync(utilisateur, rappel.IdRappel);
            }

            return bilan + " · " + dus.Count + " rappel(s) traité(s) automatiquement.";
        }
    }

    public interface ITransportEmail
    {
        Task EnvoyerAsync(MailMessage message, ConfigurationGmail configuration);
    }

    public sealed class TransportGmail : ITransportEmail
    {
        public async Task EnvoyerAsync(MailMessage message, ConfigurationGmail c)
        {
            using (var smtp = new SmtpClient("smtp.gmail.com", 587))
            using (var delai = new CancellationTokenSource(TimeSpan.FromSeconds(30)))
            {
                smtp.EnableSsl = true;
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new NetworkCredential(c.Adresse, c.MotDePasse);
                using (delai.Token.Register(() => smtp.SendAsyncCancel()))
                    await smtp.SendMailAsync(message);
            }
        }
    }
}

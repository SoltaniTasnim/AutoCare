using System;
using System.IO;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;

namespace AutoCare.UI.Services
{
    public sealed class ConfigurationGmail
    {
        public string Adresse { get; private set; }
        public string MotDePasse { get; private set; }

        private static string Chemin = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AutoCare", "gmail.settings");
        public ConfigurationGmail(string adresse, string mot)
        {
            Adresse = adresse;
            MotDePasse = mot;
        }

        public static ConfigurationGmail Charger()
        {
            if (!File.Exists(Chemin))
            {
                string ancien = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "gmail.settings");
                if (!File.Exists(ancien))
                    return null;
                Directory.CreateDirectory(Path.GetDirectoryName(Chemin));
                try
                {
                    File.Copy(ancien, Chemin, false);
                }
                catch (IOException)
                {
                    if (!File.Exists(Chemin))
                        throw;
                }
            }

            try
            {
                string contenu = Encoding.UTF8.GetString(ProtectedData.Unprotect(File.ReadAllBytes(Chemin), null, DataProtectionScope.CurrentUser));
                var parts = contenu.Split(new[] { '\n' }, 2);
                if (parts.Length != 2)
                    return null;
                return new ConfigurationGmail(parts[0], parts[1]);
            }
            catch (CryptographicException)
            {
                throw new InvalidOperationException("La configuration Gmail doit être enregistrée à nouveau avec ce compte Windows.");
            }
        }

        public static void Enregistrer(string adresse, string mot)
        {
            adresse = (adresse ?? "").Trim();
            if (new MailAddress(adresse).Address != adresse)
                throw new ArgumentException("Adresse d'expédition invalide.");
            mot = (mot ?? "").Replace(" ", "");
            if (mot.Length != 16)
                throw new ArgumentException("Saisissez le mot de passe d'application Google de 16 caractères, pas votre mot de passe Gmail habituel.");
            byte[] donnees = Encoding.UTF8.GetBytes(adresse + "\n" + mot);
            Directory.CreateDirectory(Path.GetDirectoryName(Chemin));
            string temporaire = Chemin + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                File.WriteAllBytes(temporaire, ProtectedData.Protect(donnees, null, DataProtectionScope.CurrentUser));
                if (File.Exists(Chemin))
                    File.Replace(temporaire, Chemin, null);
                else
                    File.Move(temporaire, Chemin);
            }
            finally
            {
                if (File.Exists(temporaire))
                    File.Delete(temporaire);
            }
        }
    }
}

using System;
using System.Security.Cryptography;
using System.Text;
namespace AutoCare.UI.Securite
{
    public static class MotsDePasse
    {
        const int Iterations = 220000;
        public static void Valider(string mot)
        {
            if (mot == null || mot.Length < 10 || mot.Length > 128)
                throw new ArgumentException("Le mot de passe doit comporter entre 10 et 128 caractères.");
        }
        public static string Hacher(string mot)
        {
            Valider(mot);
            var sel = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
                rng.GetBytes(sel);
            using (var derive = new Rfc2898DeriveBytes(mot, sel, Iterations, HashAlgorithmName.SHA512))
                return "PBKDF2-SHA512$" + Iterations + "$" + Convert.ToBase64String(sel) + "$" + Convert.ToBase64String(derive.GetBytes(32));
        }
        public static bool Verifier(string mot, string hash)
        {
            if (mot == null || mot.Length > 128 || hash == null)
                return false;
            try
            {
                var p = hash.Split('$');
                int n;
                if (p.Length != 4 || p[0] != "PBKDF2-SHA512" || !int.TryParse(p[1], out n) || n < 100000 || n > 1000000)
                    return false;
                byte[] attendu = Convert.FromBase64String(p[3]);
                if (attendu.Length != 32)
                    return false;
                using (var derive = new Rfc2898DeriveBytes(mot, Convert.FromBase64String(p[2]), n, HashAlgorithmName.SHA512))
                {
                    byte[] calcule = derive.GetBytes(32);
                    int ecart = 0;
                    for (int i = 0; i < 32; i++)
                        ecart |= calcule[i] ^ attendu[i];
                    return ecart == 0;
                }
            }
            catch (FormatException) { return false; }
            catch (ArgumentException) { return false; }
        }
        public static string NouveauCode()
        {
            var b = new byte[12];
            using (var r = RandomNumberGenerator.Create())
                r.GetBytes(b);
            return BitConverter.ToString(b).Replace("-", "");
        }
        public static string NormaliserCode(string code)
        {
            // Les espaces et tirets ajoutés lors d’un copier-coller ne font pas partie du code.
            return System.Text.RegularExpressions.Regex.Replace(code ?? "", @"[\s-]+", "").ToUpperInvariant();
        }
        public static string HashCode(string code)
        {
            using (var sha = SHA256.Create())
                return BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(NormaliserCode(code)))).Replace("-", "");
        }
    }
}

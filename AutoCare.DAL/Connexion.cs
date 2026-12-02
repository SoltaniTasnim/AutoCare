using System;
using System.Configuration;
using System.Data.SqlClient;
namespace AutoCare.DAL
{
    public static class Connexion
    {
        public static SqlConnection Creer()
        {
            var config = ConfigurationManager.ConnectionStrings["AutoCareDB"];
            if (config == null || string.IsNullOrWhiteSpace(config.ConnectionString))
                throw new InvalidOperationException("La connexion AutoCareDB manque dans App.config du projet UI.");
            return new SqlConnection(config.ConnectionString);
        }
        public static void Tester()
        {
            using (var connexion = Creer())
                connexion.Open();
        }
    }
}

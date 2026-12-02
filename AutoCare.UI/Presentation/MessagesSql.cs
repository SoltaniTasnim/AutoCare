using System;
using System.Data.SqlClient;
namespace AutoCare.UI.Presentation
{
    internal static class MessagesSql
    {
        public static string Lire(SqlException ex)
        {
            if (ex.Number == 2601 || ex.Number == 2627)
                return "Cette immatriculation ou cette référence est déjà utilisée.";
            if (ex.Number == 547)
                return "Opération impossible : un dossier est encore lié à cet élément, ou le propriétaire n'existe plus. Actualisez la liste.";
            if (ex.Number == 208 || ex.Number == 4060)
                return "La base AutoCareDB doit être préparée avec les scripts numérotés du dossier Database.";
            return "La connexion à SQL Server a échoué. Vérifiez AutoCareDB dans App.config.\n\n" + ex.Message;
        }
    }
}

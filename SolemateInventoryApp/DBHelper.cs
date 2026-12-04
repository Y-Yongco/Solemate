using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SolemateInventoryApp
{
    public static class DbHelper
    {
        public static string ConnectionString
        {
            get
            {
                ConnectionStringSettings setting = ConfigurationManager.ConnectionStrings["SolemateConnectionString"];
                return setting != null
                    ? setting.ConnectionString
                    : "Data Source=.;Initial Catalog=SolemateDB;Integrated Security=True";
            }
        }

        public static SolemateDataContextDataContext CreateContext()
        {
            return new SolemateDataContextDataContext(ConnectionString);
        }

        public static string GenerateReferenceNumber(string prefix)
        {
            return string.Format("{0}-{1:yyyyMMdd-HHmmss}-{2}",
                prefix.ToUpperInvariant(),
                DateTime.Now,
                new Random(Guid.NewGuid().GetHashCode()).Next(100, 999));
        }

        public static void ShowDbError(Exception ex, string title = "Database Error")
        {
            string message = ex.Message;
            SqlException sqlEx = FindSqlException(ex);
            if (sqlEx != null && !string.IsNullOrWhiteSpace(sqlEx.Message))
            {
                message = sqlEx.Message;
            }
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private static SqlException FindSqlException(Exception ex)
        {
            Exception current = ex;
            while (current != null)
            {
                if (current is SqlException s)
                {
                    return s;
                }
                current = current.InnerException;
            }
            return null;
        }
    }
}
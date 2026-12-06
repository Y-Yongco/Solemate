using System;
using System.Configuration;
using System.Linq;
using System.Windows.Forms;

namespace SolemateDeliverySystem
{
    public static class DbHelper
    {
        public static string ConnectionString
        {
            get
            {
                var setting = ConfigurationManager.ConnectionStrings[
                    "SolemateDeliverySystem.Properties.Settings.SolemateDBConnectionString"];
                if (setting != null && !string.IsNullOrWhiteSpace(setting.ConnectionString))
                {
                    return setting.ConnectionString;
                }

                return @"Data Source=localhost\SQLEXPRESS;Initial Catalog=SolemateDB;Integrated Security=True;Encrypt=False";
            }
        }

        public static SolemateDataContext CreateContext()
        {
            return new SolemateDataContext(ConnectionString);
        }

        public static string GenerateReferenceNumber(string prefix)
        {
            string cleanPrefix = string.IsNullOrWhiteSpace(prefix) ? "DLV" : prefix.Trim().ToUpperInvariant();
            string stamp = DateTime.Now.ToString("yyyyMMdd-HHmmss");
            int suffix = new Random(Guid.NewGuid().GetHashCode()).Next(100, 999);
            return string.Format("{0}-{1}-{2}", cleanPrefix, stamp, suffix);
        }

        public static void EnsureDefaultSessionUser()
        {
            try
            {
                using (var db = CreateContext())
                {
                    var activeUsers = db.Employees
                        .Where(e => e.IsActive)
                        .OrderBy(e => e.EmployeeId)
                        .ToList();

                    if (activeUsers.Count > 0)
                    {
                        var match = activeUsers.FirstOrDefault(e => e.EmployeeId == SessionContext.CurrentUserId)
                                    ?? activeUsers.First();
                        SessionContext.SetUser(match.EmployeeId, match.FullName, match.RoleName);
                    }
                }
            }
            catch
            {
                // Keep default session values if DB isn't reachable yet during form init
            }
        }

        public static void ShowDbError(Exception ex, string title)
        {
            string detail = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
            MessageBox.Show(
                string.Format("Database operation failed:\n{0}", detail),
                title,
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
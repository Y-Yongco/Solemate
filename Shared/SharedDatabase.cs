using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SolemateShared
{
    // Every library runs inside the host executable and reads its configuration.
    internal static class SharedDatabase
    {
        internal const string ConnectionName = "SolemateConnectionString";

        internal static string ConnectionString
        {
            get
            {
                var setting = ConfigurationManager.ConnectionStrings[ConnectionName];
                if (setting == null || string.IsNullOrWhiteSpace(setting.ConnectionString))
                    throw new ConfigurationErrorsException("Missing SolemateConnectionString in the startup executable configuration.");
                var builder = new SqlConnectionStringBuilder(setting.ConnectionString);
                if (!string.Equals(builder.InitialCatalog, "SolemateDB", StringComparison.OrdinalIgnoreCase))
                    throw new ConfigurationErrorsException("The shared connection must target SolemateDB.");
                return builder.ConnectionString;
            }
        }
    }
    // Read-only views poll while active; forms that are editing or behind a modal dialog are left alone.
    internal static class WorkflowRefresh
    {
        internal static void Attach(Form form, Action refresh, DataGridView grid = null, Func<bool> enabled = null)
        {
            var timer = new Timer { Interval = 10000 };
            timer.Tick += delegate
            {
                if (form.IsDisposed || !form.Visible || Form.ActiveForm != form ||
                    (enabled != null && !enabled()) || (grid != null && grid.IsCurrentCellInEditMode)) return;
                timer.Stop();
                try
                {
                    // Avoid repeated modal errors when SQL Server is unavailable.
                    var builder = new SqlConnectionStringBuilder(SharedDatabase.ConnectionString) { ConnectTimeout = 2 };
                    using (var conn = new SqlConnection(builder.ConnectionString)) conn.Open();
                    string[] keyColumns = new string[0];
                    object[] keys = new object[0];
                    if (grid != null && grid.CurrentRow != null && grid.Columns.Count > 0)
                    {
                        var names = new System.Collections.Generic.List<string>();
                        foreach (string name in new[] { "ID", "ItemId", "RequisitionId", "PurchaseOrderId", "DeliveryId", "ItemName", "Source" })
                            if (grid.Columns.Contains(name)) names.Add(name);
                        if (names.Count == 0) names.Add(grid.Columns[0].Name);
                        keyColumns = names.ToArray();
                        keys = new object[keyColumns.Length];
                        for (int k = 0; k < keyColumns.Length; k++) keys[k] = grid.CurrentRow.Cells[keyColumns[k]].Value;
                    }
                    refresh();
                    if (grid != null && keyColumns.Length > 0)
                    {
                        DataGridViewRow match = null;
                        foreach (DataGridViewRow row in grid.Rows)
                        {
                            if (row.IsNewRow) continue;
                            bool equal = true;
                            for (int k = 0; k < keyColumns.Length; k++)
                                if (!grid.Columns.Contains(keyColumns[k]) || !object.Equals(row.Cells[keyColumns[k]].Value, keys[k])) { equal = false; break; }
                            if (equal) { match = row; break; }
                        }
                        grid.ClearSelection();
                        if (match != null)
                        {
                            foreach (DataGridViewCell cell in match.Cells)
                                if (cell.Visible) { grid.CurrentCell = cell; break; }
                            match.Selected = true;
                        }
                        else grid.CurrentCell = null;
                    }
                }
                catch (Exception) { /* Explicit Refresh remains available for diagnostics. */ }
                finally { if (!form.IsDisposed) timer.Start(); }
            };
            form.Shown += delegate { timer.Start(); };
            form.FormClosed += delegate { timer.Stop(); timer.Dispose(); };
        }
    }
}

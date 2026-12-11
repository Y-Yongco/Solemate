using System;
using System.Linq;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace SolemateInventoryApp
{
    public partial class TransactionHistoryForm : Form
    {
        public TransactionHistoryForm()
        {
            InitializeComponent();
            ThemeHelper.ApplyFormTheme(this);
            ThemeHelper.ConfigureInventoryWindow(this, 1150, 650, 850, 430);
            cboType.Items.AddRange(new object[] { "All movements", "Receiving", "Releasing" });
            cboType.SelectedIndex = 0;
            txtSearch.TextChanged += delegate { ApplyFilter(); };
            cboType.SelectedIndexChanged += delegate { ApplyFilter(); };
            dgvHistory.CellFormatting += FormatMovement;
            LoadTransactions();
        }

        private void LoadTransactions()
        {
            try
            {
                using (var db = DbHelper.CreateContext())
                {
                    var rows =
                        from tx in db.InventoryTransactions
                        join it in db.Items on tx.ItemId equals it.ItemId
                        join emp in db.Employees on tx.PerformedById equals emp.EmployeeId
                        orderby tx.TransactionTimestamp descending
                        select new
                        {
                            tx.TransactionId,
                            tx.ReferenceNumber,
                            tx.TransactionType,
                            it.ItemName,
                            tx.QtyChange,
                            ResultingStockBalance = it.CurrentStockQty,
                            PerformedBy = emp.FullName,
                            emp.RoleName,
                            tx.TransactionTimestamp,
                            tx.TriggeredRestockFlag
                        };

                    ThemeHelper.BindRows(dgvHistory, rows.ToList(), "TransactionId", "TransactionTimestamp DESC, TransactionId DESC");
                    ThemeHelper.HideColumn(dgvHistory, "TransactionId");
                    ThemeHelper.Column(dgvHistory, "ReferenceNumber", "Reference", 145);
                    dgvHistory.Columns["ReferenceNumber"].MinimumWidth = 155;
                    ThemeHelper.Column(dgvHistory, "TransactionType", "Movement", 95);
                    ThemeHelper.Column(dgvHistory, "ItemName", "Product", 130);
                    ThemeHelper.Column(dgvHistory, "QtyChange", "Change", 65, "+#,##0;-#,##0;0", true);
                    ThemeHelper.Column(dgvHistory, "ResultingStockBalance", "Current stock", 75, "N0", true);
                    ThemeHelper.Column(dgvHistory, "PerformedBy", "Recorded by", 105);
                    ThemeHelper.Column(dgvHistory, "RoleName", "Role", 65);
                    ThemeHelper.Column(dgvHistory, "TransactionTimestamp", "Date / time", 120, "yyyy-MM-dd HH:mm");
                    dgvHistory.Columns["TransactionTimestamp"].MinimumWidth = 135;
                    ThemeHelper.Column(dgvHistory, "TriggeredRestockFlag", "Low-stock alert", 75);
                    dgvHistory.Columns["ItemName"].MinimumWidth = 110;
                    ApplyFilter();
                }
            }
            catch (Exception ex)
            {
                DbHelper.ShowDbError(ex, "Transaction History Error");
            }
        }

        private void ApplyFilter()
        {
            var view = dgvHistory.DataSource as DataView;
            if (view == null) return;
            // Escape DataView LIKE syntax; the filter operates on already-loaded rows, not SQL.
            string query = txtSearch.Text.Trim().Replace("'", "''");
            query = System.Text.RegularExpressions.Regex.Replace(query, @"[\[\]%*]", m => "[" + m.Value + "]");
            string filter = query.Length == 0 ? "" : "(ReferenceNumber LIKE '%" + query + "%' OR ItemName LIKE '%" + query + "%' OR PerformedBy LIKE '%" + query + "%')";
            if (cboType.SelectedIndex > 0)
                filter += (filter.Length == 0 ? "" : " AND ") + "TransactionType = '" + (cboType.SelectedIndex == 1 ? "Receiving" : "Releasing") + "'";
            view.RowFilter = filter;
            lblCount.Text = string.Format("Showing {0:N0} of {1:N0} movements  |  Current stock is today's balance, not a historical running balance.", view.Count, view.Table.Rows.Count);
        }

        private void FormatMovement(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || dgvHistory.Columns[e.ColumnIndex].Name != "TransactionType") return;
            e.CellStyle.ForeColor = Convert.ToString(e.Value) == "Receiving" ? Color.FromArgb(21, 100, 60) : ThemeHelper.PrimaryRed;
            e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadTransactions();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
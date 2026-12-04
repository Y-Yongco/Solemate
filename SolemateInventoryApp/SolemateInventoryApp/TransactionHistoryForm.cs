using System;
using System.Linq;
using System.Windows.Forms;

namespace SolemateInventoryApp
{
    public partial class TransactionHistoryForm : Form
    {
        public TransactionHistoryForm()
        {
            InitializeComponent();
            ThemeHelper.ApplyFormTheme(this);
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

                    dgvHistory.DataSource = rows.ToList();
                }
            }
            catch (Exception ex)
            {
                DbHelper.ShowDbError(ex, "Transaction History Error");
            }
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
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using SolematePurchasing.Data;

namespace SolematePurchasing.Forms
{
    public partial class PurchaseRequirementsForm : Form
    {
        private readonly EmployeeSession session;
        public PurchaseRequirementsForm()
        {
            InitializeComponent();
            btnEstimate.Enabled = false;
            btnRefresh.Enabled = false;
        }
        public PurchaseRequirementsForm(EmployeeSession session) : this()
        {
            if (session == null) throw new ArgumentNullException("session");
            this.session = session;
            Ui.LoadLogo(logo);
            btnRefresh.Enabled = true;
            Shown += delegate { RefreshData(); };
        }
        private void RefreshData()
        {
            btnEstimate.Enabled = false;
            try
            {
                var records = Db.Query(db => from n in db.vw_PurchasingNeeds
                                             orderby n.ItemName, n.Source
                                             select new { n.RequisitionId, n.Source, n.ItemId, n.ItemName, n.CurrentStockQty, n.RestockThreshold, n.OutstandingRequest, n.IncomingQty, n.SuggestedQty, n.DefaultUnitCost });
                Ui.Bind(grid, records);
                lblStatus.Text = records.Rows.Count == 0 ? "No current purchasing requirements." : "Purchasing requirements: " + records.Rows.Count;
                btnEstimate.Enabled = session != null && records.Rows.Count > 0;
            }
            catch (Exception ex)
            {
                grid.DataSource = null;
                lblStatus.Text = "Unable to load purchasing requirements. Use Refresh to retry.";
                MessageBox.Show(this, ex.Message, "Requirements load error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnRefresh_Click(object sender, EventArgs e) { RefreshData(); }
        private void btnEstimate_Click(object sender, EventArgs e)
        {
            Ui.Safe(delegate
            {
                if (session == null) throw new InvalidOperationException("Employee session missing.");
                DataRow row = Ui.Selected(grid);
                if (Convert.ToDecimal(row["SuggestedQty"]) <= 0) throw new InvalidOperationException("Select a positive purchasing requirement.");
                using (var form = new RecordEstimateForm(session, row)) form.ShowDialog(this);
                RefreshData();
            });
        }
        private void btnBack_Click(object sender, EventArgs e) { Close(); }
    }
}

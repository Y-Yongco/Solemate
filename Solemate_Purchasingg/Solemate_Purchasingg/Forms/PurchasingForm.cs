using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using SolematePurchasing.Data;

namespace SolematePurchasing.Forms
{
    public partial class PurchasingForm : Form
    {
        private readonly EmployeeSession session;
        public PurchasingForm()
        {
            InitializeComponent();
            actions.Enabled = false;
        }
        public PurchasingForm(EmployeeSession session) : this()
        {
            if (session == null) throw new ArgumentNullException("session");
            this.session = session;
            Ui.LoadLogo(logo);
            actions.Enabled = true;
            Shown += delegate { RefreshData(); };
        }
        private void RefreshData()
        {
            try
            {
                using (var db = Db.Open())
                {
                    var data = new DataTable();
                    data.Columns.Add("Indicator", typeof(string));
                    data.Columns.Add("Total", typeof(long));
                    data.Rows.Add("Low-stock items", db.Items.LongCount(i => i.CurrentStockQty <= i.RestockThreshold));
                    data.Rows.Add("Purchase requirements", db.vw_PurchasingNeeds.LongCount());
                    data.Rows.Add("Pending approval", db.PurchaseOrders.LongCount(o => o.ApprovalStatus == "Pending" && o.PoStatus == "Open"));
                    data.Rows.Add("Approved orders awaiting issue", db.PurchaseOrders.LongCount(o => o.ApprovalStatus == "Approved" && o.PoStatus == "Open" && o.IssuedAt == null));
                    data.Rows.Add("Pending deliveries", db.PurchaseOrders.LongCount(o => o.ApprovalStatus == "Approved" && o.IssuedAt != null && (o.PoStatus == "Open" || o.PoStatus == "PartiallyReceived")));
                    Ui.Bind(grid, data);
                    lblStatus.Text = "Loaded: " + DateTime.Now.ToString("HH:mm:ss") + " | " + session.Name + " (" + session.Role + ") | " + db.Connection.DataSource + " / " + db.Connection.Database;
                }
            }
            catch (Exception ex)
            {
                grid.DataSource = null;
                lblStatus.Text = "Unable to load dashboard. Use Refresh to retry.";
                MessageBox.Show(this, ex.Message, "Dashboard load error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void OpenChild(Func<Form> create)
        {
            if (session == null) return;
            try { using (var child = create()) child.ShowDialog(this); }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "Purchasing screen error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            finally { RefreshData(); }
        }
        private void btnRefresh_Click(object sender, EventArgs e) { RefreshData(); }
        private void btnRequirements_Click(object sender, EventArgs e) { OpenChild(() => new PurchaseRequirementsForm(session)); }
        private void btnEstimates_Click(object sender, EventArgs e) { OpenChild(() => new VendorEstimatesForm(session)); }
        private void btnApproval_Click(object sender, EventArgs e) { OpenChild(() => new BudgetApprovalForm(session)); }
        private void btnOrders_Click(object sender, EventArgs e) { OpenChild(() => new PurchaseOrdersForm(session)); }
        private void btnDelivery_Click(object sender, EventArgs e) { OpenChild(() => new DeliveryMonitoringForm(session)); }
        private void btnSuppliers_Click(object sender, EventArgs e) { OpenChild(() => new SuppliersForm(session)); }
    }
}

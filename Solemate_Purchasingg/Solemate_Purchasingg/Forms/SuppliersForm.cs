using System.Linq;
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using SolematePurchasing.Data;
namespace SolematePurchasing.Forms
{
    public partial class SuppliersForm : Form
    {
        private readonly EmployeeSession session;
        public SuppliersForm() { InitializeComponent(); }
        public SuppliersForm(EmployeeSession session) : this() { this.session = session; Ui.LoadLogo(logo); Shown += delegate { Ui.Safe(RefreshData); }; }
        private void RefreshData() { Ui.Bind(grid, Db.Query(db => from s in db.Suppliers orderby s.SupplierName select s)); }
        private void btnRefresh_Click(object sender, EventArgs e) { Ui.Safe(delegate { RefreshData(); }); }
        private void btnNew_Click(object sender, EventArgs e) { Ui.Safe(delegate { Ui.Open(this, new SupplierEditForm(session, null)); RefreshData(); }); }
        private void btnEdit_Click(object sender, EventArgs e) { Ui.Safe(delegate { Ui.Open(this, new SupplierEditForm(session, Ui.Selected(grid))); RefreshData(); }); }

    }
}

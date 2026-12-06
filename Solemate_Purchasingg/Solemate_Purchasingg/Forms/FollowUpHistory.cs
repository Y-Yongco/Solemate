using System.Linq;
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using SolematePurchasing.Data;
namespace SolematePurchasing.Forms
{
    public partial class FollowUpHistoryForm : Form
    {
        private readonly EmployeeSession session;
        public FollowUpHistoryForm() { InitializeComponent(); }
        public FollowUpHistoryForm(EmployeeSession session, int deliveryItemId) : this() { this.session = session; lineId = deliveryItemId; Ui.LoadLogo(logo); Shown += delegate { Ui.Safe(RefreshData); }; }
        private readonly int lineId;
        private void RefreshData() { Ui.Bind(grid, Db.Query(db => from f in db.PurchaseFollowUps join e in db.Employees on f.RecordedById equals e.EmployeeId where f.DeliveryItemId == lineId orderby f.RecordedAt descending select new { f.ActionType, f.Notes, RecordedBy = e.FullName, f.RecordedAt })); }
        private void btnRefresh_Click(object sender, EventArgs e) { Ui.Safe(delegate { RefreshData(); }); }

    }
}

using System;
using System.Linq;
using System.Windows.Forms;
using SolematePurchasing.Data;

namespace SolematePurchasing.Forms
{
    public partial class DeliveryDetailsForm : Form
    {
        private readonly EmployeeSession session;
        private readonly int poId;

        public DeliveryDetailsForm()
        {
            InitializeComponent();
        }

        public DeliveryDetailsForm(
            EmployeeSession session,
            int purchaseOrderId) : this()
        {
            this.session = session;
            this.poId = purchaseOrderId;

            Ui.LoadLogo(logo);

            cmbAction.Items.AddRange(new object[]
            {
                "Replacement",
                "Adjustment",
                "Vendor contacted",
                "Resolved"
            });

            cmbAction.SelectedIndex = 0;

            Shown += delegate
            {
                Ui.Safe(RefreshData);
            };
        }

        private void RefreshData()
        {
            Ui.Bind(grid, Db.Query(db =>
                from d in db.Deliveries
                join l in db.DeliveryItems
                    on d.DeliveryId equals l.DeliveryId
                join i in db.Items
                    on l.ItemId equals i.ItemId

                where d.PurchaseOrderId == poId

                orderby d.DateReceived, d.DeliveryId

                select new
                {
                    l.DeliveryItemId,
                    d.ReceivingNumber,
                    d.DateReceived,
                    d.ShipmentStatus,
                    i.ItemName,
                    l.QtyExpected,
                    l.QtyAccepted,
                    l.QtyRejectedOrShort,
                    l.ConditionStatus,
                    l.VarianceNotes
                }));
        }

        private void btnRefresh_Click(
            object sender, EventArgs e)
        {
            Ui.Safe(RefreshData);
        }

        private void btnFollow_Click(
            object sender, EventArgs e)
        {
            Ui.Safe(delegate
            {
                Db.Execute(db =>
                    db.usp_RecordPurchaseFollowUp(
                        Ui.Id(grid, "DeliveryItemId"),
                        Convert.ToString(cmbAction.SelectedItem),
                        txtNotes.Text.Trim(),
                        session.Id
                    ));

                txtNotes.Clear();

                MessageBox.Show(
                    "Follow-up recorded. Contact the vendor outside the application."
                );
            });
        }

        private void btnHistory_Click(
            object sender, EventArgs e)
        {
            Ui.Safe(delegate
            {
                Ui.Open(this,
                    new FollowUpHistoryForm(
                        session,
                        Ui.Id(grid, "DeliveryItemId")
                    ));
            });
        }
    }
}
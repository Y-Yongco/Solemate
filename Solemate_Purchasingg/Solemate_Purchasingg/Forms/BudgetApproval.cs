using System;
using System.Linq;
using System.Windows.Forms;
using SolematePurchasing.Data;

namespace SolematePurchasing.Forms
{
    public partial class BudgetApprovalForm : Form
    {
        private readonly EmployeeSession session;

        public BudgetApprovalForm()
        {
            InitializeComponent();

            btnApprove.Enabled = false;
            btnReject.Enabled = false;
        }

        public BudgetApprovalForm(EmployeeSession session)
            : this()
        {
            if (session == null)
                throw new ArgumentNullException("session");

            this.session = session;

            Ui.LoadLogo(logo);

            btnApprove.Enabled = session.IsAdmin;
            btnReject.Enabled = session.IsAdmin;

            Shown += delegate
            {
                Ui.Safe(RefreshData);
            };
        }

        private void RefreshData()
        {
            Ui.Bind(grid, Db.Query(db =>

                from p in db.PurchaseOrders

                join s in db.Suppliers
                    on p.SupplierId equals s.SupplierId

                join r0 in db.Requisitions
                    on p.RequisitionId
                    equals (int?)r0.RequisitionId into rr

                from r in rr.DefaultIfEmpty()

                where p.ApprovalStatus == "Pending"
                   && p.PoStatus == "Open"

                orderby p.OrderDate, p.PoNumber

                select new
                {
                    p.PurchaseOrderId,
                    p.PoNumber,
                    p.OrderDate,
                    s.SupplierName,
                    r.RequisitionNumber,
                    p.ApprovalStatus,
                    p.PoStatus,
                    p.BudgetValidated,
                    p.IssuedAt,
                    p.ReviewNotes,

                    TotalCost = db.PurchaseOrderItems
                        .Where(l =>
                            l.PurchaseOrderId ==
                            p.PurchaseOrderId)

                        .Sum(l =>
                            (decimal?)
                            (l.QtyOrdered * l.UnitCost)) ?? 0m
                }
            ));
        }

        private void btnRefresh_Click(
            object sender, EventArgs e)
        {
            Ui.Safe(RefreshData);
        }

        private void Review(bool approve)
        {
            if (session == null)
            {
                throw new InvalidOperationException(
                    "Employee session is missing. " +
                    "Please reopen the purchasing module."
                );
            }

            if (!session.IsAdmin)
            {
                throw new InvalidOperationException(
                    "Only an Admin may approve or reject purchases."
                );
            }

            int purchaseOrderId =
                Ui.Id(grid, "PurchaseOrderId");

            if (approve)
            {
                decimal totalCost =
                    Convert.ToDecimal(
                        Ui.Selected(grid)["TotalCost"]);

                if (numBudget.Value < totalCost)
                {
                    throw new InvalidOperationException(
                        "The purchase exceeds the available budget."
                    );
                }

                if (numLimit.Value < totalCost)
                {
                    throw new InvalidOperationException(
                        "The purchase exceeds the approval limit."
                    );
                }
            }
            else
            {
                if (string.IsNullOrWhiteSpace(txtNotes.Text))
                {
                    throw new InvalidOperationException(
                        "Please provide a reason for rejection."
                    );
                }
            }

            DialogResult confirmation = MessageBox.Show(
                approve
                    ? "Approve this purchase?"
                    : "Reject this purchase and record feedback?",

                "Solemate Purchasing",

                MessageBoxButtons.YesNo,

                MessageBoxIcon.Question
            );

            if (confirmation != DialogResult.Yes)
                return;

            Db.Execute(db =>
                db.usp_ReviewPurchasingDraft(
                    purchaseOrderId,
                    session.Id,
                    approve,
                    numBudget.Value,
                    numLimit.Value,
                    txtNotes.Text.Trim()
                )
            );

            MessageBox.Show(
                approve
                    ? "Purchase approved successfully."
                    : "Purchase rejected. Feedback saved.",

                "Solemate Purchasing",

                MessageBoxButtons.OK,

                MessageBoxIcon.Information
            );

            txtNotes.Clear();

            RefreshData();
        }

        private void btnApprove_Click(
            object sender, EventArgs e)
        {
            Ui.Safe(delegate
            {
                Review(true);
            });
        }

        private void btnReject_Click(
            object sender, EventArgs e)
        {
            Ui.Safe(delegate
            {
                Review(false);
            });
        }
    }
}
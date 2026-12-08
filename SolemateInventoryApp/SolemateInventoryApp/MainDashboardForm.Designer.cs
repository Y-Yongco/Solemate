using System.Drawing;
using System.Windows.Forms;

namespace SolemateInventoryApp
{
    partial class MainDashboardForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel pnlHeader, pnlCenterWrapper, pnlCard;
        private Label lblTitle, lblSession, lblStats, lblItemCount, lblLowCount, lblMovementCount;
        private Button btnInventory, btnStockIn, btnStockOut, btnHistory, btnNotifications, btnLogout;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            SuspendLayout();
            pnlHeader = new Panel { Dock = DockStyle.Top, Height = 76, Tag = "HeaderBar" };
            lblTitle = new Label { Text = "Inventory", AutoSize = true, Location = new Point(24, 10), Font = new Font("Segoe UI", 19F, FontStyle.Bold), ForeColor = Color.White };
            lblSession = new Label { Text = "User / role", Location = new Point(26, 46), AutoSize = true, ForeColor = Color.White };
            pnlHeader.Controls.Add(lblTitle); pnlHeader.Controls.Add(lblSession);
            pnlCenterWrapper = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20), AutoScroll = true };
            pnlCard = new Panel { Dock = DockStyle.Fill, MinimumSize = new Size(650, 395) };
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 5 };
            for (int i = 0; i < 3; i++) layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / 3F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 104));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            lblStats = new Label { Text = "Inventory overview", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 14F, FontStyle.Bold) };
            layout.Controls.Add(lblStats, 0, 0); layout.SetColumnSpan(lblStats, 3);
            layout.Controls.Add(CreateMetric("Products", out lblItemCount), 0, 1);
            layout.Controls.Add(CreateMetric("At / below reorder level", out lblLowCount), 1, 1);
            layout.Controls.Add(CreateMetric("Stock movements", out lblMovementCount), 2, 1);
            var actions = new Label { Text = "Inventory actions", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 12F, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft };
            layout.Controls.Add(actions, 0, 2); layout.SetColumnSpan(actions, 3);
            btnInventory = CreateAction("Browse inventory", true); btnInventory.Click += btnInventory_Click;
            btnStockIn = CreateAction("Stock in / receive", false); btnStockIn.Click += btnStockIn_Click;
            btnStockOut = CreateAction("Stock out / issue", false); btnStockOut.Click += btnStockOut_Click;
            btnHistory = CreateAction("Transaction history", false); btnHistory.Click += btnHistory_Click;
            btnNotifications = CreateAction("Notifications", false); btnNotifications.Click += btnNotifications_Click;
            btnLogout = CreateAction("Back to main menu", false); btnLogout.Click += btnLogout_Click;
            btnInventory.TabIndex = 0; btnStockIn.TabIndex = 1; btnStockOut.TabIndex = 2;
            btnHistory.TabIndex = 3; btnNotifications.TabIndex = 4; btnLogout.TabIndex = 5;
            layout.Controls.Add(btnInventory, 0, 3); layout.Controls.Add(btnStockIn, 1, 3); layout.Controls.Add(btnStockOut, 2, 3);
            layout.Controls.Add(btnHistory, 0, 4); layout.Controls.Add(btnNotifications, 1, 4); layout.Controls.Add(btnLogout, 2, 4);
            pnlCard.Controls.Add(layout); pnlCenterWrapper.Controls.Add(pnlCard);
            Controls.Add(pnlCenterWrapper); Controls.Add(pnlHeader);
            AutoScaleDimensions = new SizeF(7F, 15F); AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(920, 560); StartPosition = FormStartPosition.CenterScreen;
            Name = "MainDashboardForm"; Text = "Solemate | Inventory";
            ResumeLayout(false);
        }
        private Panel CreateMetric(string title, out Label value)
        {
            var panel = new Panel { Dock = DockStyle.Fill, Margin = new Padding(3, 3, 9, 9), Padding = new Padding(12), Tag = "Card" };
            value = new Label { Text = "—", Font = new Font("Segoe UI", 23F, FontStyle.Bold), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
            var caption = new Label { Text = title, Dock = DockStyle.Top, Height = 26, ForeColor = Color.DimGray };
            panel.Controls.Add(value); panel.Controls.Add(caption); return panel;
        }
        private Button CreateAction(string text, bool primary)
        {
            return new Button { Text = text, Dock = DockStyle.Fill, Margin = new Padding(3, 3, 9, 9), Tag = primary ? "Primary" : null };
        }
    }
}

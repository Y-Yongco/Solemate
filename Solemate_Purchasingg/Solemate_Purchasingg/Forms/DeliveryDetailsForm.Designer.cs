using System;
using System.Drawing;
using System.Windows.Forms;
namespace SolematePurchasing.Forms
{
    partial class DeliveryDetailsForm
    {
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnFollow;
        private System.Windows.Forms.Button btnHistory;
        private System.Windows.Forms.ComboBox cmbAction;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.Panel header;
        private System.Windows.Forms.PictureBox logo;
        private System.Windows.Forms.TableLayoutPanel content;
        private System.Windows.Forms.TableLayoutPanel editor;
        private System.Windows.Forms.FlowLayoutPanel actions;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private void InitializeComponent()
        {
            this.btnRefresh = new Button();
            this.btnRefresh.Name = "btnRefresh";
            this.btnFollow = new Button();
            this.btnFollow.Name = "btnFollow";
            this.btnHistory = new Button();
            this.btnHistory.Name = "btnHistory";
            this.cmbAction = new ComboBox();
            this.cmbAction.Name = "cmbAction";
            this.txtNotes = new TextBox();
            this.txtNotes.Name = "txtNotes";
            this.grid = new DataGridView();
            this.grid.Name = "grid";
            this.SuspendLayout();
            this.header = new Panel();
            this.header.Name = "header";
            this.header.Dock = DockStyle.Top;
            this.header.Height = 104;
            this.header.BackColor = Color.FromArgb(204, 12, 49);

            this.logo = new PictureBox();
            this.logo.Name = "logo";
            this.logo.Location = new Point(18, 12);
            this.logo.Size = new Size(80, 80);
            this.logo.SizeMode = PictureBoxSizeMode.Zoom;
            this.logo.BackColor = Color.White;

            this.header.Controls.Add(logo);
            this.label1 = new Label();
            this.label1.Name = "label1";
            this.label1.Text = "Delivery Records";
            this.label1.ForeColor = Color.White;
            this.label1.Font = new Font("Segoe UI", 23, FontStyle.Bold);
            this.label1.Location = new Point(116, 13);
            this.label1.AutoSize = true;
            this.header.Controls.Add(this.label1);
            this.label2 = new Label();
            this.label2.Name = "label2";
            this.label2.Text = "Recorded inspections and discrepancies for the selected purchase order.";
            this.label2.ForeColor = Color.White;
            this.label2.Font = new Font("Segoe UI", 10);
            this.label2.Location = new Point(120, 60);
            this.label2.AutoSize = true;
            this.header.Controls.Add(this.label2);
            this.content = new TableLayoutPanel();
            this.content.Name = "content";
            this.content.Dock = DockStyle.Fill;
            this.content.Padding = new Padding(22);
            this.content.ColumnCount = 1;
            this.content.RowCount = 3;

            this.content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            this.editor = new TableLayoutPanel();
            this.editor.Name = "editor";
            this.editor.Dock = DockStyle.Fill;
            this.editor.ColumnCount = 2;
            this.editor.RowCount = 2;
            this.editor.Padding = new Padding(0, 4, 0, 8);

            this.editor.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 240)); this.editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            this.editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            this.label3 = new Label();
            this.label3.Name = "label3";
            this.label3.Text = "Follow-up action";
            this.label3.Dock = DockStyle.Fill;
            this.label3.TextAlign = ContentAlignment.MiddleLeft;
            this.label3.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.editor.Controls.Add(this.label3, 0, 0);
            this.cmbAction.Dock = DockStyle.Fill; this.cmbAction.Margin = new Padding(4, 5, 4, 5);
            this.cmbAction.DropDownStyle = ComboBoxStyle.DropDownList;
            this.editor.Controls.Add(cmbAction, 1, 0);
            this.editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            this.label4 = new Label();
            this.label4.Name = "label4";
            this.label4.Text = "Follow-up notes";
            this.label4.Dock = DockStyle.Fill;
            this.label4.TextAlign = ContentAlignment.MiddleLeft;
            this.label4.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.editor.Controls.Add(this.label4, 0, 1);
            this.txtNotes.Dock = DockStyle.Fill; this.txtNotes.Margin = new Padding(4, 5, 4, 5);
            this.txtNotes.MaxLength = 255;
            this.editor.Controls.Add(txtNotes, 1, 1);
            this.content.RowStyles.Add(new RowStyle(SizeType.Absolute, 98)); this.content.Controls.Add(editor, 0, 0);
            this.grid.Dock = DockStyle.Fill; this.grid.BackgroundColor = Color.White; this.grid.BorderStyle = BorderStyle.FixedSingle;
            this.grid.ReadOnly = true; this.grid.AllowUserToAddRows = false; this.grid.AllowUserToDeleteRows = false; this.grid.MultiSelect = false; this.grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect; this.grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.grid.RowHeadersVisible = false; this.grid.EnableHeadersVisualStyles = false; this.grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(204, 12, 49); this.grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White; this.grid.ColumnHeadersHeight = 36; this.grid.RowTemplate.Height = 32;
            this.grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 226, 233); this.grid.DefaultCellStyle.SelectionForeColor = Color.Black; this.grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);
            this.content.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); this.content.Controls.Add(grid, 0, 1);
            this.actions = new FlowLayoutPanel();
            this.actions.Name = "actions";
            this.actions.Dock = DockStyle.Fill;
            this.actions.WrapContents = true;
            this.actions.AutoScroll = true;
            this.actions.Padding = new Padding(0, 9, 0, 0);

            this.btnRefresh.Text = "Refresh"; this.btnRefresh.AutoSize = true; this.btnRefresh.MinimumSize = new Size(128, 39); this.btnRefresh.FlatStyle = FlatStyle.Flat; this.btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(204, 12, 49); this.btnRefresh.BackColor = Color.FromArgb(204, 12, 49); this.btnRefresh.ForeColor = Color.White; this.btnRefresh.Font = new Font("Segoe UI", 10, FontStyle.Bold); this.btnRefresh.Cursor = Cursors.Hand; this.btnRefresh.Margin = new Padding(0, 0, 8, 8);
            this.btnRefresh.Click += new EventHandler(btnRefresh_Click); this.actions.Controls.Add(btnRefresh);
            this.btnFollow.Text = "Record vendor follow-up"; this.btnFollow.AutoSize = true; this.btnFollow.MinimumSize = new Size(128, 39); this.btnFollow.FlatStyle = FlatStyle.Flat; this.btnFollow.FlatAppearance.BorderColor = Color.FromArgb(204, 12, 49); this.btnFollow.BackColor = Color.FromArgb(204, 12, 49); this.btnFollow.ForeColor = Color.White; this.btnFollow.Font = new Font("Segoe UI", 10, FontStyle.Bold); this.btnFollow.Cursor = Cursors.Hand; this.btnFollow.Margin = new Padding(0, 0, 8, 8);
            this.btnFollow.Click += new EventHandler(btnFollow_Click); this.actions.Controls.Add(btnFollow);
            this.btnHistory.Text = "View follow-up history"; this.btnHistory.AutoSize = true; this.btnHistory.MinimumSize = new Size(128, 39); this.btnHistory.FlatStyle = FlatStyle.Flat; this.btnHistory.FlatAppearance.BorderColor = Color.FromArgb(204, 12, 49); this.btnHistory.BackColor = Color.FromArgb(204, 12, 49); this.btnHistory.ForeColor = Color.White; this.btnHistory.Font = new Font("Segoe UI", 10, FontStyle.Bold); this.btnHistory.Cursor = Cursors.Hand; this.btnHistory.Margin = new Padding(0, 0, 8, 8);
            this.btnHistory.Click += new EventHandler(btnHistory_Click); this.actions.Controls.Add(btnHistory);
            this.content.RowStyles.Add(new RowStyle(SizeType.Absolute, 108)); this.content.Controls.Add(actions, 0, 2);
            this.Controls.Add(content); this.Controls.Add(header);
            this.BackColor = Color.White; this.ForeColor = Color.FromArgb(28, 28, 28); this.Font = new Font("Segoe UI", 10); this.AutoScaleMode = AutoScaleMode.Font; this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Solemate Management System - Delivery Records"; this.ClientSize = new Size(1120, 650); this.MinimumSize = new Size(850, 550);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

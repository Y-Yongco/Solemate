using System;
using System.Drawing;
using System.Windows.Forms;
namespace SolematePurchasing.Forms
{
    partial class SuppliersForm
    {
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.Panel header;
        private System.Windows.Forms.PictureBox logo;
        private System.Windows.Forms.TableLayoutPanel content;
        private System.Windows.Forms.FlowLayoutPanel actions;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private void InitializeComponent()
        {
            this.btnRefresh = new Button();
            this.btnRefresh.Name = "btnRefresh";
            this.btnNew = new Button();
            this.btnNew.Name = "btnNew";
            this.btnEdit = new Button();
            this.btnEdit.Name = "btnEdit";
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
            this.label1.Text = "Suppliers";
            this.label1.ForeColor = Color.White;
            this.label1.Font = new Font("Segoe UI", 23, FontStyle.Bold);
            this.label1.Location = new Point(116, 13);
            this.label1.AutoSize = true;
            this.header.Controls.Add(this.label1);
            this.label2 = new Label();
            this.label2.Name = "label2";
            this.label2.Text = "Maintain supplier contact information.";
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
            this.content.RowCount = 2;

            this.content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            this.grid.Dock = DockStyle.Fill; this.grid.BackgroundColor = Color.White; this.grid.BorderStyle = BorderStyle.FixedSingle;
            this.grid.ReadOnly = true; this.grid.AllowUserToAddRows = false; this.grid.AllowUserToDeleteRows = false; this.grid.MultiSelect = false; this.grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect; this.grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            this.grid.RowHeadersVisible = false; this.grid.EnableHeadersVisualStyles = false; this.grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(204, 12, 49); this.grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White; this.grid.ColumnHeadersHeight = 36; this.grid.RowTemplate.Height = 32;
            this.grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 226, 233); this.grid.DefaultCellStyle.SelectionForeColor = Color.Black; this.grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);
            this.content.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); this.content.Controls.Add(grid, 0, 0);
            this.actions = new FlowLayoutPanel();
            this.actions.Name = "actions";
            this.actions.Dock = DockStyle.Fill;
            this.actions.WrapContents = true;
            this.actions.AutoScroll = true;
            this.actions.Padding = new Padding(0, 9, 0, 0);

            this.btnRefresh.Text = "Refresh"; this.btnRefresh.AutoSize = true; this.btnRefresh.MinimumSize = new Size(128, 39); this.btnRefresh.FlatStyle = FlatStyle.Flat; this.btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(204, 12, 49); this.btnRefresh.BackColor = Color.FromArgb(204, 12, 49); this.btnRefresh.ForeColor = Color.White; this.btnRefresh.Font = new Font("Segoe UI", 10, FontStyle.Bold); this.btnRefresh.Cursor = Cursors.Hand; this.btnRefresh.Margin = new Padding(0, 0, 8, 8);
            this.btnRefresh.Click += new EventHandler(btnRefresh_Click); this.actions.Controls.Add(btnRefresh);
            this.btnNew.Text = "New supplier"; this.btnNew.AutoSize = true; this.btnNew.MinimumSize = new Size(128, 39); this.btnNew.FlatStyle = FlatStyle.Flat; this.btnNew.FlatAppearance.BorderColor = Color.FromArgb(204, 12, 49); this.btnNew.BackColor = Color.FromArgb(204, 12, 49); this.btnNew.ForeColor = Color.White; this.btnNew.Font = new Font("Segoe UI", 10, FontStyle.Bold); this.btnNew.Cursor = Cursors.Hand; this.btnNew.Margin = new Padding(0, 0, 8, 8);
            this.btnNew.Click += new EventHandler(btnNew_Click); this.actions.Controls.Add(btnNew);
            this.btnEdit.Text = "Edit selected"; this.btnEdit.AutoSize = true; this.btnEdit.MinimumSize = new Size(128, 39); this.btnEdit.FlatStyle = FlatStyle.Flat; this.btnEdit.FlatAppearance.BorderColor = Color.FromArgb(204, 12, 49); this.btnEdit.BackColor = Color.FromArgb(204, 12, 49); this.btnEdit.ForeColor = Color.White; this.btnEdit.Font = new Font("Segoe UI", 10, FontStyle.Bold); this.btnEdit.Cursor = Cursors.Hand; this.btnEdit.Margin = new Padding(0, 0, 8, 8);
            this.btnEdit.Click += new EventHandler(btnEdit_Click); this.actions.Controls.Add(btnEdit);
            this.content.RowStyles.Add(new RowStyle(SizeType.Absolute, 108)); this.content.Controls.Add(actions, 0, 1);
            this.Controls.Add(content); this.Controls.Add(header);
            this.BackColor = Color.White; this.ForeColor = Color.FromArgb(28, 28, 28); this.Font = new Font("Segoe UI", 10); this.AutoScaleMode = AutoScaleMode.Font; this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Solemate Management System - Suppliers"; this.ClientSize = new Size(1120, 650); this.MinimumSize = new Size(850, 550);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

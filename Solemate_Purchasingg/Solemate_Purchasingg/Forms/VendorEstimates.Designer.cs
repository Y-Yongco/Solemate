using System;
using System.Drawing;
using System.Windows.Forms;
namespace SolematePurchasing.Forms
{
    partial class VendorEstimatesForm
    {
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnRecord;
        private System.Windows.Forms.Button btnDraft;
        private System.Windows.Forms.TextBox txtPo;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.Panel header;
        private System.Windows.Forms.PictureBox logo;
        private System.Windows.Forms.TableLayoutPanel content;
        private System.Windows.Forms.TableLayoutPanel editor;
        private System.Windows.Forms.FlowLayoutPanel actions;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private void InitializeComponent()
        {
            this.btnRefresh = new Button();
            this.btnRefresh.Name = "btnRefresh";
            this.btnRecord = new Button();
            this.btnRecord.Name = "btnRecord";
            this.btnDraft = new Button();
            this.btnDraft.Name = "btnDraft";
            this.txtPo = new TextBox();
            this.txtPo.Name = "txtPo";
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
            this.label1.Text = "Vendor Estimates";
            this.label1.ForeColor = Color.White;
            this.label1.Font = new Font("Segoe UI", 23, FontStyle.Bold);
            this.label1.Location = new Point(116, 13);
            this.label1.AutoSize = true;
            this.header.Controls.Add(this.label1);
            this.label2 = new Label();
            this.label2.Name = "label2";
            this.label2.Text = "Record supplier prices and select an estimate to prepare a draft PO.";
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
            this.editor.RowCount = 1;
            this.editor.Padding = new Padding(0, 4, 0, 8);

            this.editor.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 240)); this.editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            this.editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            this.label3 = new Label();
            this.label3.Name = "label3";
            this.label3.Text = "PO number (for selected estimate)";
            this.label3.Dock = DockStyle.Fill;
            this.label3.TextAlign = ContentAlignment.MiddleLeft;
            this.label3.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.editor.Controls.Add(this.label3, 0, 0);
            this.txtPo.Dock = DockStyle.Fill; this.txtPo.Margin = new Padding(4, 5, 4, 5);
            this.txtPo.MaxLength = 40;
            this.editor.Controls.Add(txtPo, 1, 0);
            this.content.RowStyles.Add(new RowStyle(SizeType.Absolute, 56)); this.content.Controls.Add(editor, 0, 0);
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
            this.btnRecord.Text = "Record estimate"; this.btnRecord.AutoSize = true; this.btnRecord.MinimumSize = new Size(128, 39); this.btnRecord.FlatStyle = FlatStyle.Flat; this.btnRecord.FlatAppearance.BorderColor = Color.FromArgb(204, 12, 49); this.btnRecord.BackColor = Color.FromArgb(204, 12, 49); this.btnRecord.ForeColor = Color.White; this.btnRecord.Font = new Font("Segoe UI", 10, FontStyle.Bold); this.btnRecord.Cursor = Cursors.Hand; this.btnRecord.Margin = new Padding(0, 0, 8, 8);
            this.btnRecord.Click += new EventHandler(btnRecord_Click); this.actions.Controls.Add(btnRecord);
            this.btnDraft.Text = "Create PO draft"; this.btnDraft.AutoSize = true; this.btnDraft.MinimumSize = new Size(128, 39); this.btnDraft.FlatStyle = FlatStyle.Flat; this.btnDraft.FlatAppearance.BorderColor = Color.FromArgb(204, 12, 49); this.btnDraft.BackColor = Color.FromArgb(204, 12, 49); this.btnDraft.ForeColor = Color.White; this.btnDraft.Font = new Font("Segoe UI", 10, FontStyle.Bold); this.btnDraft.Cursor = Cursors.Hand; this.btnDraft.Margin = new Padding(0, 0, 8, 8);
            this.btnDraft.Click += new EventHandler(btnDraft_Click); this.actions.Controls.Add(btnDraft);
            this.content.RowStyles.Add(new RowStyle(SizeType.Absolute, 108)); this.content.Controls.Add(actions, 0, 2);
            this.Controls.Add(content); this.Controls.Add(header);
            this.BackColor = Color.White; this.ForeColor = Color.FromArgb(28, 28, 28); this.Font = new Font("Segoe UI", 10); this.AutoScaleMode = AutoScaleMode.Font; this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Solemate Management System - Vendor Estimates"; this.ClientSize = new Size(1120, 650); this.MinimumSize = new Size(850, 550);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

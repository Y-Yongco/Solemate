using System;
using System.Drawing;
using System.Windows.Forms;

namespace SolematePurchasing.Forms
{
    partial class RecordEstimateForm
    {
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.ComboBox cmbSupplier;
        private System.Windows.Forms.NumericUpDown numQty;
        private System.Windows.Forms.NumericUpDown numCost;
        private System.Windows.Forms.TextBox txtReference;
        private System.Windows.Forms.Panel header;
        private System.Windows.Forms.PictureBox logo;
        private System.Windows.Forms.TableLayoutPanel content;
        private System.Windows.Forms.TableLayoutPanel editor;
        private System.Windows.Forms.FlowLayoutPanel actions;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;

        private void InitializeComponent()
        {
            this.btnSave = new Button();
            this.btnSave.Name = "btnSave";

            this.cmbSupplier = new ComboBox();
            this.cmbSupplier.Name = "cmbSupplier";

            this.numQty = new NumericUpDown();
            this.numQty.Name = "numQty";

            this.numCost = new NumericUpDown();
            this.numCost.Name = "numCost";

            this.txtReference = new TextBox();
            this.txtReference.Name = "txtReference";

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
            this.label1.Text = "Record Vendor Estimate";
            this.label1.ForeColor = Color.White;
            this.label1.Font = new Font("Segoe UI", 23, FontStyle.Bold);
            this.label1.Location = new Point(116, 13);
            this.label1.AutoSize = true;
            this.header.Controls.Add(this.label1);

            this.label2 = new Label();
            this.label2.Name = "label2";
            this.label2.Text = "Choose a supplier and enter the vendor’s quoted price.";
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

            this.editor = new TableLayoutPanel();
            this.editor.Name = "editor";
            this.editor.Dock = DockStyle.Fill;
            this.editor.ColumnCount = 2;
            this.editor.RowCount = 4;
            this.editor.Padding = new Padding(0, 4, 0, 8);

            this.editor.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 240));
            this.editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            this.editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            this.label3 = new Label();
            this.label3.Name = "label3";
            this.label3.Text = "Supplier";
            this.label3.Dock = DockStyle.Fill;
            this.label3.TextAlign = ContentAlignment.MiddleLeft;
            this.label3.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.editor.Controls.Add(this.label3, 0, 0);

            this.cmbSupplier.Dock = DockStyle.Fill;
            this.cmbSupplier.Margin = new Padding(4, 5, 4, 5);
            this.cmbSupplier.DropDownStyle = ComboBoxStyle.DropDownList;
            this.editor.Controls.Add(cmbSupplier, 1, 0);

            this.editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            this.label4 = new Label();
            this.label4.Name = "label4";
            this.label4.Text = "Quantity";
            this.label4.Dock = DockStyle.Fill;
            this.label4.TextAlign = ContentAlignment.MiddleLeft;
            this.label4.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.editor.Controls.Add(this.label4, 0, 1);

            this.numQty.Dock = DockStyle.Fill;
            this.numQty.Margin = new Padding(4, 5, 4, 5);
            this.numQty.Maximum = 999999999M;
            this.numQty.DecimalPlaces = 0;
            this.numQty.ThousandsSeparator = true;
            this.numQty.Minimum = 1M;
            this.numQty.Value = 1M;
            this.editor.Controls.Add(numQty, 1, 1);

            this.editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            this.label5 = new Label();
            this.label5.Name = "label5";
            this.label5.Text = "Unit cost (PHP)";
            this.label5.Dock = DockStyle.Fill;
            this.label5.TextAlign = ContentAlignment.MiddleLeft;
            this.label5.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.editor.Controls.Add(this.label5, 0, 2);

            this.numCost.Dock = DockStyle.Fill;
            this.numCost.Margin = new Padding(4, 5, 4, 5);
            this.numCost.Maximum = 999999999M;
            this.numCost.DecimalPlaces = 2;
            this.numCost.ThousandsSeparator = true;
            this.editor.Controls.Add(numCost, 1, 2);

            this.editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            this.label6 = new Label();
            this.label6.Name = "label6";
            this.label6.Text = "Vendor quote / estimate reference";
            this.label6.Dock = DockStyle.Fill;
            this.label6.TextAlign = ContentAlignment.MiddleLeft;
            this.label6.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.editor.Controls.Add(this.label6, 0, 3);

            this.txtReference.Dock = DockStyle.Fill;
            this.txtReference.Margin = new Padding(4, 5, 4, 5);
            this.txtReference.MaxLength = 80;
            this.editor.Controls.Add(txtReference, 1, 3);

            this.content.RowStyles.Add(new RowStyle(SizeType.Absolute, 182));
            this.content.Controls.Add(editor, 0, 0);

            this.actions = new FlowLayoutPanel();
            this.actions.Name = "actions";
            this.actions.Dock = DockStyle.Fill;
            this.actions.WrapContents = true;
            this.actions.AutoScroll = true;
            this.actions.Padding = new Padding(0, 9, 0, 0);

            this.btnSave.Text = "Save estimate";
            this.btnSave.AutoSize = true;
            this.btnSave.MinimumSize = new Size(128, 39);
            this.btnSave.FlatStyle = FlatStyle.Flat;
            this.btnSave.FlatAppearance.BorderColor = Color.FromArgb(204, 12, 49);
            this.btnSave.BackColor = Color.FromArgb(204, 12, 49);
            this.btnSave.ForeColor = Color.White;
            this.btnSave.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.btnSave.Cursor = Cursors.Hand;
            this.btnSave.Margin = new Padding(0, 0, 8, 8);
            this.btnSave.Click += new EventHandler(btnSave_Click);
            this.actions.Controls.Add(btnSave);

            this.content.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            this.content.Controls.Add(actions, 0, 1);

            this.Controls.Add(content);
            this.Controls.Add(header);

            this.BackColor = Color.White;
            this.ForeColor = Color.FromArgb(28, 28, 28);
            this.Font = new Font("Segoe UI", 10);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Solemate Management System - Record Vendor Estimate";
            this.ClientSize = new Size(670, 400);
            this.MinimumSize = new Size(600, 380);

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
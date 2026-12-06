using System;
using System.Drawing;
using System.Windows.Forms;
namespace SolematePurchasing.Forms
{
    partial class SupplierEditForm
    {
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.TextBox txtContact;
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
        private void InitializeComponent()
        {
            this.btnSave = new Button();
            this.btnSave.Name = "btnSave";
            this.txtName = new TextBox();
            this.txtName.Name = "txtName";
            this.txtAddress = new TextBox();
            this.txtAddress.Name = "txtAddress";
            this.txtContact = new TextBox();
            this.txtContact.Name = "txtContact";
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
            this.label1.Text = "Supplier Details";
            this.label1.ForeColor = Color.White;
            this.label1.Font = new Font("Segoe UI", 23, FontStyle.Bold);
            this.label1.Location = new Point(116, 13);
            this.label1.AutoSize = true;
            this.header.Controls.Add(this.label1);
            this.label2 = new Label();
            this.label2.Name = "label2";
            this.label2.Text = "Enter supplier information.";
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
            this.editor.RowCount = 3;
            this.editor.Padding = new Padding(0, 4, 0, 8);

            this.editor.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 240)); this.editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            this.editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            this.label3 = new Label();
            this.label3.Name = "label3";
            this.label3.Text = "Supplier name";
            this.label3.Dock = DockStyle.Fill;
            this.label3.TextAlign = ContentAlignment.MiddleLeft;
            this.label3.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.editor.Controls.Add(this.label3, 0, 0);
            this.txtName.Dock = DockStyle.Fill; this.txtName.Margin = new Padding(4, 5, 4, 5);
            this.txtName.MaxLength = 120;
            this.editor.Controls.Add(txtName, 1, 0);
            this.editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            this.label4 = new Label();
            this.label4.Name = "label4";
            this.label4.Text = "Address";
            this.label4.Dock = DockStyle.Fill;
            this.label4.TextAlign = ContentAlignment.MiddleLeft;
            this.label4.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.editor.Controls.Add(this.label4, 0, 1);
            this.txtAddress.Dock = DockStyle.Fill; this.txtAddress.Margin = new Padding(4, 5, 4, 5);
            this.txtAddress.MaxLength = 255;
            this.editor.Controls.Add(txtAddress, 1, 1);
            this.editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            this.label5 = new Label();
            this.label5.Name = "label5";
            this.label5.Text = "Contact information";
            this.label5.Dock = DockStyle.Fill;
            this.label5.TextAlign = ContentAlignment.MiddleLeft;
            this.label5.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.editor.Controls.Add(this.label5, 0, 2);
            this.txtContact.Dock = DockStyle.Fill; this.txtContact.Margin = new Padding(4, 5, 4, 5);
            this.txtContact.MaxLength = 120;
            this.editor.Controls.Add(txtContact, 1, 2);
            this.content.RowStyles.Add(new RowStyle(SizeType.Absolute, 140)); this.content.Controls.Add(editor, 0, 0);
            this.actions = new FlowLayoutPanel();
            this.actions.Name = "actions";
            this.actions.Dock = DockStyle.Fill;
            this.actions.WrapContents = true;
            this.actions.AutoScroll = true;
            this.actions.Padding = new Padding(0, 9, 0, 0);

            this.btnSave.Text = "Save supplier"; this.btnSave.AutoSize = true; this.btnSave.MinimumSize = new Size(128, 39); this.btnSave.FlatStyle = FlatStyle.Flat; this.btnSave.FlatAppearance.BorderColor = Color.FromArgb(204, 12, 49); this.btnSave.BackColor = Color.FromArgb(204, 12, 49); this.btnSave.ForeColor = Color.White; this.btnSave.Font = new Font("Segoe UI", 10, FontStyle.Bold); this.btnSave.Cursor = Cursors.Hand; this.btnSave.Margin = new Padding(0, 0, 8, 8);
            this.btnSave.Click += new EventHandler(btnSave_Click); this.actions.Controls.Add(btnSave);
            this.content.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); this.content.Controls.Add(actions, 0, 1);
            this.Controls.Add(content); this.Controls.Add(header);
            this.BackColor = Color.White; this.ForeColor = Color.FromArgb(28, 28, 28); this.Font = new Font("Segoe UI", 10); this.AutoScaleMode = AutoScaleMode.Font; this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Solemate Management System - Supplier Details"; this.ClientSize = new Size(670, 400); this.MinimumSize = new Size(600, 380);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

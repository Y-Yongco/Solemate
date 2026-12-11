using System;
using System.Drawing;
using System.Windows.Forms;

namespace SolemateSystem
{
    partial class FrmLogin
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel leftPanel;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Label lblFooter;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.CheckBox chkShowPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnExit;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.leftPanel = new System.Windows.Forms.Panel();
            this.lblBrand = new System.Windows.Forms.Label();
            this.lblHeading = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.lblPassword = new System.Windows.Forms.Label();
            this.lblFooter = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.chkShowPassword = new System.Windows.Forms.CheckBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();

            this.leftPanel.SuspendLayout();
            this.SuspendLayout();

            // ==========================================
            // LEFT BRANDING PANEL
            // ==========================================

            this.leftPanel.Name = "leftPanel";

            this.leftPanel.BackColor =
                System.Drawing.Color.FromArgb(200, 16, 46);

            this.leftPanel.Location =
                new System.Drawing.Point(0, 0);

            this.leftPanel.Size =
                new System.Drawing.Size(360, 550);

            // ==========================================
            // SOLEMATE BRAND NAME
            // ==========================================

            this.lblBrand.Name = "lblBrand";

            this.lblBrand.Text = "SOLEMATE";

            this.lblBrand.Font = new System.Drawing.Font(
                "Segoe UI", 30,
                System.Drawing.FontStyle.Bold);

            this.lblBrand.ForeColor =
                System.Drawing.Color.White;

            this.lblBrand.Location =
                new System.Drawing.Point(30, 115);

            this.lblBrand.Size =
                new System.Drawing.Size(310, 65);

            // ==========================================
            // SYSTEM TITLE
            // ==========================================

            this.lblHeading.Name = "lblHeading";

            this.lblHeading.Text =
                "Management\nSystem";

            this.lblHeading.Font = new System.Drawing.Font(
                "Segoe UI", 25,
                System.Drawing.FontStyle.Bold);

            this.lblHeading.ForeColor =
                System.Drawing.Color.White;

            this.lblHeading.Location =
                new System.Drawing.Point(30, 195);

            this.lblHeading.Size =
                new System.Drawing.Size(310, 110);

            // ==========================================
            // SYSTEM DESCRIPTION
            // ==========================================

            this.lblDescription.Name = "lblDescription";

            this.lblDescription.Text =
                "A centralized platform for managing " +
                "business operations efficiently.";

            this.lblDescription.Font =
                new System.Drawing.Font("Segoe UI", 12);

            this.lblDescription.ForeColor =
                System.Drawing.Color.White;

            this.lblDescription.Location =
                new System.Drawing.Point(35, 325);

            this.lblDescription.Size =
                new System.Drawing.Size(285, 100);

            this.leftPanel.Controls.Add(this.lblBrand);
            this.leftPanel.Controls.Add(this.lblHeading);
            this.leftPanel.Controls.Add(this.lblDescription);

            // ==========================================
            // WELCOME LABEL
            // ==========================================

            this.lblWelcome.Name = "lblWelcome";

            this.lblWelcome.Text = "Welcome back!";

            this.lblWelcome.Font = new System.Drawing.Font(
                "Segoe UI", 28,
                System.Drawing.FontStyle.Bold);

            this.lblWelcome.ForeColor =
                System.Drawing.Color.FromArgb(37, 37, 37);

            this.lblWelcome.Location =
                new System.Drawing.Point(420, 55);

            this.lblWelcome.Size =
                new System.Drawing.Size(420, 55);

            // ==========================================
            // LOGIN SUBTITLE
            // ==========================================

            this.lblSubtitle.Name = "lblSubtitle";

            this.lblSubtitle.Text =
                "Sign in to your Solemate account.";

            this.lblSubtitle.Font =
                new System.Drawing.Font("Segoe UI", 12);

            this.lblSubtitle.ForeColor =
                System.Drawing.Color.Gray;

            this.lblSubtitle.Location =
                new System.Drawing.Point(420, 115);

            this.lblSubtitle.Size =
                new System.Drawing.Size(420, 30);

            // ==========================================
            // USERNAME LABEL
            // ==========================================

            this.lblUsername.Name = "lblUsername";

            this.lblUsername.Text = "Username";

            this.lblUsername.Font = new System.Drawing.Font(
                "Segoe UI", 11,
                System.Drawing.FontStyle.Bold);

            this.lblUsername.Location =
                new System.Drawing.Point(420, 170);

            this.lblUsername.Size =
                new System.Drawing.Size(420, 25);

            // ==========================================
            // USERNAME TEXTBOX
            // ==========================================

            this.txtUsername.Name = "txtUsername";

            this.txtUsername.Location =
                new System.Drawing.Point(420, 200);

            this.txtUsername.Size =
                new System.Drawing.Size(420, 35);

            this.txtUsername.Font =
                new System.Drawing.Font("Segoe UI", 14);

            this.txtUsername.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;

            this.txtUsername.MaxLength = 50;
            this.txtUsername.TabIndex = 0;

            // ==========================================
            // PASSWORD LABEL
            // ==========================================

            this.lblPassword.Name = "lblPassword";

            this.lblPassword.Text = "Password";

            this.lblPassword.Font = new System.Drawing.Font(
                "Segoe UI", 11,
                System.Drawing.FontStyle.Bold);

            this.lblPassword.Location =
                new System.Drawing.Point(420, 250);

            this.lblPassword.Size =
                new System.Drawing.Size(420, 25);

            // ==========================================
            // PASSWORD TEXTBOX
            // ==========================================

            this.txtPassword.Name = "txtPassword";

            this.txtPassword.Location =
                new System.Drawing.Point(420, 280);

            this.txtPassword.Size =
                new System.Drawing.Size(420, 35);

            this.txtPassword.Font =
                new System.Drawing.Font("Segoe UI", 14);

            this.txtPassword.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;

            this.txtPassword.UseSystemPasswordChar = true;

            this.txtPassword.TabIndex = 1;

            // ==========================================
            // SHOW PASSWORD CHECKBOX
            // ==========================================

            this.chkShowPassword.Name = "chkShowPassword";

            this.chkShowPassword.Text = "Show password";

            this.chkShowPassword.Location =
                new System.Drawing.Point(420, 325);

            this.chkShowPassword.AutoSize = true;

            this.chkShowPassword.Font =
                new System.Drawing.Font("Segoe UI", 10);

            this.chkShowPassword.TabIndex = 2;

            this.chkShowPassword.CheckedChanged +=
                new System.EventHandler(
                    this.chkShowPassword_CheckedChanged);

            // ==========================================
            // SIGN IN BUTTON
            // ==========================================

            this.btnLogin.Name = "btnLogin";

            this.btnLogin.Text = "SIGN IN";

            this.btnLogin.Location =
                new System.Drawing.Point(420, 370);

            this.btnLogin.Size =
                new System.Drawing.Size(420, 48);

            this.btnLogin.BackColor =
                System.Drawing.Color.FromArgb(200, 16, 46);

            this.btnLogin.ForeColor =
                System.Drawing.Color.White;

            this.btnLogin.Font = new System.Drawing.Font(
                "Segoe UI", 11,
                System.Drawing.FontStyle.Bold);

            this.btnLogin.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;

            this.btnLogin.FlatAppearance.BorderSize = 0;

            this.btnLogin.FlatAppearance.MouseOverBackColor =
                System.Drawing.Color.FromArgb(163, 13, 37);

            this.btnLogin.FlatAppearance.MouseDownBackColor =
                System.Drawing.Color.FromArgb(163, 13, 37);

            this.btnLogin.Cursor =
                System.Windows.Forms.Cursors.Hand;

            this.btnLogin.UseVisualStyleBackColor = false;

            this.btnLogin.TabIndex = 3;

            this.btnLogin.Click +=
                new System.EventHandler(this.btnLogin_Click);

            // ==========================================
            // EXIT BUTTON
            // ==========================================

            this.btnExit.Name = "btnExit";

            this.btnExit.Text = "EXIT";

            this.btnExit.Location =
                new System.Drawing.Point(420, 430);

            this.btnExit.Size =
                new System.Drawing.Size(420, 42);

            this.btnExit.BackColor =
                System.Drawing.Color.White;

            this.btnExit.ForeColor =
                System.Drawing.Color.FromArgb(200, 16, 46);

            this.btnExit.Font = new System.Drawing.Font(
                "Segoe UI", 10,
                System.Drawing.FontStyle.Bold);

            this.btnExit.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;

            this.btnExit.FlatAppearance.BorderSize = 1;

            this.btnExit.FlatAppearance.BorderColor =
                System.Drawing.Color.FromArgb(200, 16, 46);

            this.btnExit.FlatAppearance.MouseOverBackColor =
                System.Drawing.Color.FromArgb(255, 240, 242);

            this.btnExit.FlatAppearance.MouseDownBackColor =
                System.Drawing.Color.FromArgb(255, 240, 242);

            this.btnExit.Cursor =
                System.Windows.Forms.Cursors.Hand;

            this.btnExit.UseVisualStyleBackColor = false;

            this.btnExit.TabIndex = 4;

            this.btnExit.Click +=
                new System.EventHandler(this.btnExit_Click);

            // ==========================================
            // FOOTER
            // ==========================================

            this.lblFooter.Name = "lblFooter";

            this.lblFooter.Text =
                "Authorized personnel only";

            this.lblFooter.Font =
                new System.Drawing.Font("Segoe UI", 10);

            this.lblFooter.ForeColor =
                System.Drawing.Color.Gray;

            this.lblFooter.Location =
                new System.Drawing.Point(420, 495);

            this.lblFooter.Size =
                new System.Drawing.Size(420, 25);

            this.lblFooter.TextAlign =
                System.Drawing.ContentAlignment.MiddleCenter;

            // ==========================================
            // MAIN FORM SETTINGS
            // ==========================================

            this.AutoScaleDimensions =
                new System.Drawing.SizeF(7F, 15F);

            this.AutoScaleMode =
                System.Windows.Forms.AutoScaleMode.Font;

            this.ClientSize =
                new System.Drawing.Size(900, 550);

            this.BackColor =
                System.Drawing.Color.White;

            this.Font =
                new System.Drawing.Font("Segoe UI", 9);

            this.FormBorderStyle =
                System.Windows.Forms.FormBorderStyle.FixedSingle;

            this.MaximizeBox = false;

            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterScreen;

            this.Name = "FrmLogin";

            this.Text = "Solemate Management System - Login";

            this.AcceptButton = this.btnLogin;

            // ==========================================
            // ADD CONTROLS TO FORM
            // ==========================================

            this.Controls.Add(this.leftPanel);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.lblUsername);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.chkShowPassword);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.lblFooter);

            this.leftPanel.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
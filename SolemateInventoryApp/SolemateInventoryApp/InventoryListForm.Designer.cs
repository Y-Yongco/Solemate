namespace SolemateInventoryApp
{
    partial class InventoryListForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel pageLayout, footerLayout;
        private System.Windows.Forms.Panel pnlFilters, pnlGrid;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSearch, lblStatusFilter, lblCount;
        private System.Windows.Forms.ComboBox cboStatusFilter;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnClearSearch;
        private System.Windows.Forms.DataGridView dgvItems;
        private System.Windows.Forms.Label lblEmptyState;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnAcknowledgeLowStock;
        private System.Windows.Forms.Button btnBack;

        protected override void Dispose(bool disposing)
        {
            if (disposing) { _searchTimer.Dispose(); if (components != null) components.Dispose(); }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pageLayout = new System.Windows.Forms.TableLayoutPanel();
            this.footerLayout = new System.Windows.Forms.TableLayoutPanel();
            this.pnlFilters = new System.Windows.Forms.Panel();
            this.pnlGrid = new System.Windows.Forms.Panel();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSearch = new System.Windows.Forms.Label();
            this.lblStatusFilter = new System.Windows.Forms.Label();
            this.lblCount = new System.Windows.Forms.Label();
            this.cboStatusFilter = new System.Windows.Forms.ComboBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnClearSearch = new System.Windows.Forms.Button();
            this.dgvItems = new System.Windows.Forms.DataGridView();
            this.lblEmptyState = new System.Windows.Forms.Label();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnAcknowledgeLowStock = new System.Windows.Forms.Button();
            this.pageLayout.SuspendLayout();
            this.footerLayout.SuspendLayout();
            this.pnlFilters.SuspendLayout();
            this.pnlGrid.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).BeginInit();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();

            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.TabIndex = 0;
            this.pnlHeader.Tag = "HeaderBar";
            this.pnlHeader.Controls.Add(this.lblTitle);

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(28, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(340, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Inventory products";

            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(28, 20);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(60, 19);
            this.lblSearch.TabIndex = 1;
            this.lblSearch.Text = "Search:";

            this.txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearch.Location = new System.Drawing.Point(94, 16);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(750, 27);
            this.txtSearch.TabIndex = 2;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);

            this.btnClearSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClearSearch.Location = new System.Drawing.Point(854, 15);
            this.btnClearSearch.Name = "btnClearSearch";
            this.btnClearSearch.Size = new System.Drawing.Size(76, 29);
            this.btnClearSearch.TabIndex = 3;
            this.btnClearSearch.Text = "Reset";
            this.btnClearSearch.Visible = true;
            this.btnClearSearch.Click += new System.EventHandler(this.btnClearSearch_Click);

            this.lblStatusFilter.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.lblStatusFilter.Location = new System.Drawing.Point(946, 20);
            this.lblStatusFilter.AutoSize = true;
            this.lblStatusFilter.Text = "Stock:";
            this.cboStatusFilter.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.cboStatusFilter.Location = new System.Drawing.Point(1000, 16);
            this.cboStatusFilter.Size = new System.Drawing.Size(252, 28);
            this.cboStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatusFilter.TabIndex = 4;
            this.lblCount.Location = new System.Drawing.Point(28, 56);
            this.lblCount.Size = new System.Drawing.Size(1224, 24);
            this.lblCount.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.lblCount.ForeColor = System.Drawing.Color.DimGray;
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.TabIndex = 5;

            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.TabIndex = 0;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            this.btnAcknowledgeLowStock.Name = "btnAcknowledgeLowStock";
            this.btnAcknowledgeLowStock.TabIndex = 1;
            this.btnAcknowledgeLowStock.Tag = "Primary";
            this.btnAcknowledgeLowStock.Text = "Create low-stock RF";
            this.btnAcknowledgeLowStock.Click += new System.EventHandler(this.btnAcknowledgeLowStock_Click);

            this.btnBack.Name = "btnBack";
            this.btnBack.TabIndex = 2;
            this.btnBack.Text = "Back";
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);

            this.dgvItems.Name = "dgvItems";
            this.dgvItems.TabIndex = 4;

            this.lblEmptyState.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Italic);
            this.lblEmptyState.Name = "lblEmptyState";
            this.lblEmptyState.TabIndex = 6;
            this.lblEmptyState.Text = "No inventory items found.";
            this.lblEmptyState.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblEmptyState.Visible = false;

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 720);
            // Reserve independent rows for header, filters, scrolling grid and actions.
            // The grid must never extend over the footer when the window is resized.
            this.pageLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pageLayout.Name = "pageLayout";
            this.pageLayout.ColumnCount = 1;
            this.pageLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pageLayout.RowCount = 4;
            this.pageLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 72F));
            this.pageLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 86F));
            this.pageLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pageLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 76F));
            this.pageLayout.GrowStyle = System.Windows.Forms.TableLayoutPanelGrowStyle.FixedSize;
            this.pageLayout.Size = new System.Drawing.Size(1280, 720);
            this.pnlFilters.Size = new System.Drawing.Size(1280, 86);
            this.pnlFilters.Name = "pnlFilters";
            this.pnlGrid.Name = "pnlGrid";
            this.pnlGrid.Padding = new System.Windows.Forms.Padding(28, 0, 28, 16);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(0);
            this.pnlFilters.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFilters.Margin = new System.Windows.Forms.Padding(0);
            this.pnlGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGrid.Margin = new System.Windows.Forms.Padding(0);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFooter.Margin = new System.Windows.Forms.Padding(0);
            this.pnlFilters.Controls.Add(this.lblCount);
            this.pnlFilters.Controls.Add(this.cboStatusFilter);
            this.pnlFilters.Controls.Add(this.lblStatusFilter);
            this.pnlFilters.Controls.Add(this.btnClearSearch);
            this.pnlFilters.Controls.Add(this.txtSearch);
            this.pnlFilters.Controls.Add(this.lblSearch);
            this.dgvItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGrid.Controls.Add(this.dgvItems);
            this.lblEmptyState.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblEmptyState.Height = 32;
            this.pnlGrid.Controls.Add(this.lblEmptyState);
            this.footerLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.footerLayout.Name = "footerLayout";
            this.footerLayout.Padding = new System.Windows.Forms.Padding(22, 10, 22, 10);
            this.footerLayout.ColumnCount = 3;
            this.footerLayout.RowCount = 1;
            this.footerLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.footerLayout.GrowStyle = System.Windows.Forms.TableLayoutPanelGrowStyle.FixedSize;
            this.footerLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 24F));
            this.footerLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 48F));
            this.footerLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 28F));
            this.btnRefresh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.footerLayout.Controls.Add(this.btnRefresh, 0, 0);
            this.btnAcknowledgeLowStock.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAcknowledgeLowStock.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.footerLayout.Controls.Add(this.btnAcknowledgeLowStock, 1, 0);
            this.btnBack.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnBack.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.footerLayout.Controls.Add(this.btnBack, 2, 0);
            this.pnlFooter.Controls.Add(this.footerLayout);
            this.pageLayout.Controls.Add(this.pnlHeader, 0, 0);
            this.pageLayout.Controls.Add(this.pnlFilters, 0, 1);
            this.pageLayout.Controls.Add(this.pnlGrid, 0, 2);
            this.pageLayout.Controls.Add(this.pnlFooter, 0, 3);
            this.Controls.Add(this.pageLayout);
            this.Name = "InventoryListForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Item Inventory";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.pnlFilters.ResumeLayout(false);
            this.pnlFilters.PerformLayout();
            this.pnlGrid.ResumeLayout(false);
            this.footerLayout.ResumeLayout(false);
            this.pageLayout.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
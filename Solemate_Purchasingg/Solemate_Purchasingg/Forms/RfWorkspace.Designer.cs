using System;
using System.Drawing;
using System.Windows.Forms;

namespace SolematePurchasing.Forms
{
    partial class RfWorkspace
    {
        private Label title, subtitle, info, selection, guidance, statusLabel, kindLabel;
        private ComboBox view, statusFilter, kindFilter;
        private TextBox search, notes, auditText;
        private DataGridView documents, lines, history;
        private TabControl detailTabs;
        private FlowLayoutPanel actions;
        private TableLayoutPanel layout;
        private SplitContainer auditSplit;
        private Button btnNew, btnEdit, btnApprove, btnReturn, btnCancel, btnOrder, btnDispatch, btnReceive, btnRefresh, btnClear, btnPrintPdf;
        private static readonly Color Ink=Color.FromArgb(37,43,52), Muted=Color.FromArgb(96,105,117), Surface=Color.FromArgb(247,248,250), Border=Color.FromArgb(221,225,230);
        private void InitializeComponent()
        {
            Text="Solemate | RF and Purchasing"; StartPosition=FormStartPosition.CenterParent;
            ClientSize=new Size(1240,800); MinimumSize=new Size(900,620); Font=new Font("Segoe UI",10); BackColor=Surface;
            AutoScaleMode=AutoScaleMode.Font;
            layout=new TableLayoutPanel {Dock=DockStyle.Fill,ColumnCount=1,RowCount=7,Padding=new Padding(18,14,18,12),BackColor=Surface};
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute,78));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute,48));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute,44));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent,100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute,44));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute,43));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute,28));
            var header=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=2,BackColor=Ui.Red,Padding=new Padding(16,5,16,5),Margin=new Padding(0,0,0,8)};
            header.RowStyles.Add(new RowStyle(SizeType.Percent,60));header.RowStyles.Add(new RowStyle(SizeType.Percent,40));
            title=new Label{Dock=DockStyle.Fill,TextAlign=ContentAlignment.MiddleLeft,ForeColor=Color.White,Font=new Font("Segoe UI",21,FontStyle.Bold)};
            subtitle=new Label{Dock=DockStyle.Fill,ForeColor=Color.White,TextAlign=ContentAlignment.MiddleLeft,Font=new Font("Segoe UI",10)};
            header.Controls.Add(title,0,0);header.Controls.Add(subtitle,0,1);layout.Controls.Add(header,0,0);
            var toolbar=new FlowLayoutPanel{Dock=DockStyle.Fill,WrapContents=false,AutoScroll=true,Margin=new Padding(0),Padding=new Padding(0,3,0,0)};
            toolbar.Controls.Add(FieldLabel("View"));view=FilterCombo(230);toolbar.Controls.Add(view);
            toolbar.Controls.Add(FieldLabel("Search"));search=new TextBox{Width=220,Margin=new Padding(3,4,8,3),AccessibleName="Search documents"};toolbar.Controls.Add(search);
            statusLabel=FieldLabel("Status");toolbar.Controls.Add(statusLabel);statusFilter=FilterCombo(155);toolbar.Controls.Add(statusFilter);
            btnClear=MakeButton("Clear filters",false);btnRefresh=MakeButton("Refresh",false);layout.Controls.Add(toolbar,0,1);
            var filterRow=new FlowLayoutPanel{Dock=DockStyle.Fill,WrapContents=false,AutoScroll=true,Margin=new Padding(0)};
            kindLabel=FieldLabel("Request type");kindFilter=FilterCombo(176);filterRow.Controls.Add(kindLabel);filterRow.Controls.Add(kindFilter);
            info=new Label{AutoSize=true,Padding=new Padding(8,9,0,0),ForeColor=Muted};filterRow.Controls.Add(btnClear);filterRow.Controls.Add(btnRefresh);filterRow.Controls.Add(info);
            layout.Controls.Add(filterRow,0,2);
            documents=Grid();lines=Grid();history=Grid();
            var split=new SplitContainer{Dock=DockStyle.Fill,Orientation=Orientation.Horizontal,SplitterWidth=7,Margin=new Padding(0,0,0,4),BackColor=Border};
            var listPanel=new TableLayoutPanel{Dock=DockStyle.Fill,BackColor=Color.White,RowCount=2,ColumnCount=1,Padding=new Padding(8,4,8,8)};
            listPanel.RowStyles.Add(new RowStyle(SizeType.Absolute,30));listPanel.RowStyles.Add(new RowStyle(SizeType.Percent,100));
            listPanel.Controls.Add(new Label{Text="DOCUMENTS  •  Select a row to view details",Dock=DockStyle.Fill,Font=new Font("Segoe UI",10,FontStyle.Bold),ForeColor=Ink,TextAlign=ContentAlignment.MiddleLeft},0,0);listPanel.Controls.Add(documents,0,1);split.Panel1.Controls.Add(listPanel);
            var detailPanel=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=2,BackColor=Color.White,Padding=new Padding(8,4,8,8)};
            detailPanel.RowStyles.Add(new RowStyle(SizeType.Absolute,30));detailPanel.RowStyles.Add(new RowStyle(SizeType.Percent,100));
            selection=new Label{Dock=DockStyle.Fill,ForeColor=Ink,Font=new Font("Segoe UI",10,FontStyle.Bold),TextAlign=ContentAlignment.MiddleLeft};detailPanel.Controls.Add(selection,0,0);
            detailTabs=new TabControl{Dock=DockStyle.Fill};var a=new TabPage("Products & quantities");a.Controls.Add(lines);detailTabs.TabPages.Add(a);
            var b=new TabPage("Activity / receipts");auditSplit=new SplitContainer{Dock=DockStyle.Fill,Orientation=Orientation.Horizontal,Panel2Collapsed=true,SplitterWidth=5};
            auditText=new TextBox{Dock=DockStyle.Fill,Multiline=true,ReadOnly=true,ScrollBars=ScrollBars.Both,WordWrap=false,Font=new Font("Consolas",9),BackColor=Color.White};
            auditSplit.Panel1.Controls.Add(history);auditSplit.Panel2.Controls.Add(auditText);b.Controls.Add(auditSplit);detailTabs.TabPages.Add(b);detailPanel.Controls.Add(detailTabs,0,1);split.Panel2.Controls.Add(detailPanel);layout.Controls.Add(split,0,3);
            var notePanel=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=2,Margin=new Padding(0),Padding=new Padding(0,4,0,3)};notePanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,205));notePanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
            notePanel.Controls.Add(new Label{Text="Review / cancellation note",Dock=DockStyle.Fill,TextAlign=ContentAlignment.MiddleLeft,ForeColor=Ink},0,0);notes=new TextBox{Dock=DockStyle.Fill,MaxLength=255,AccessibleName="Review or cancellation note"};notePanel.Controls.Add(notes,1,0);layout.Controls.Add(notePanel,0,4);
            actions=new FlowLayoutPanel{Dock=DockStyle.Fill,AutoScroll=true,WrapContents=false,Margin=new Padding(0),Padding=new Padding(0,1,0,0)};
            btnNew=ActionButton("+ New RF",true);btnEdit=ActionButton("Edit / resubmit",false);btnApprove=ActionButton("Approve RF",false);btnReturn=ActionButton("Return for revision",false);btnCancel=ActionButton("Cancel RF",false);
            btnOrder=ActionButton("Create PO",true);btnReceive=ActionButton("Receive / inspect",true);btnDispatch=ActionButton("Mark in transit",false);
            btnPrintPdf=ActionButton("Print to PDF",false);btnPrintPdf.Visible=false;btnPrintPdf.Enabled=false;
            layout.Controls.Add(actions,0,5);guidance=new Label{Dock=DockStyle.Fill,ForeColor=Muted,AutoEllipsis=true,TextAlign=ContentAlignment.MiddleLeft};layout.Controls.Add(guidance,0,6);Controls.Add(layout);
            Shown+=delegate{if(split.Height>150)split.SplitterDistance=Math.Max(split.Panel1MinSize,Math.Min(split.Height-split.Panel2MinSize-split.SplitterWidth,split.Height*55/100));};
        }
        private static Label FieldLabel(string text){return new Label{Text=text,AutoSize=true,ForeColor=Ink,Padding=new Padding(0,9,0,0)};}
        private static ComboBox FilterCombo(int width){return new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Width=width,Margin=new Padding(3,4,12,3)};}
        private Button ActionButton(string text,bool primary){var b=MakeButton(text,primary);actions.Controls.Add(b);return b;}
        internal static Button MakeButton(string text,bool primary)
        {
            var b=new Button{Text=text,AutoSize=true,MinimumSize=new Size(86,34),Height=34,Padding=new Padding(9,0,9,0),FlatStyle=FlatStyle.Flat,BackColor=primary?Ui.Red:Color.White,ForeColor=primary?Color.White:Ink,UseVisualStyleBackColor=false,Cursor=Cursors.Hand,Margin=new Padding(0,2,7,2)};
            b.FlatAppearance.BorderColor=primary?Ui.Red:Border;b.FlatAppearance.BorderSize=1;return b;
        }
        internal static DataGridView Grid()
        {
            var g=new DataGridView{Dock=DockStyle.Fill,BackgroundColor=Color.White,BorderStyle=BorderStyle.FixedSingle,GridColor=Border,ReadOnly=true,AllowUserToAddRows=false,AllowUserToDeleteRows=false,AllowUserToResizeRows=false,MultiSelect=false,SelectionMode=DataGridViewSelectionMode.FullRowSelect,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.DisplayedCells,RowHeadersVisible=false,AutoGenerateColumns=true,EnableHeadersVisualStyles=false,ColumnHeadersHeight=35,ColumnHeadersHeightSizeMode=DataGridViewColumnHeadersHeightSizeMode.DisableResizing,CellBorderStyle=DataGridViewCellBorderStyle.SingleHorizontal};
            g.ColumnHeadersDefaultCellStyle.BackColor=Surface;g.ColumnHeadersDefaultCellStyle.ForeColor=Ink;g.ColumnHeadersDefaultCellStyle.Font=new Font("Segoe UI",9,FontStyle.Bold);g.DefaultCellStyle.ForeColor=Ink;g.DefaultCellStyle.SelectionBackColor=Color.FromArgb(252,228,233);g.DefaultCellStyle.SelectionForeColor=Ink;g.DefaultCellStyle.Padding=new Padding(5,0,5,0);g.AlternatingRowsDefaultCellStyle.BackColor=Color.FromArgb(250,251,252);g.RowTemplate.Height=33;
            return g;
        }
    }
}

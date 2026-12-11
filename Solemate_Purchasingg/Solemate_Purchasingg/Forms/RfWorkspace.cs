using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SolematePurchasing.Data;

namespace SolematePurchasing.Forms
{
    public partial class RfWorkspace : Form
    {
        private readonly EmployeeSession session;
        private readonly RfWorkflow store;
        private readonly bool purchasing;
        private bool loading;
        private DataTable records;
        private int loadedView=-1;
        private string sortColumn, noteKey;
        private SortOrder sortOrder;
        public RfWorkspace(){InitializeComponent();}
        public RfWorkspace(EmployeeSession user,bool purchaseMode,bool startNew=false):this()
        {
            session=user??throw new ArgumentNullException("user");purchasing=purchaseMode;store=new RfWorkflow(user.Id);
            title.Text=purchasing?"Purchasing & delivery":"Requisitions";
            subtitle.Text=purchasing?"Approved requests  →  Purchase orders  →  Inspection & receiving":"Create, submit, review and track inventory requests in one place.";
            view.Items.AddRange(purchasing?new object[]{"Approved RF / purchasing queue","Purchase orders & delivery","Receiving history"}:new object[]{"All requisitions"});
            kindFilter.Items.AddRange(new object[]{"All request types","Purchase","StockIssue","Replenishment"});kindFilter.SelectedIndex=0;
            btnNew.Click+=delegate{Run(()=>Edit(null));};btnEdit.Click+=delegate{Run(()=>Edit(Required()));};
            btnApprove.Click+=delegate{Run(()=>Transition("Approve"));};btnReturn.Click+=delegate{Run(()=>Transition("Return"));};btnCancel.Click+=delegate{Run(()=>Transition("Cancel"));};
            btnOrder.Click+=delegate{Run(CreateOrder);};btnDispatch.Click+=delegate{Run(()=>{var r=Required();store.Dispatch(Int(r,"PoId"),Int(r,"Version"));RefreshData();});};
            btnReceive.Click+=delegate{Run(Receive);};btnRefresh.Click+=delegate{Run(RefreshData);};
            btnPrintPdf.Click+=delegate{Run(PrintSelectedPo);};
            btnClear.Click+=delegate{loading=true;search.Clear();statusFilter.SelectedIndex=0;kindFilter.SelectedIndex=0;loading=false;Run(ApplyFilter);};
            view.SelectedIndexChanged+=delegate{Run(RefreshData);};search.TextChanged+=delegate{if(!loading)Run(ApplyFilter);};statusFilter.SelectedIndexChanged+=delegate{if(!loading)Run(ApplyFilter);};kindFilter.SelectedIndexChanged+=delegate{if(!loading)Run(ApplyFilter);};
            documents.SelectionChanged+=delegate{if(!loading)Run(RefreshDetail);};history.SelectionChanged+=delegate{if(!loading)ShowAuditSnapshot();};
            documents.Sorted+=delegate{if(!loading&&documents.SortedColumn!=null){sortColumn=documents.SortedColumn.Name;sortOrder=documents.SortOrder;}};
            documents.CellFormatting+=FormatStatus;lines.CellFormatting+=FormatStatus;
            documents.CellDoubleClick+=delegate(object sender,DataGridViewCellEventArgs e){if(e.RowIndex>=0){if(btnEdit.Enabled&&btnEdit.Visible)Run(()=>Edit(Required()));else detailTabs.SelectedIndex=0;}};
            notes.TextChanged+=delegate{if(!loading)UpdateGuidance();};
            Shown+=delegate{view.SelectedIndex=0;if(startNew)Run(()=>Edit(null));};
            // This workspace preserves its own selection, filter and sort on each refresh.
            global::SolemateShared.WorkflowRefresh.Attach(this,RefreshData,null,()=>!loading&&string.IsNullOrWhiteSpace(notes.Text));
        }
        private void Run(Action action){try{action();}catch(Exception ex){MessageBox.Show(this,ex.Message,"Solemate workflow",MessageBoxButtons.OK,MessageBoxIcon.Warning);}}
        private static int Int(DataRow r,string c){return Convert.ToInt32(r[c]);}
        private static string Str(DataRow r,string c){return Convert.ToString(r[c]);}
        private DataRow Selected(){var r=documents.CurrentRow==null?null:documents.CurrentRow.DataBoundItem as DataRowView;return r==null?null:r.Row;}
        private DataRow Required(){var r=Selected();if(r==null)throw new InvalidOperationException("Select a document first.");return r;}
        private bool IsRf{get{return !purchasing||view.SelectedIndex==0;}}
        private bool IsPo{get{return purchasing&&view.SelectedIndex==1;}}
        private string RowKey(DataRow r){if(r==null)return null;if(r.Table.Columns.Contains("PoId"))return "PO:"+Str(r,"PoId");if(r.Table.Columns.Contains("RfId"))return "RF:"+Str(r,"RfId");return "Receipt:"+Str(r,"ReceiptNumber")+"|"+Str(r,"ItemName");}
        private void RefreshData()
        {
            if(view.SelectedIndex<0)return;
            bool changed=loadedView!=view.SelectedIndex;
            var next=IsRf?store.Requests(purchasing):IsPo?store.Orders():store.Receipts(0);
            loading=true;
            try{
                if(changed){sortColumn=null;search.Clear();kindFilter.SelectedIndex=0;loadedView=view.SelectedIndex;}
                string previousStatus=changed?"All statuses":Convert.ToString(statusFilter.SelectedItem);
                records=next;statusFilter.Items.Clear();statusFilter.Items.Add("All statuses");
                if(records.Columns.Contains("Status"))statusFilter.Items.AddRange(IsPo?new object[]{"Ordered","InTransit","PartiallyReceived","Received"}:purchasing?new object[]{"Approved","Ordered","PartiallyReceived","Received","ReceivedPendingIssue"}:new object[]{"Draft","Submitted","Returned","Approved","Ordered","PartiallyReceived","ReceivedPendingIssue","Received","Fulfilled","Cancelled"});
                statusFilter.SelectedIndex=statusFilter.Items.Contains(previousStatus)?statusFilter.Items.IndexOf(previousStatus):0;
                // Default to the actionable purchasing queue; completed RFs remain available via All statuses.
                if(changed&&purchasing&&IsRf)statusFilter.SelectedItem="Approved";
                statusFilter.Visible=statusLabel.Visible=records.Columns.Contains("Status");kindLabel.Visible=kindFilter.Visible=IsRf;
                btnNew.Visible=btnEdit.Visible=btnCancel.Visible=!purchasing;btnApprove.Visible=btnReturn.Visible=!purchasing&&session.IsAdmin;
                btnOrder.Visible=purchasing&&IsRf&&session.IsAdmin;btnDispatch.Visible=IsPo&&session.IsAdmin;btnReceive.Visible=IsPo;btnPrintPdf.Visible=IsPo;btnPrintPdf.Enabled=false;
                notes.Parent.Visible=!purchasing;layout.RowStyles[4].Height=purchasing?0:44;
            }finally{loading=false;}
            ApplyFilter(changed);
        }
        private void ApplyFilter(){ApplyFilter(false);}
        private void ApplyFilter(bool resetSelection)
        {
            if(records==null)return;
            string key=resetSelection?null:RowKey(Selected());string term=search.Text.Trim();string status=Convert.ToString(statusFilter.SelectedItem);string kind=Convert.ToString(kindFilter.SelectedItem);
            var filtered=records.Clone();
            foreach(DataRow row in records.Rows){
                if(records.Columns.Contains("Status")&&status!="All statuses"&&status!=""&&Str(row,"Status")!=status)continue;
                if(IsRf&&kind!="All request types"&&kind!=""&&Str(row,"RequestKind")!=kind)continue;
                if(term.Length>0&&!records.Columns.Cast<DataColumn>().Where(c=>!c.ColumnName.EndsWith("Id",StringComparison.Ordinal)&&c.ColumnName!="Version").Any(c=>Str(row,c.ColumnName).IndexOf(term,StringComparison.CurrentCultureIgnoreCase)>=0))continue;
                filtered.ImportRow(row);
            }
            loading=true;
            try{
                documents.DataSource=filtered;FormatColumns(documents);
                int display=0;foreach(string name in IsRf?new[]{"RfNumber","Status","RequestKind","Requester","Lines","PoNumber","UpdatedAt","Reason"}:IsPo?new[]{"PoNumber","Status","RfNumber","SupplierName","TotalCost","CreatedAt"}:new[]{"ReceiptNumber","DeliveryNumber","PoNumber","RfNumber","ItemName","QtyAccepted","QtyRejected","ReceivedAt"})if(documents.Columns.Contains(name))documents.Columns[name].DisplayIndex=display++;
                if(sortColumn!=null&&documents.Columns.Contains(sortColumn)&&documents.Columns[sortColumn].Visible&&sortOrder!=SortOrder.None)documents.Sort(documents.Columns[sortColumn],sortOrder==SortOrder.Ascending?System.ComponentModel.ListSortDirection.Ascending:System.ComponentModel.ListSortDirection.Descending);
                if(key!=null){var match=documents.Rows.Cast<DataGridViewRow>().FirstOrDefault(r=>RowKey(((DataRowView)r.DataBoundItem).Row)==key);if(match!=null)documents.CurrentCell=match.Cells.Cast<DataGridViewCell>().First(c=>c.Visible);else{documents.ClearSelection();documents.CurrentCell=null;}}
                info.Text=filtered.Rows.Count+" of "+records.Rows.Count+" records   |   "+session.Name+" ("+session.Role+")   |   UTC dates";
            }finally{loading=false;}
            RefreshDetail();
        }
        internal static void HideIds(DataGridView grid){foreach(DataGridViewColumn c in grid.Columns)if(c.Name.EndsWith("Id",StringComparison.Ordinal)||c.Name=="Version"||c.Name=="BeforeData"||c.Name=="AfterData")c.Visible=false;}
        internal static void FormatColumns(DataGridView grid)
        {
            HideIds(grid);
            foreach(DataGridViewColumn c in grid.Columns){
                switch(c.Name){case "RfNumber":c.HeaderText="RF no.";break;case "PoNumber":c.HeaderText="PO no.";break;case "DeliveryNumber":c.HeaderText="Delivery no.";break;case "ReceiptNumber":c.HeaderText="Receipt no.";break;case "ItemName":c.HeaderText="Product";break;case "RequestKind":c.HeaderText="Request type";break;case "QtyReleased":c.HeaderText="Released";break;case "QuantityToOrder":c.HeaderText="To order";break;case "CurrentStockQty":c.HeaderText="In stock";break;case "QtyOrdered":c.HeaderText="Ordered";break;case "QtyReceived":c.HeaderText="Received";break;case "QtyAccepted":c.HeaderText="Accepted";break;case "QtyRejected":c.HeaderText="Rejected";break;case "DefaultUnitCost":c.HeaderText="Default cost (PHP)";break;case "UnitCost":c.HeaderText="Unit cost (PHP)";break;case "UnitOfMeasure":c.HeaderText="Unit";break;case "LineTotal":c.HeaderText="Line total (PHP)";break;case "TotalCost":c.HeaderText="Total (PHP)";break;case "StockStatus":c.HeaderText="Stock status";break;case "VarianceReason":c.HeaderText="Variance reason";break;case "AtUtc":c.HeaderText="Date (UTC)";break;case "CreatedAt":c.HeaderText="Created (UTC)";break;case "UpdatedAt":c.HeaderText="Updated (UTC)";break;case "ReceivedAt":c.HeaderText="Received (UTC)";break;case "SupplierName":c.HeaderText="Supplier";break;case "ApprovedBy":c.HeaderText="Approved by";break;case "ReceivedBy":c.HeaderText="Received by";break;}
                if(c.ValueType==typeof(decimal))c.DefaultCellStyle.Format="N2";if(c.ValueType==typeof(DateTime))c.DefaultCellStyle.Format="yyyy-MM-dd HH:mm";
                if(c.ValueType==typeof(decimal)||c.ValueType==typeof(int))c.DefaultCellStyle.Alignment=DataGridViewContentAlignment.MiddleRight;
                if(c.Name=="Reason"||c.Name=="Notes"||c.Name=="VarianceReason"){c.AutoSizeMode=DataGridViewAutoSizeColumnMode.None;c.Width=235;}
                if(c.Name=="Status"||c.Name=="StockStatus")c.MinimumWidth=145;
            }
        }
        private static void FormatStatus(object sender,DataGridViewCellFormattingEventArgs e)
        {
            var grid=(DataGridView)sender;if(e.RowIndex<0||e.ColumnIndex<0||e.Value==null)return;string name=grid.Columns[e.ColumnIndex].Name;if(name!="Status"&&name!="StockStatus"&&name!="RequestKind")return;
            string value=Convert.ToString(e.Value);Color color=Color.FromArgb(58,65,75);
            switch(value){case "Approved":case "Received":case "Fulfilled":case "OK":color=Color.DarkGreen;break;case "Submitted":case "PartiallyReceived":case "ReceivedPendingIssue":case "LOW STOCK":color=Color.FromArgb(148,83,0);break;case "Returned":case "Cancelled":color=Color.FromArgb(170,20,44);break;case "Ordered":case "InTransit":color=Color.FromArgb(28,78,145);break;}
            e.CellStyle.ForeColor=color;e.CellStyle.SelectionForeColor=color;
            switch(value){case "Returned":e.Value="For revision";break;case "PartiallyReceived":e.Value="Partially received";break;case "ReceivedPendingIssue":e.Value="Received / pending issue";break;case "InTransit":e.Value="In transit";break;case "StockIssue":e.Value="Stock issue";break;default:return;}e.FormattingApplied=true;
        }
        private void RefreshDetail()
        {
            btnPrintPdf.Enabled=false;
            var r=Selected();string selectedKey=RowKey(r);if(noteKey!=selectedKey){noteKey=selectedKey;notes.Clear();}bool rf=r!=null&&IsRf,po=r!=null&&IsPo;string status=rf||po?Str(r,"Status"):"";bool editable=rf&&(status=="Draft"||status=="Submitted"||status=="Returned");bool owner=rf&&Int(r,"RequesterId")==session.Id;
            btnEdit.Enabled=editable&&(owner||(session.IsAdmin&&status=="Submitted"));btnApprove.Enabled=rf&&status=="Submitted"&&!owner&&session.IsAdmin;btnReturn.Enabled=rf&&status=="Submitted"&&session.IsAdmin;btnCancel.Enabled=editable&&owner;
            btnOrder.Enabled=rf&&status=="Approved"&&session.IsAdmin;btnDispatch.Enabled=po&&status=="Ordered"&&session.IsAdmin;btnReceive.Enabled=po&&(status=="Ordered"||status=="InTransit"||status=="PartiallyReceived");
            selection.Text=r==null?"No document selected":rf?Str(r,"RfNumber")+"  |  "+Str(r,"Requester")+"  |  "+status:po?Str(r,"PoNumber")+"  |  RF "+Str(r,"RfNumber")+"  |  "+status:Str(r,"ReceiptNumber")+"  |  "+Str(r,"PoNumber");
            lines.DataSource=rf?store.Lines(Int(r,"RfId")):po?store.OrderLines(Int(r,"PoId")):null;FormatColumns(lines);
            history.DataSource=rf?store.History(Int(r,"RfId")):po?store.Receipts(Int(r,"PoId")):null;FormatColumns(history);
            detailTabs.Enabled=rf||po;auditSplit.Panel2Collapsed=!(rf&&history.Columns.Contains("BeforeData"));ShowAuditSnapshot();UpdateGuidance();btnPrintPdf.Enabled=po&&lines.Rows.Count>0;
        }
        private void UpdateGuidance(){guidance.Text=Selected()==null?"Select a document to enable its actions.":IsRf?(purchasing?(btnOrder.Enabled?"Ready to order. Select Create PO to confirm the supplier and costs.":"Only approved RFs can create a PO."):(btnReturn.Enabled?"A note is required to return an RF for revision.":btnEdit.Enabled?"Edit or resubmit this RF; approved records are locked.":"This RF is read-only for your role or current status.")):IsPo?(btnReceive.Enabled?"Receive only inspected quantities. Partial deliveries stay open.":"This order is complete."):"Receiving history is read-only; select Purchase orders & delivery for order details.";}
        private void ShowAuditSnapshot(){var row=history.CurrentRow==null?null:history.CurrentRow.DataBoundItem as DataRowView;auditText.Text=row!=null&&row.Row.Table.Columns.Contains("BeforeData")?"BEFORE\r\n"+Convert.ToString(row["BeforeData"])+"\r\n\r\nAFTER\r\n"+Convert.ToString(row["AfterData"]):"";}
        private void Edit(DataRow r){using(var f=new RfDocumentDialog(store,session,"RF",r))if(f.ShowDialog(this)==DialogResult.OK)RefreshData();}
        private void Transition(string action){var r=Required();if(action=="Return"&&string.IsNullOrWhiteSpace(notes.Text)){notes.Focus();throw new InvalidOperationException("Enter a return-for-revision note.");}if(MessageBox.Show(this,action+" "+Str(r,"RfNumber")+"?","Confirm",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes)return;store.Transition(Int(r,"RfId"),Int(r,"Version"),action,notes.Text);notes.Clear();RefreshData();}
        private void CreateOrder(){using(var f=new RfDocumentDialog(store,session,"PO",Required()))if(f.ShowDialog(this)==DialogResult.OK){view.SelectedIndex=1;RefreshData();}}
        private void PrintSelectedPo()
        {
            if (!IsPo) throw new InvalidOperationException("Select Purchase orders & delivery first.");
            var order = Required();
            // Re-read through the existing actor-validated data access and bind the
            // exact same rows used for the PDF. Take a snapshot before the dialog.
            var orderLines = store.OrderLines(Int(order, "PoId"));
            if (orderLines.Rows.Count == 0) throw new InvalidOperationException("The selected PO has no line items.");
            lines.DataSource = orderLines; FormatColumns(lines);
            string number = Str(order, "PoNumber");
            string supplier = Str(order, "SupplierName");
            string rf = Str(order, "RfNumber");
            string status = Str(order, "Status");
            DateTime created = Convert.ToDateTime(order["CreatedAt"]);
            string safeNumber = string.Concat(number.Select(c => System.IO.Path.GetInvalidFileNameChars().Contains(c) ? '_' : c));
            using (var dialog = new SaveFileDialog())
            {
                dialog.Title = "Save purchase order as PDF";
                dialog.Filter = "PDF document (*.pdf)|*.pdf";
                dialog.DefaultExt = "pdf";
                dialog.AddExtension = true;
                dialog.OverwritePrompt = true;
                dialog.FileName = (string.IsNullOrWhiteSpace(safeNumber) ? "PurchaseOrder" : safeNumber) + ".pdf";
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                PurchaseOrderPdf.Save(dialog.FileName, number, supplier, rf, status, created, orderLines);
                MessageBox.Show(this, "Purchase order PDF saved successfully:\r\n" + dialog.FileName,
                    "Solemate", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void Receive(){using(var f=new RfDocumentDialog(store,session,"Receipt",Required()))if(f.ShowDialog(this)==DialogResult.OK)RefreshData();}
    }
}

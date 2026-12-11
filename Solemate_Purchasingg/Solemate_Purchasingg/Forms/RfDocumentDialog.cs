using System;
using System.Data;
using System.Globalization;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;
using SolematePurchasing.Data;

namespace SolematePurchasing.Forms
{
    public partial class RfDocumentDialog : Form
    {
        private readonly RfWorkflow store;private readonly EmployeeSession user;private readonly string mode;private readonly DataRow document;
        private DataTable table,products;private readonly Guid receiptToken=Guid.NewGuid();
        public RfDocumentDialog(){InitializeComponent();}
        public RfDocumentDialog(RfWorkflow workflow,EmployeeSession session,string mode,DataRow row):this()
        {
            store=workflow;user=session;this.mode=mode;document=row;
            close.Click+=delegate{Close();};add.Click+=delegate{Safe(AddProduct);};remove.Click+=delegate{Safe(RemoveProduct);};save.Click+=delegate{Safe(()=>Commit(false));};submit.Click+=delegate{Safe(()=>Commit(true));};
            grid.DataError+=delegate(object sender,DataGridViewDataErrorEventArgs e){e.ThrowException=false;SetError("Enter a valid number for the highlighted cell.");if(e.RowIndex>=0&&e.RowIndex<grid.Rows.Count&&e.ColumnIndex>=0&&e.ColumnIndex<grid.Columns.Count)grid.Rows[e.RowIndex].Cells[e.ColumnIndex].ErrorText="Invalid value";};
            Configure();
            grid.CellValidating+=ValidateCell;
            grid.CellEndEdit+=delegate(object sender,DataGridViewCellEventArgs e){if(e.RowIndex>=0&&e.ColumnIndex>=0)grid.Rows[e.RowIndex].Cells[e.ColumnIndex].ErrorText="";UpdateSummary();};
            grid.CellValueChanged+=delegate{UpdateSummary();};grid.RowsAdded+=delegate{UpdateSummary();};grid.RowsRemoved+=delegate{UpdateSummary();};
            reason.TextChanged+=delegate{if(!string.IsNullOrWhiteSpace(reason.Text))SetError("");};
            UpdateSummary();
        }
        private void Safe(Action action){try{SetError("");action();}catch(Exception ex){SetError(ex.Message);}}
        private void SetError(string message){error.Text=message;}
        private void ValidateCell(object sender,DataGridViewCellValidatingEventArgs e)
        {
            if(e.RowIndex<0||e.ColumnIndex<0)return;
            string key=grid.Columns[e.ColumnIndex].Name;string input=Convert.ToString(e.FormattedValue);int n;decimal cost;string message=null;
            if((key=="Quantity"||key=="QuantityToOrder")&&(!int.TryParse(input,out n)||n<1))message="Quantity must be a whole number greater than zero.";
            if((key=="Accepted"||key=="Rejected")&&(!int.TryParse(input,out n)||n<0))message="Enter a whole number of zero or more.";
            if(key=="UnitCost"&&(!decimal.TryParse(input,NumberStyles.Number,CultureInfo.CurrentCulture,out cost)||cost<0||cost>9999999999.99m||decimal.Round(cost,2)!=cost))message="Unit cost must be between 0 and 9,999,999,999.99 (at most two decimal places). Negative prices are not allowed.";
            if(key=="VarianceReason"&&input.Length>255)message="Variance reason is limited to 255 characters.";
            grid.Rows[e.RowIndex].Cells[e.ColumnIndex].ErrorText=message??"";
            if(message!=null){SetError(message);e.Cancel=true;}else SetError("");
        }
        private void UpdateSummary()
        {
            if(table==null)return;
            try{
                if(mode=="RF")summary.Text=table.Rows.Count+" product(s)   |   "+table.Rows.Cast<DataRow>().Sum(r=>Convert.ToInt64(r["Quantity"]))+" units requested   |   Edit yellow cells";
                else if(mode=="PO")summary.Text=table.Rows.Count+" product(s)   |   Estimated total: PHP "+ValidatePoLines(null).ToString("N2")+"   |   Edit yellow cells";
                else summary.Text="Accepted: "+table.Rows.Cast<DataRow>().Sum(r=>Convert.ToInt64(r["Accepted"]))+"   |   Rejected: "+table.Rows.Cast<DataRow>().Sum(r=>Convert.ToInt64(r["Rejected"]))+"   |   Edit yellow cells; inspection required";
            }catch(Exception){summary.Text="Correct invalid quantities or costs to see the totals.";}
        }
        private int Doc(string key){return Convert.ToInt32(document[key]);}
        private void Configure()
        {
            bool rf=mode=="RF",po=mode=="PO";heading.Text=rf?(document==null?"New requisition form":Convert.ToString(document["RfNumber"])):po?"Create PO | "+document["RfNumber"]:"Receive | "+document["PoNumber"];
            kindLabel.Visible=kind.Visible=rf&&document==null;kind.SelectedIndex=0;
            if(rf){hint.Text=document==null?"Choose Purchase to buy the requested quantities, or StockIssue to use available stock first. RF number is automatic.":"RF type: "+document["RequestKind"]+" | Products and stock are from Inventory.";products=store.Products();picker.DataSource=products;picker.DisplayMember="ItemName";picker.ValueMember="ItemId";
                table=document==null?new DataTable():store.Lines(Doc("RfId"));if(document==null){table.Columns.Add("ItemId",typeof(int));table.Columns.Add("ItemName",typeof(string));table.Columns.Add("Quantity",typeof(int));table.Columns.Add("QtyReleased",typeof(int));table.Columns.Add("QuantityToOrder",typeof(int));table.Columns.Add("CurrentStockQty",typeof(int));table.Columns.Add("StockStatus",typeof(string));table.Columns.Add("DefaultUnitCost",typeof(decimal));}
                else reason.Text=Convert.ToString(document["Reason"]);picker.SelectedIndex=-1;
                if(document!=null){string status=Convert.ToString(document["Status"]);if(status=="Submitted"){submit.Text="Save submitted RF";save.Visible=false;}else if(Doc("RequesterId")!=user.Id){submit.Visible=false;save.Text="Save changes";}else if(status=="Returned")submit.Text="Resubmit RF";}
            }else if(po){hint.Text="Approved product quantities are copied automatically. Select supplier and confirm unit costs.";reasonPanel.Visible=false;layout.RowStyles[2].Height=0;pickerLabel.Text="Supplier *";picker.AccessibleName="Supplier";picker.DataSource=store.Suppliers();picker.DisplayMember="SupplierName";picker.ValueMember="SupplierId";picker.SelectedIndex=-1;qtyLabel.Visible=qty.Visible=add.Visible=remove.Visible=false;save.Visible=false;submit.Text="Create and issue PO";table=store.Lines(Doc("RfId"));if(table.Rows.Cast<DataRow>().Any(r=>Convert.ToInt32(r["QuantityToOrder"])<0))throw new InvalidOperationException("An approved RF has a negative order quantity. Correct the requisition before issuing a PO.");foreach(DataRow line in table.Rows.Cast<DataRow>().Where(r=>Convert.ToInt32(r["QuantityToOrder"])==0).ToArray())table.Rows.Remove(line);table.Columns.Add("UnitCost",typeof(decimal));foreach(DataRow r in table.Rows)r["UnitCost"]=r["DefaultUnitCost"];}
            else{hint.Text="Enter accepted and rejected quantities. Rejections require a reason; over-delivery requires Admin approval and a reason.";reasonPanel.Visible=entry.Visible=false;layout.RowStyles[2].Height=0;layout.RowStyles[3].Height=0;save.Visible=false;submit.Text="Post inspected receipt";table=store.OrderLines(Doc("PoId"));table.Columns.Add("Accepted",typeof(int));table.Columns.Add("Rejected",typeof(int));table.Columns.Add("VarianceReason",typeof(string));foreach(DataRow r in table.Rows){r["Accepted"]=0;r["Rejected"]=0;r["VarianceReason"]="";}}
            grid.DataSource=table;RfWorkspace.FormatColumns(grid);foreach(DataGridViewColumn c in grid.Columns)c.ReadOnly=rf?c.Name!="Quantity":po?c.Name!="UnitCost":c.Name!="Accepted"&&c.Name!="Rejected"&&c.Name!="VarianceReason";
            if(!rf&&!po){grid.Columns["UnitOfMeasure"].Visible=false;grid.Columns["LineTotal"].Visible=false;}
            if(po&&grid.Columns.Contains("DefaultUnitCost")){grid.Columns["DefaultUnitCost"].Visible=false;grid.Columns["StockStatus"].Visible=false;}
            if(rf){grid.Columns["QtyReleased"].Visible=false;grid.Columns["QuantityToOrder"].Visible=false;}
            if(po){grid.Columns["QuantityToOrder"].HeaderText="Qty to order";grid.Columns["QtyReleased"].Visible=false;grid.Columns["Quantity"].Visible=false;}
            if(rf)grid.Columns["DefaultUnitCost"].Visible=false;
            foreach(DataGridViewColumn c in grid.Columns){
                if(!c.ReadOnly){c.DefaultCellStyle.BackColor=Color.FromArgb(255,249,223);c.HeaderText+=" (edit)";c.MinimumWidth=115;}
                if(c.Name=="ItemName"){c.AutoSizeMode=DataGridViewAutoSizeColumnMode.Fill;c.MinimumWidth=160;}
                if(c.Name=="VarianceReason"){c.AutoSizeMode=DataGridViewAutoSizeColumnMode.Fill;c.MinimumWidth=175;var text=c as DataGridViewTextBoxColumn;if(text!=null)text.MaxInputLength=255;}
            }
        }
        private void AddProduct()
        {
            if(picker.SelectedValue==null)throw new InvalidOperationException("Select an inventory product.");int id=Convert.ToInt32(picker.SelectedValue);
            if(table.Rows.Cast<DataRow>().Any(r=>Convert.ToInt32(r["ItemId"])==id)){
                foreach(DataGridViewRow row in grid.Rows)if(Convert.ToInt32(row.Cells["ItemId"].Value)==id){grid.CurrentCell=row.Cells["Quantity"];grid.Focus();break;}
                throw new InvalidOperationException("Product already added. Edit its quantity in the highlighted cell.");
            }
            var p=products.Rows.Cast<DataRow>().Single(r=>Convert.ToInt32(r["ItemId"])==id);var line=table.NewRow();line["ItemId"]=id;line["ItemName"]=p["ItemName"];line["Quantity"]=Decimal.ToInt32(qty.Value);line["QtyReleased"]=0;line["QuantityToOrder"]=Decimal.ToInt32(qty.Value);line["CurrentStockQty"]=p["CurrentStockQty"];line["StockStatus"]=Convert.ToInt32(p["CurrentStockQty"])<=Convert.ToInt32(p["RestockThreshold"])?"LOW STOCK":"OK";line["DefaultUnitCost"]=p["DefaultUnitCost"];table.Rows.Add(line);qty.Value=1;picker.Focus();UpdateSummary();
        }
        private void RemoveProduct(){if(grid.CurrentRow!=null){var row=grid.CurrentRow.DataBoundItem as DataRowView;if(row!=null)table.Rows.Remove(row.Row);}}
        private static int Number(DataRow r,string key,int min){int value;if(!int.TryParse(Convert.ToString(r[key],CultureInfo.InvariantCulture),NumberStyles.Integer,CultureInfo.InvariantCulture,out value)||value<min)throw new InvalidOperationException(key+" must be an integer of at least "+min+".");return value;}
        // Validate the underlying rows as well as the cell editor. Quantities
        // remain positive, prices may be zero, and totals are calculated only.
        private decimal ValidatePoLines(XElement xml)
        {
            if (table.Rows.Count == 0)
                throw new InvalidOperationException("At least one product to order is required.");
            decimal total = 0m;
            foreach (DataRow r in table.Rows)
            {
                string item = Convert.ToString(r["ItemName"]);
                int quantity = Number(r, "QuantityToOrder", 1);
                decimal cost;
                if (r.IsNull("UnitCost") || !decimal.TryParse(Convert.ToString(r["UnitCost"], CultureInfo.InvariantCulture),
                    NumberStyles.Number, CultureInfo.InvariantCulture, out cost) || cost < 0m ||
                    cost > 9999999999.99m || decimal.Round(cost, 2) != cost)
                    throw new InvalidOperationException(item + ": unit cost must be non-negative, at most 9,999,999,999.99, with at most two decimal places.");
                decimal lineTotal = checked(cost * quantity);
                total = checked(total + lineTotal);
                if (lineTotal < 0m || total < 0m)
                    throw new InvalidOperationException(item + ": negative purchase totals are not allowed.");
                if (xml != null)
                    xml.Add(new XElement("Line", new XAttribute("ItemId", Number(r, "ItemId", 1)),
                        new XAttribute("UnitCost", cost.ToString(CultureInfo.InvariantCulture))));
            }
            return total;
        }
        private void Commit(bool submitRequested)
        {
            if(!grid.EndEdit())throw new InvalidOperationException("Fix invalid grid values.");var manager=BindingContext[table] as CurrencyManager;if(manager!=null)manager.EndCurrentEdit();
            var xml=new XElement("Lines");
            if(mode=="RF"){
                if(string.IsNullOrWhiteSpace(reason.Text)){reason.Focus();throw new InvalidOperationException("Enter the purpose or reason for this requisition.");}if(table.Rows.Count==0){picker.Focus();throw new InvalidOperationException("Add at least one inventory product.");}
                foreach(DataRow r in table.Rows)xml.Add(new XElement("Line",new XAttribute("ItemId",Number(r,"ItemId",1)),new XAttribute("Quantity",Number(r,"Quantity",1))));
                int id=store.Save(document==null?0:Doc("RfId"),document==null?0:Doc("Version"),reason.Text.Trim(),xml,submitRequested,document==null?Convert.ToString(kind.SelectedItem):Convert.ToString(document["RequestKind"]));
                MessageBox.Show(this,"RF2-"+id+" saved.");
            }else if(mode=="PO"){
                if(picker.SelectedValue==null){picker.Focus();throw new InvalidOperationException("Choose a supplier before issuing the PO.");}
                decimal total=ValidatePoLines(xml);
                if(MessageBox.Show(this,"Issue purchase order for PHP "+total.ToString("N2")+"?","Confirm purchase",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
                int id=store.CreatePo(Doc("RfId"),Doc("Version"),Convert.ToInt32(picker.SelectedValue),xml);
                MessageBox.Show(this,"PO2-"+id+" created and issued.");
            }else{
                foreach(DataRow r in table.Rows){int a=Number(r,"Accepted",0),b=Number(r,"Rejected",0);string why=Convert.ToString(r["VarianceReason"]).Trim();if(a==0&&b==0)continue;if(why.Length>255)throw new InvalidOperationException("Variance reason must be 255 characters or fewer.");
                    if(b>0&&string.IsNullOrWhiteSpace(why))throw new InvalidOperationException(Convert.ToString(r["ItemName"])+": enter a reason for rejected units.");
                    if((long)a+b>Number(r,"Remaining",0)&&(!user.IsAdmin||string.IsNullOrWhiteSpace(why)))throw new InvalidOperationException(Convert.ToString(r["ItemName"])+": over-delivery requires an Admin and a reason.");xml.Add(new XElement("Line",new XAttribute("ItemId",Number(r,"ItemId",1)),new XAttribute("Accepted",a),new XAttribute("Rejected",b),new XAttribute("Reason",why)));}
                if(!xml.HasElements)throw new InvalidOperationException("Enter accepted or rejected quantities for at least one line.");
                if(MessageBox.Show(this,"Confirm physical inspection and post this receipt?","Confirm receiving",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
                int id=store.Receive(Doc("PoId"),Doc("Version"),receiptToken,xml);
                MessageBox.Show(this,"Receipt RCV2-"+id+" posted (delivery DLV2-"+id+").");
            }
            DialogResult=DialogResult.OK;Close();
        }
    }
}

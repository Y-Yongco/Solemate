using System;
using System.Data;
using System.Globalization;
using System.IO;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;

namespace SolematePurchasing.Forms
{
    // Read-only export: the caller supplies the same OrderLines data shown in the grid.
    internal static class PurchaseOrderPdf
    {
        private static readonly Color Red = Color.FromRgb(200, 16, 46);
        private static readonly Color Ink = Color.FromRgb(37, 43, 52);
        private static readonly Color Border = Color.FromRgb(221, 225, 230);
        private static string Money(decimal value) { return value.ToString("N2", CultureInfo.InvariantCulture); }
        private static string Logo()
        {
            using (var stream = typeof(PurchaseOrderPdf).Assembly.GetManifestResourceStream(
                "SolematePurchasing.Resources.PurchaseOrderLogo.png"))
            {
                if (stream == null) throw new InvalidOperationException("The embedded Solemate logo is missing.");
                using (var bytes = new MemoryStream())
                {
                    stream.CopyTo(bytes);
                    return "base64:" + Convert.ToBase64String(bytes.ToArray());
                }
            }
        }

        internal static void Save(string path, string number, string supplier, string rf,
            string status, DateTime created, DataTable lines)
        {
            if (lines == null || lines.Rows.Count == 0)
                throw new InvalidOperationException("The selected purchase order has no line items.");
            // Validate rather than silently printing bad monetary data.
            decimal total = 0m;
            foreach (DataRow line in lines.Rows)
            {
                int qty = Convert.ToInt32(line["QtyOrdered"]);
                decimal price = Convert.ToDecimal(line["UnitCost"]);
                decimal amount = Convert.ToDecimal(line["LineTotal"]);
                if (qty <= 0 || price < 0m || amount < 0m || amount != checked(qty * price))
                    throw new InvalidOperationException("Invalid quantity, price or total in the selected PO.");
                total = checked(total + amount);
            }

            var document = new Document();
            document.Info.Title = "Solemate Purchase Order " + number;
            document.Info.Author = "Solemate";
            var normal = document.Styles[StyleNames.Normal];
            normal.Font.Name = "Arial";
            normal.Font.Size = 10;
            normal.Font.Color = Ink;
            normal.ParagraphFormat.SpaceAfter = Unit.FromPoint(3);

            Section section = document.AddSection();
            section.PageSetup.PageFormat = PageFormat.A4;
            section.PageSetup.LeftMargin = Unit.FromCentimeter(1.7);
            section.PageSetup.RightMargin = Unit.FromCentimeter(1.7);
            section.PageSetup.TopMargin = Unit.FromCentimeter(3.6);
            section.PageSetup.BottomMargin = Unit.FromCentimeter(4.1);
            section.PageSetup.HeaderDistance = Unit.FromCentimeter(1.0);
            section.PageSetup.FooterDistance = Unit.FromCentimeter(1.0);

            // A repeating header keeps the brand and PO number on every page.
            var header = section.Headers.Primary.AddTable();
            header.Borders.Width = 0;
            header.AddColumn(Unit.FromCentimeter(2.0));
            header.AddColumn(Unit.FromCentimeter(15.6));
            var brand = header.AddRow();
            brand.VerticalAlignment = VerticalAlignment.Center;
            var logo = brand.Cells[0].AddImage(Logo());
            logo.LockAspectRatio = true;
            logo.Width = Unit.FromCentimeter(1.6);
            var name = brand.Cells[1].AddParagraph("Solemate");
            name.Format.Font.Size = 23;
            name.Format.Font.Bold = true;
            name.Format.Font.Color = Red;
            var subtitle = brand.Cells[1].AddParagraph("PURCHASE ORDER  |  " + number);
            subtitle.Format.Font.Size = 11;
            subtitle.Format.Font.Bold = true;
            brand.Borders.Bottom.Width = Unit.FromPoint(1.0);
            brand.Borders.Bottom.Color = Red;

            // The footer reserves a handwritten signature area on every page.
            var footer = section.Footers.Primary;
            var signatureLabel = footer.AddParagraph("Authorized Signature / Date");
            signatureLabel.Format.Font.Size = 9;
            signatureLabel.Format.SpaceAfter = Unit.FromPoint(0);
            var signature = footer.AddTable();
            signature.AddColumn(Unit.FromCentimeter(8.0));
            var signatureRow = signature.AddRow();
            signatureRow.Height = Unit.FromCentimeter(0.95);
            signatureRow.HeightRule = RowHeightRule.Exactly;
            signatureRow.Cells[0].Borders.Bottom.Width = Unit.FromPoint(0.75);
            signatureRow.Cells[0].Borders.Bottom.Color = Ink;
            var foot = footer.AddParagraph("Solemate  |  Page ");
            foot.AddPageField();
            foot.AddText(" of ");
            foot.AddNumPagesField();
            foot.Format.Alignment = ParagraphAlignment.Center;
            foot.Format.Font.Size = 9;
            foot.Format.Font.Color = Red;
            foot.Format.SpaceBefore = Unit.FromPoint(10);

            var title = section.AddParagraph("Order details");
            title.Format.Font.Size = 15;
            title.Format.Font.Bold = true;
            title.Format.SpaceAfter = Unit.FromPoint(8);
            section.AddParagraph("Supplier: " + supplier);
            section.AddParagraph("Requisition: " + rf);
            section.AddParagraph("Created (UTC): " + created.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture));
            section.AddParagraph("Status: " + status + "    |    Currency: PHP");
            section.AddParagraph().Format.SpaceAfter = Unit.FromPoint(4);

            var table = section.AddTable();
            table.Borders.Color = Border;
            table.Borders.Width = Unit.FromPoint(0.45);
            table.Format.Font.Size = 9;
            table.Format.SpaceBefore = Unit.FromPoint(4);
            table.Format.SpaceAfter = Unit.FromPoint(4);
            // Exactly 17.6 cm, the printable width of the A4 page.
            double[] widths = { 6.1, 2.0, 2.0, 3.5, 4.0 };
            foreach (double width in widths) table.AddColumn(Unit.FromCentimeter(width));
            table.Columns[1].Format.Alignment = ParagraphAlignment.Right;
            table.Columns[3].Format.Alignment = ParagraphAlignment.Right;
            table.Columns[4].Format.Alignment = ParagraphAlignment.Right;
            var headings = table.AddRow();
            headings.HeadingFormat = true;
            headings.Shading.Color = Red;
            headings.Format.Font.Color = Colors.White;
            headings.Format.Font.Bold = true;
            string[] labels = { "Product", "Qty", "Unit", "Unit price (PHP)", "Amount (PHP)" };
            for (int i = 0; i < labels.Length; i++) headings.Cells[i].AddParagraph(labels[i]);

            for (int i = 0; i < lines.Rows.Count; i++)
            {
                DataRow line = lines.Rows[i];
                var row = table.AddRow();
                row.VerticalAlignment = VerticalAlignment.Center;
                if (i % 2 == 1) row.Shading.Color = Color.FromRgb(247, 248, 250);
                row.Cells[0].AddParagraph(Convert.ToString(line["ItemName"]));
                row.Cells[1].AddParagraph(Convert.ToInt32(line["QtyOrdered"]).ToString("N0", CultureInfo.InvariantCulture));
                row.Cells[2].AddParagraph(Convert.ToString(line["UnitOfMeasure"]));
                row.Cells[3].AddParagraph(Money(Convert.ToDecimal(line["UnitCost"])));
                row.Cells[4].AddParagraph(Money(Convert.ToDecimal(line["LineTotal"])));
                // Keep the final product and grand total together across a page break.
                if (i == lines.Rows.Count - 1) row.KeepWith = 1;
            }
            var grand = table.AddRow();
            grand.Shading.Color = Color.FromRgb(252, 228, 233);
            grand.Format.Font.Bold = true;
            grand.Cells[0].MergeRight = 3;
            grand.Cells[0].AddParagraph("Grand total (PHP)");
            grand.Cells[4].AddParagraph(Money(total));

            var renderer = new PdfDocumentRenderer { Document = document };
            renderer.RenderDocument();
            using (var pdf = renderer.PdfDocument)
            using (var bytes = new MemoryStream())
            {
                // Render successfully before touching the destination file.
                pdf.Save(bytes, false);
                File.WriteAllBytes(path, bytes.ToArray());
            }
        }
    }
}

using MigraDocCore.DocumentObjectModel;
using MigraDocCore.Rendering;
using PdfSharp.Pdf;
namespace PddfReportApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAddRow_Click(object sender, EventArgs e)
        {
            dgvItems.Rows.Add("", "1", "0.00", "0.00");
        }

        private void btnRemoveRow_Click(object sender, EventArgs e)
        {
            if (dgvItems.SelectedRows.Count > 0)
            {
                dgvItems.Rows.RemoveAt(dgvItems.SelectedRows[0].Index);
            }
            else
            {
                MessageBox.Show("Please select the row you want to delete.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dgvItems_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                if (e.ColumnIndex == dgvItems.Columns["Quantity"].Index ||
                    e.ColumnIndex == dgvItems.Columns["UnitPrice"].Index)
                {
                    RecalculateLineTotal(e.RowIndex);
                }
            }
        }
        private void RecalculateLineTotal(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= dgvItems.Rows.Count)
                return;

            var row = dgvItems.Rows[rowIndex];

            decimal qty = 0, price = 0;
            decimal.TryParse(Convert.ToString(row.Cells["Quantity"].Value), out qty);
            decimal.TryParse(Convert.ToString(row.Cells["UnitPrice"].Value), out price);

            decimal total = qty * price;

            row.Cells["LineTotal"].Value = total.ToString("0.00");
        }

        private void btnGeneratePdf_Click(object sender, EventArgs e)
        {
            if (dgvItems.Rows.Count == 0 || dgvItems.Rows.Cast<DataGridViewRow>().All(r => r.IsNewRow))
            {
                MessageBox.Show("Please add at least one line to create a PDF.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                // 1) BELGE OLUÞTUR
                var doc = new MigraDocCore.DocumentObjectModel.Document();
                doc.Info.Title = txtTitle.Text;
                doc.Info.Author = txtAuthor.Text;

                var style = doc.Styles["Normal"];
                style.Font.Name = "Arial";
                style.Font.Size = 10;

                var sec = doc.AddSection();

                // 2) HEADER
                var header = sec.Headers.Primary.AddParagraph();
                header.AddFormattedText(txtTitle.Text, MigraDocCore.DocumentObjectModel.TextFormat.Bold);
                header.Format.Alignment = MigraDocCore.DocumentObjectModel.ParagraphAlignment.Center;
                header.Format.SpaceAfter = "5mm";

                // 3) ÜST BÝLGÝLER
                var meta = sec.AddParagraph();
                meta.AddText($"Author: {txtAuthor.Text}    ");
                meta.AddText($"Date: {dtpDate.Value.ToShortDateString()}");
                meta.Format.SpaceAfter = "4mm";

                // 4) TABLO
                var table = sec.AddTable();
                table.Borders.Width = 0.5;

                table.AddColumn(MigraDocCore.DocumentObjectModel.Unit.FromCentimeter(10));
                table.AddColumn(MigraDocCore.DocumentObjectModel.Unit.FromCentimeter(2));
                table.AddColumn(MigraDocCore.DocumentObjectModel.Unit.FromCentimeter(3));
                table.AddColumn(MigraDocCore.DocumentObjectModel.Unit.FromCentimeter(3));

                // TABLO HEADER
                var row = table.AddRow();
                row.Shading.Color = MigraDocCore.DocumentObjectModel.Colors.LightGray;
                row.HeadingFormat = true;
                row.Format.Font.Bold = true;

                row.Cells[0].AddParagraph("Description");
                row.Cells[1].AddParagraph("Qty");
                row.Cells[2].AddParagraph("Unit Price");
                row.Cells[3].AddParagraph("Total");

                // 5) TABLO SATIRLARI
                decimal grandTotal = 0;

                foreach (DataGridViewRow dgRow in dgvItems.Rows)
                {
                    if (dgRow.IsNewRow) continue;

                    string desc = Convert.ToString(dgRow.Cells["Description"].Value) ?? "";

                    // Quantity
                    decimal qty = 0;
                    if (!decimal.TryParse(Convert.ToString(dgRow.Cells["Quantity"].Value), out qty))
                    {
                        qty = 0;
                        dgRow.Cells["Quantity"].Value = "0"; // DataGridView’de de düzelt
                    }

                    // UnitPrice
                    decimal price = 0;
                    if (!decimal.TryParse(Convert.ToString(dgRow.Cells["UnitPrice"].Value), out price))
                    {
                        price = 0;
                        dgRow.Cells["UnitPrice"].Value = "0.00"; // DataGridView’de düzelt
                    }

                    decimal line = qty * price;
                    grandTotal += line;

                    // Satýrý PDF tablosuna ekle
                    var r = table.AddRow();
                    r.Cells[0].AddParagraph(desc);
                    r.Cells[0].Format.Alignment = MigraDocCore.DocumentObjectModel.ParagraphAlignment.Left;

                    r.Cells[1].AddParagraph(qty.ToString());
                    r.Cells[2].AddParagraph(price.ToString("0.00"));
                    r.Cells[3].AddParagraph(line.ToString("0.00"));
                }

                // 6) GRAND TOTAL
                var totalPara = sec.AddParagraph();
                totalPara.Format.Alignment = MigraDocCore.DocumentObjectModel.ParagraphAlignment.Right;
                totalPara.Format.SpaceBefore = "4mm";
                totalPara.AddText("Grand Total: " + grandTotal.ToString("0.00"));

                // 7) FOOTER - Sayfa numarasý
                var footer = sec.Footers.Primary.AddParagraph();
                footer.AddText("Page ");
                footer.AddPageField();
                footer.AddText(" of ");
                footer.AddNumPagesField();
                footer.Format.Alignment = MigraDocCore.DocumentObjectModel.ParagraphAlignment.Center;

                // 8) PDF RENDER ET (Core sürümü)
                var renderer = new PdfDocumentRenderer(unicode: true);  // eski true/FontEmbedding parametresi yok
                renderer.Document = doc;
                renderer.RenderDocument();

                // 9) DOSYA SEÇME & KAYDETME
                using var sfd = new SaveFileDialog();
                sfd.Filter = "PDF File|*.pdf";
                sfd.FileName = "report.pdf";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    renderer.PdfDocument.Save(sfd.FileName);
                    lblStatus.Text = "PDF kaydedildi: " + sfd.FileName;
                    MessageBox.Show("PDF baþarýyla oluþturuldu!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
                lblStatus.Text = "HATA: " + ex.Message;
            }
        }
    }
}


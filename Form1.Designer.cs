namespace PddfReportApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lbTitle = new Label();
            txtTitle = new TextBox();
            lbAuthor = new Label();
            txtAuthor = new TextBox();
            lbDate = new Label();
            dtpDate = new DateTimePicker();
            dgvItems = new DataGridView();
            Description = new DataGridViewTextBoxColumn();
            Quantity = new DataGridViewTextBoxColumn();
            UnitPrice = new DataGridViewTextBoxColumn();
            LineTotal = new DataGridViewTextBoxColumn();
            btnAddRow = new Button();
            btnRemoveRow = new Button();
            btnGeneratePdf = new Button();
            lblStatus = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
            SuspendLayout();
            // 
            // lbTitle
            // 
            lbTitle.AutoSize = true;
            lbTitle.Location = new Point(10, 15);
            lbTitle.Name = "lbTitle";
            lbTitle.Size = new Size(87, 20);
            lbTitle.TabIndex = 0;
            lbTitle.Text = "Report Title";
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(110, 12);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(500, 27);
            txtTitle.TabIndex = 1;
            txtTitle.Text = "My Report";
            // 
            // lbAuthor
            // 
            lbAuthor.AutoSize = true;
            lbAuthor.Location = new Point(10, 50);
            lbAuthor.Name = "lbAuthor";
            lbAuthor.Size = new Size(57, 20);
            lbAuthor.TabIndex = 2;
            lbAuthor.Text = "Author:";
            // 
            // txtAuthor
            // 
            txtAuthor.Location = new Point(110, 47);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(300, 27);
            txtAuthor.TabIndex = 3;
            txtAuthor.Text = "Elmas Cagla İsci";
            // 
            // lbDate
            // 
            lbDate.AutoSize = true;
            lbDate.Location = new Point(430, 50);
            lbDate.Name = "lbDate";
            lbDate.Size = new Size(44, 20);
            lbDate.TabIndex = 4;
            lbDate.Text = "Date:";
            // 
            // dtpDate
            // 
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new Point(480, 47);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(140, 27);
            dtpDate.TabIndex = 5;
            // 
            // dgvItems
            // 
            dgvItems.AllowUserToAddRows = false;
            dgvItems.AllowUserToResizeColumns = false;
            dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvItems.Columns.AddRange(new DataGridViewColumn[] { Description, Quantity, UnitPrice, LineTotal });
            dgvItems.Location = new Point(10, 90);
            dgvItems.Name = "dgvItems";
            dgvItems.RowHeadersWidth = 51;
            dgvItems.Size = new Size(860, 400);
            dgvItems.TabIndex = 6;
            dgvItems.CellEndEdit += dgvItems_CellEndEdit;
            // 
            // Description
            // 
            Description.HeaderText = "Description";
            Description.MinimumWidth = 6;
            Description.Name = "Description";
            // 
            // Quantity
            // 
            Quantity.HeaderText = "Quantity";
            Quantity.MinimumWidth = 6;
            Quantity.Name = "Quantity";
            // 
            // UnitPrice
            // 
            UnitPrice.HeaderText = "UnitPrice";
            UnitPrice.MinimumWidth = 6;
            UnitPrice.Name = "UnitPrice";
            // 
            // LineTotal
            // 
            LineTotal.HeaderText = "LineTotal";
            LineTotal.MinimumWidth = 6;
            LineTotal.Name = "LineTotal";
            LineTotal.ReadOnly = true;
            // 
            // btnAddRow
            // 
            btnAddRow.Location = new Point(10, 500);
            btnAddRow.Name = "btnAddRow";
            btnAddRow.Size = new Size(110, 35);
            btnAddRow.TabIndex = 7;
            btnAddRow.Text = "Add Row";
            btnAddRow.UseVisualStyleBackColor = true;
            btnAddRow.Click += btnAddRow_Click;
            // 
            // btnRemoveRow
            // 
            btnRemoveRow.Location = new Point(120, 500);
            btnRemoveRow.Name = "btnRemoveRow";
            btnRemoveRow.Size = new Size(112, 35);
            btnRemoveRow.TabIndex = 8;
            btnRemoveRow.Text = "Remove Row";
            btnRemoveRow.UseVisualStyleBackColor = true;
            btnRemoveRow.Click += btnRemoveRow_Click;
            // 
            // btnGeneratePdf
            // 
            btnGeneratePdf.Location = new Point(650, 500);
            btnGeneratePdf.Name = "btnGeneratePdf";
            btnGeneratePdf.Size = new Size(150, 35);
            btnGeneratePdf.TabIndex = 9;
            btnGeneratePdf.Text = "Generate PDF";
            btnGeneratePdf.UseVisualStyleBackColor = true;
            btnGeneratePdf.Click += btnGeneratePdf_Click;
            // 
            // lblStatus
            // 
            lblStatus.Location = new Point(10, 545);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(860, 30);
            lblStatus.TabIndex = 10;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(882, 603);
            Controls.Add(lblStatus);
            Controls.Add(btnGeneratePdf);
            Controls.Add(btnRemoveRow);
            Controls.Add(btnAddRow);
            Controls.Add(dgvItems);
            Controls.Add(dtpDate);
            Controls.Add(lbDate);
            Controls.Add(txtAuthor);
            Controls.Add(lbAuthor);
            Controls.Add(txtTitle);
            Controls.Add(lbTitle);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbTitle;
        private TextBox txtTitle;
        private Label lbAuthor;
        private TextBox txtAuthor;
        private Label lbDate;
        private DateTimePicker dtpDate;
        private DataGridView dgvItems;
        private DataGridViewTextBoxColumn Description;
        private DataGridViewTextBoxColumn Quantity;
        private DataGridViewTextBoxColumn UnitPrice;
        private DataGridViewTextBoxColumn LineTotal;
        private Button btnAddRow;
        private Button btnRemoveRow;
        private Button btnGeneratePdf;
        private Label lblStatus;
    }
}

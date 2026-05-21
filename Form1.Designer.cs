namespace Lab11
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvSamples;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnGenerateQR;
        private System.Windows.Forms.Button btnExportPNG;
        private System.Windows.Forms.Button btnPrintPreview;
        private System.Windows.Forms.PictureBox pbQRCode;
        private System.Windows.Forms.ComboBox cmbTypeFilter;
        private System.Windows.Forms.Label lblSearch;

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
            dgvSamples = new DataGridView();
            txtSearch = new TextBox();
            lblSearch = new Label();
            cmbTypeFilter = new ComboBox();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnGenerateQR = new Button();
            btnExportPNG = new Button();
            btnPrintPreview = new Button();
            pbQRCode = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)dgvSamples).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbQRCode).BeginInit();
            SuspendLayout();
            // 
            // dgvSamples
            // 
            dgvSamples.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            dgvSamples.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSamples.Location = new Point(12, 45);
            dgvSamples.MultiSelect = false;
            dgvSamples.Name = "dgvSamples";
            dgvSamples.ReadOnly = true;
            dgvSamples.RowHeadersVisible = false;
            dgvSamples.RowHeadersWidth = 51;
            dgvSamples.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSamples.Size = new Size(560, 390);
            dgvSamples.TabIndex = 0;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(70, 12);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(220, 27);
            txtSearch.TabIndex = 1;
            // 
            // lblSearch
            // 
            lblSearch.Location = new Point(12, 12);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(60, 23);
            lblSearch.TabIndex = 10;
            lblSearch.Text = "Szukaj:";
            // 
            // cmbTypeFilter
            // 
            cmbTypeFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTypeFilter.Items.AddRange(new object[] { "Wszystkie", "DNA", "RNA", "Białko", "Inne" });
            cmbTypeFilter.Location = new Point(300, 12);
            cmbTypeFilter.Name = "cmbTypeFilter";
            cmbTypeFilter.Size = new Size(120, 28);
            cmbTypeFilter.TabIndex = 2;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(580, 45);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(140, 30);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "Dodaj próbkę";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(580, 85);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(140, 30);
            btnEdit.TabIndex = 4;
            btnEdit.Text = "Edytuj próbkę";
            btnEdit.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(580, 125);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(140, 30);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "Usuń próbkę";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnGenerateQR
            // 
            btnGenerateQR.Location = new Point(580, 311);
            btnGenerateQR.Name = "btnGenerateQR";
            btnGenerateQR.Size = new Size(140, 30);
            btnGenerateQR.TabIndex = 6;
            btnGenerateQR.Text = "Generuj QR";
            btnGenerateQR.UseVisualStyleBackColor = true;
            // 
            // btnExportPNG
            // 
            btnExportPNG.Location = new Point(740, 387);
            btnExportPNG.Name = "btnExportPNG";
            btnExportPNG.Size = new Size(120, 48);
            btnExportPNG.TabIndex = 7;
            btnExportPNG.Text = "Eksportuj PNG";
            btnExportPNG.UseVisualStyleBackColor = true;
            // 
            // btnPrintPreview
            // 
            btnPrintPreview.Location = new Point(866, 387);
            btnPrintPreview.Name = "btnPrintPreview";
            btnPrintPreview.Size = new Size(114, 48);
            btnPrintPreview.TabIndex = 8;
            btnPrintPreview.Text = "Podgląd i druk";
            btnPrintPreview.UseVisualStyleBackColor = true;
            // 
            // pbQRCode
            // 
            pbQRCode.BorderStyle = BorderStyle.FixedSingle;
            pbQRCode.Location = new Point(740, 125);
            pbQRCode.Name = "pbQRCode";
            pbQRCode.Size = new Size(240, 240);
            pbQRCode.SizeMode = PictureBoxSizeMode.Zoom;
            pbQRCode.TabIndex = 9;
            pbQRCode.TabStop = false;
            // 
            // Form1
            // 
            ClientSize = new Size(1000, 520);
            Controls.Add(pbQRCode);
            Controls.Add(btnPrintPreview);
            Controls.Add(btnExportPNG);
            Controls.Add(btnGenerateQR);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Controls.Add(cmbTypeFilter);
            Controls.Add(lblSearch);
            Controls.Add(txtSearch);
            Controls.Add(dgvSamples);
            Name = "Form1";
            Text = "Menedżer próbek";
            ((System.ComponentModel.ISupportInitialize)dgvSamples).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbQRCode).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}

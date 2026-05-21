using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Lab11.Models;
using Lab11.Data;
using QRCoder;
using System.Drawing.Imaging;
using System.IO;
using System.Drawing.Printing;

namespace Lab11
{
    public partial class Form1 : Form
    {
        private BindingList<Sample> _samples = new BindingList<Sample>();
        private Bitmap? _currentQrBitmap;
        private string? _currentQrSampleId;

        public Form1()
        {
            InitializeComponent();
            InitializeCustom();
        }

        private void InitializeCustom()
        {
            dgvSamples.AutoGenerateColumns = true;
            dgvSamples.DataSource = _samples;
            cmbTypeFilter.SelectedIndex = 0;

            LoadSamples();

            txtSearch.TextChanged += (s, e) => ApplyFilter();
            cmbTypeFilter.SelectedIndexChanged += (s, e) => ApplyFilter();

            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            btnGenerateQR.Click += BtnGenerateQR_Click;
            btnExportPNG.Click += BtnExportPNG_Click;
            btnPrintPreview.Click += BtnPrintPreview_Click;
            dgvSamples.SelectionChanged += (s, e) => OnSelectionChanged();
        }

        private void LoadSamples()
        {
            _samples.Clear();
            var all = Database.GetAllSamples();
            foreach (var s in all)
                _samples.Add(s);
        }

        private void ApplyFilter()
        {
            var q = txtSearch.Text?.Trim().ToLowerInvariant() ?? string.Empty;
            var type = (cmbTypeFilter.SelectedItem as string) ?? "Wszystkie";

            var filtered = Database.GetAllSamples()
                .Where(s =>
                    (type == "Wszystkie" || s.Type.Equals(type, StringComparison.OrdinalIgnoreCase))
                    && (string.IsNullOrEmpty(q) ||
                        s.Id.ToLowerInvariant().Contains(q) ||
                        s.Name.ToLowerInvariant().Contains(q) ||
                        (s.Description ?? string.Empty).ToLowerInvariant().Contains(q)))
                .ToList();

            _samples.Clear();
            foreach (var s in filtered)
                _samples.Add(s);
        }

        private void OnSelectionChanged()
        {
            pbQRCode.Image = null;
            _currentQrBitmap = null;
            _currentQrSampleId = null;
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            var sample = ShowAddEditDialog();
            if (sample != null)
            {
                Database.AddOrUpdateSample(sample);
                LoadSamples();
            }
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (dgvSamples.CurrentRow?.DataBoundItem is Sample s)
            {
                var edited = ShowAddEditDialog(s);
                if (edited != null)
                {
                    Database.AddOrUpdateSample(edited);
                    LoadSamples();
                }
            }
            else
            {
                MessageBox.Show("Wybierz próbkê do edycji.", "Edycja", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (dgvSamples.CurrentRow?.DataBoundItem is Sample s)
            {
                var ok = MessageBox.Show($"Usun¹æ próbkê '{s.Name}'?", "Potwierdzenie", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (ok == DialogResult.Yes)
                {
                    Database.DeleteSample(s.Id);
                    LoadSamples();
                }
            }
            else
            {
                MessageBox.Show("Wybierz próbkê do usuniêcia.", "Usuñ", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnGenerateQR_Click(object? sender, EventArgs e)
        {
            if (dgvSamples.CurrentRow?.DataBoundItem is Sample s)
            {
                GenerateAndShowQr(s);
            }
            else
            {
                MessageBox.Show("Wybierz próbkê do wygenerowania kodu QR.", "Generuj QR", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void GenerateAndShowQr(Sample s)
        {
            var payload = System.Text.Json.JsonSerializer.Serialize(new
            {
                s.Id,
                s.Name,
                s.Type,
                DateTaken = s.DateTaken.ToString("o")
            });

            using var qrGen = new QRCodeGenerator();
            using var data = qrGen.CreateQrCode(payload, QRCodeGenerator.ECCLevel.Q);
            using var qrCode = new QRCode(data);
            _currentQrBitmap?.Dispose();
            _currentQrBitmap = qrCode.GetGraphic(20);
            pbQRCode.Image = _currentQrBitmap;
            _currentQrSampleId = s.Id;
        }

        private void BtnExportPNG_Click(object? sender, EventArgs e)
        {
            if (_currentQrBitmap == null)
            {
                MessageBox.Show("Najpierw wygeneruj kod QR.", "Eksport", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var sfd = new SaveFileDialog();
            sfd.Filter = "Obraz PNG|*.png";
            sfd.FileName = _currentQrSampleId != null ? $"kod_{_currentQrSampleId}.png" : "kod_qr.png";
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                _currentQrBitmap.Save(sfd.FileName, ImageFormat.Png);
                MessageBox.Show("Zapisano.", "Eksport", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnPrintPreview_Click(object? sender, EventArgs e)
        {
            if (!(dgvSamples.CurrentRow?.DataBoundItem is Sample s))
            {
                MessageBox.Show("Wybierz próbkê do podgl¹du/drukowania.", "Druk", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Ensure QR for selected sample is available
            if (_currentQrBitmap == null || _currentQrSampleId != s.Id)
            {
                GenerateAndShowQr(s);
            }

            var pd = new PrintDocument();
            pd.DefaultPageSettings.Landscape = false;
            pd.PrintPage += (sdr, ev) => PrintLabel(ev, s);

            using var preview = new PrintPreviewDialog();
            preview.Document = pd;
            preview.WindowState = FormWindowState.Maximized;
            preview.ShowDialog(this);
        }

        private void PrintLabel(PrintPageEventArgs e, Sample sample)
        {
            var g = e.Graphics;
            var bounds = e.MarginBounds;

            // Calculate QR area (left third)
            int qrAreaWidth = Math.Min(bounds.Width / 3, bounds.Height);
            int qrSize = qrAreaWidth;
            var qrRect = new Rectangle(bounds.Left, bounds.Top, qrSize, qrSize);

            // Draw QR (scale to fit)
            if (_currentQrBitmap != null && _currentQrSampleId == sample.Id)
            {
                g.DrawImage(_currentQrBitmap, qrRect);
            }
            else
            {
                // fallback: generate temporary bitmap to draw
                using var qr = CreateQrBitmapForSample(sample);
                if (qr != null)
                {
                    g.DrawImage(qr, qrRect);
                }
            }

            // Text area to the right
            var textRect = new Rectangle(bounds.Left + qrSize + 20, bounds.Top, bounds.Width - qrSize - 20, qrSize);
            using var nameFont = new Font("Segoe UI", 18, FontStyle.Bold);
            using var metaFont = new Font("Segoe UI", 10, FontStyle.Regular);

            var sf = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Near };

            // Draw sample name (wrap)
            g.DrawString(sample.Name, nameFont, Brushes.Black, textRect, sf);

            // Lower area for metadata
            var metaTop = bounds.Top + qrSize - 60;
            var metaRect = new Rectangle(bounds.Left + qrSize + 20, metaTop, bounds.Width - qrSize - 20, 60);
            var metaText = $"ID: {sample.Id}\nTyp: {sample.Type}\nData: {sample.DateTaken:yyyy-MM-dd HH:mm}";
            g.DrawString(metaText, metaFont, Brushes.Black, metaRect, sf);

            e.HasMorePages = false;
        }

        private Bitmap? CreateQrBitmapForSample(Sample s)
        {
            try
            {
                var payload = System.Text.Json.JsonSerializer.Serialize(new
                {
                    s.Id,
                    s.Name,
                    s.Type,
                    DateTaken = s.DateTaken.ToString("o")
                });

                using var qrGen = new QRCodeGenerator();
                using var data = qrGen.CreateQrCode(payload, QRCodeGenerator.ECCLevel.Q);
                using var qrCode = new QRCode(data);
                return qrCode.GetGraphic(20);
            }
            catch
            {
                return null;
            }
        }

        // Generate a short unique ID (8 hex chars) that doesn't collide with existing IDs in DB
        private string GenerateUniqueShortId()
        {
            var existing = new HashSet<string>(Database.GetAllSamples().Select(x => x.Id));
            string id;
            do
            {
                id = Guid.NewGuid().ToString("N").Substring(0, 8);
            } while (existing.Contains(id));
            return id;
        }

        // Simple runtime dialog for add/edit
        private Sample? ShowAddEditDialog(Sample? existing = null)
        {
            var form = new Form()
            {
                Text = existing == null ? "Dodaj próbkê" : "Edytuj próbkê",
                Size = new Size(420, 320),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var lblId = new Label() { Text = "ID:", Left = 10, Top = 15, Width = 80 };
            var txtId = new TextBox() { Left = 100, Top = 12, Width = 280 };
            var lblName = new Label() { Text = "Nazwa:", Left = 10, Top = 50, Width = 80 };
            var txtName = new TextBox() { Left = 100, Top = 47, Width = 280 };
            var lblType = new Label() { Text = "Typ:", Left = 10, Top = 85, Width = 80 };
            var cmbType = new ComboBox() { Left = 100, Top = 82, Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbType.Items.AddRange(new object[] { "DNA", "RNA", "Bia³ko", "Inne" });
            var lblDate = new Label() { Text = "Data pobrania:", Left = 10, Top = 120, Width = 80 };
            var dtp = new DateTimePicker() { Left = 100, Top = 117, Width = 180, Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy-MM-dd HH:mm" };
            var lblDesc = new Label() { Text = "Opis:", Left = 10, Top = 155, Width = 80 };
            var txtDesc = new TextBox() { Left = 100, Top = 152, Width = 280, Height = 60, Multiline = true, ScrollBars = ScrollBars.Vertical };

            var btnOk = new Button() { Text = "OK", Left = 220, Width = 80, Top = 230, DialogResult = DialogResult.OK };
            var btnCancel = new Button() { Text = "Anuluj", Left = 310, Width = 80, Top = 230, DialogResult = DialogResult.Cancel };

            form.Controls.AddRange(new Control[] { lblId, txtId, lblName, txtName, lblType, cmbType, lblDate, dtp, lblDesc, txtDesc, btnOk, btnCancel });
            form.AcceptButton = btnOk;
            form.CancelButton = btnCancel;

            if (existing != null)
            {
                txtId.Text = existing.Id;
                txtId.ReadOnly = true;
                txtName.Text = existing.Name;
                cmbType.SelectedItem = existing.Type;
                dtp.Value = existing.DateTaken;
                txtDesc.Text = existing.Description;
            }
            else
            {
                txtId.Text = GenerateUniqueShortId();
                cmbType.SelectedIndex = 3; // Inne
            }

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Nazwa jest wymagana.", "Walidacja", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }

                return new Sample
                {
                    Id = txtId.Text,
                    Name = txtName.Text.Trim(),
                    Type = cmbType.SelectedItem?.ToString() ?? "Inne",
                    DateTaken = dtp.Value,
                    Description = txtDesc.Text.Trim()
                };
            }

            return null;
        }
    }
}

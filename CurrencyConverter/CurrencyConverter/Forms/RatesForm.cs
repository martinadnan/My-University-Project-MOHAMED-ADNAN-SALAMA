using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using CurrencyConverter.Models;
using CurrencyConverter.Services;

namespace CurrencyConverter.Forms
{
    public class RatesForm : Form
    {
        private readonly RateRepository repository;

        private DataGridView grid;
        private Label lblDate;
        private Label lblCount;
        private Label lblTitle;
        private Button btnImport;
        private ComboBox cmbDates;

        public RatesForm(RateRepository rateRepository)
        {
            if (rateRepository == null)
                throw new ArgumentNullException("rateRepository");

            repository = rateRepository;

            InitializeForm();

            RefreshDates();
        }

        private void InitializeForm()
        {
            Text = "أسعار العملات";
            Size = new Size(950, 650);
            MinimumSize = new Size(800, 550);
            StartPosition = FormStartPosition.CenterParent;

            BackColor = Color.FromArgb(242, 246, 250);

            Font = new Font("Tahoma", 10);

            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;

            lblTitle = new Label();
            lblTitle.Text = "إدارة أسعار العملات";
            lblTitle.Font = new Font("Tahoma", 18, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(24, 57, 88);
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Height = 65;
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            Panel topPanel = new Panel();
            topPanel.Dock = DockStyle.Top;
            topPanel.Height = 110;
            topPanel.BackColor = Color.White;

            Label lblSelectDate = new Label();
            lblSelectDate.Text = "تاريخ الأسعار:";
            lblSelectDate.Location = new Point(760, 22);
            lblSelectDate.Size = new Size(130, 30);
            lblSelectDate.TextAlign = ContentAlignment.MiddleRight;

            cmbDates = new ComboBox();
            cmbDates.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDates.Location = new Point(570, 22);
            cmbDates.Size = new Size(180, 30);
            cmbDates.SelectedIndexChanged +=
                CmbDates_SelectedIndexChanged;

            btnImport = new Button();
            btnImport.Text = "استيراد ملفات JSON";
            btnImport.Location = new Point(350, 20);
            btnImport.Size = new Size(190, 38);
            btnImport.BackColor = Color.FromArgb(35, 112, 166);
            btnImport.ForeColor = Color.White;
            btnImport.FlatStyle = FlatStyle.Flat;
            btnImport.FlatAppearance.BorderSize = 0;
            btnImport.Cursor = Cursors.Hand;
            btnImport.Click += BtnImport_Click;

            lblDate = new Label();
            lblDate.Text = "تاريخ البيانات: -";
            lblDate.Location = new Point(490, 70);
            lblDate.Size = new Size(250, 25);

            lblCount = new Label();
            lblCount.Text = "عدد العملات: 0";
            lblCount.Location = new Point(270, 70);
            lblCount.Size = new Size(200, 25);

            topPanel.Controls.Add(lblSelectDate);
            topPanel.Controls.Add(cmbDates);
            topPanel.Controls.Add(btnImport);
            topPanel.Controls.Add(lblDate);
            topPanel.Controls.Add(lblCount);

            grid = new DataGridView();
            grid.Dock = DockStyle.Fill;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;

            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;

            grid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            grid.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            grid.MultiSelect = false;
            grid.RowHeadersVisible = false;

            grid.EnableHeadersVisualStyles = false;

            grid.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(24, 57, 88);

            grid.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            grid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Tahoma", 10, FontStyle.Bold);

            grid.ColumnHeadersHeight = 42;
            grid.RowTemplate.Height = 35;

            grid.Columns.Add("Code", "رمز العملة");
            grid.Columns.Add("Name", "اسم العملة");
            grid.Columns.Add("Rate", "السعر مقابل الدولار");

            grid.Columns["Code"].FillWeight = 25;
            grid.Columns["Name"].FillWeight = 40;
            grid.Columns["Rate"].FillWeight = 35;

            Controls.Add(grid);
            Controls.Add(topPanel);
            Controls.Add(lblTitle);
        }

        private void BtnImport_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "اختر ملفات أسعار العملات";

                dialog.Filter =
                    "JSON Files (*.json)|*.json|All Files (*.*)|*.*";

                dialog.Multiselect = true;

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                int imported =
                    repository.ImportFiles(dialog.FileNames);

                RefreshDates();

                string message =
                    "تم استيراد " + imported + " ملف بنجاح.";

                if (repository.LastImportErrors.Count > 0)
                {
                    message += Environment.NewLine +
                               Environment.NewLine +
                               "الملفات التي تعذر استيرادها:" +
                               Environment.NewLine +
                               string.Join(
                                   Environment.NewLine,
                                   repository.LastImportErrors
                               );
                }

                MessageBox.Show(
                    message,
                    "نتيجة الاستيراد",
                    MessageBoxButtons.OK,
                    repository.LastImportErrors.Count > 0
                        ? MessageBoxIcon.Warning
                        : MessageBoxIcon.Information
                );
            }
        }

        private void RefreshDates()
        {
            cmbDates.SelectedIndexChanged -=
                CmbDates_SelectedIndexChanged;

            cmbDates.Items.Clear();

            var files = repository.GetAllFiles();

            foreach (RateFile file in files)
            {
                cmbDates.Items.Add(
                    file.Date.ToString("dd-MM-yyyy")
                );
            }

            cmbDates.SelectedIndexChanged +=
                CmbDates_SelectedIndexChanged;

            if (cmbDates.Items.Count > 0)
            {
                cmbDates.SelectedIndex =
                    cmbDates.Items.Count - 1;

                DisplayRates(
                    files[files.Count - 1]
                );
            }
            else
            {
                grid.Rows.Clear();
                lblDate.Text = "تاريخ البيانات: -";
                lblCount.Text = "عدد العملات: 0";
            }
        }

        private void CmbDates_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            if (cmbDates.SelectedIndex < 0)
                return;

            var files = repository.GetAllFiles();

            if (cmbDates.SelectedIndex >= files.Count)
                return;

            RateFile selectedFile =
                files[cmbDates.SelectedIndex];

            DisplayRates(selectedFile);
        }

        private void DisplayRates(RateFile file)
        {
            if (file == null)
                return;

            grid.Rows.Clear();

            var rates = repository.GetRates(file.Date);

            foreach (CurrencyRate rate in rates)
            {
                grid.Rows.Add(
                    rate.Code,
                    rate.Name,
                    rate.Rate.ToString(
                        "0.0000",
                        CultureInfo.InvariantCulture
                    )
                );
            }

            lblDate.Text =
                "تاريخ البيانات: " +
                file.Date.ToString("dd-MM-yyyy");

            lblCount.Text =
                "عدد العملات: " + rates.Count;
        }
    }
}
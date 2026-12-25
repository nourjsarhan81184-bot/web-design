
using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using CurrencyConverter.Models;
using CurrencyConverter.Services;

namespace CurrencyConverter.Views
{
    public partial class RatesView : UserControl
    {
        private IRatesService ratesService = null!;

        private Label lblTitle = null!;
        private Label lblDate = null!;
        private Label lblRatesInfo = null!;
        private ComboBox cmbRateDates = null!;
        private DataGridView dgvRates = null!;
        private Button btnImportJson = null!;

        public RatesView() : this(new RatesService())
        {
        }

        public RatesView(IRatesService service)
        {
            InitializeComponent();

            ratesService = service;

            BuildInterface();
            RefreshDates();
        }

        private void BuildInterface()
        {
            this.Controls.Clear();
            this.BackColor = Color.White;
            this.RightToLeft = RightToLeft.Yes;
            this.Dock = DockStyle.Fill;

            Panel layoutPanel = new Panel();
            layoutPanel.Size = new Size(500, 455);
            layoutPanel.BackColor = Color.White;

            this.Controls.Add(layoutPanel);

            lblTitle = new Label();
            lblTitle.Text = "أسعار العملات";
            lblTitle.Font = new Font("Tahoma", 18, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(35, 65, 90);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Location = new Point(0, 5);
            lblTitle.Size = new Size(500, 45);
            layoutPanel.Controls.Add(lblTitle);

            btnImportJson = new Button();
            btnImportJson.Text = "استيراد JSON";
            btnImportJson.Font = new Font("Tahoma", 9, FontStyle.Bold);
            btnImportJson.BackColor = Color.FromArgb(40, 110, 160);
            btnImportJson.ForeColor = Color.White;
            btnImportJson.FlatStyle = FlatStyle.Flat;
            btnImportJson.Location = new Point(0, 60);
            btnImportJson.Size = new Size(145, 35);
            btnImportJson.Click += BtnImportJson_Click;
            layoutPanel.Controls.Add(btnImportJson);

            lblDate = new Label();
            lblDate.Text = "التاريخ";
            lblDate.Font = new Font("Tahoma", 9);
            lblDate.Location = new Point(420, 60);
            lblDate.Size = new Size(75, 35);
            lblDate.TextAlign = ContentAlignment.MiddleCenter;
            layoutPanel.Controls.Add(lblDate);

            cmbRateDates = new ComboBox();
            cmbRateDates.Font = new Font("Tahoma", 9);
            cmbRateDates.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRateDates.Location = new Point(280, 60);
            cmbRateDates.Size = new Size(135, 30);
            cmbRateDates.SelectedIndexChanged +=
                CmbRateDates_SelectedIndexChanged;
            layoutPanel.Controls.Add(cmbRateDates);

            dgvRates = new DataGridView();
            dgvRates.Location = new Point(0, 110);
            dgvRates.Size = new Size(500, 300);
            dgvRates.BackgroundColor = Color.White;
            dgvRates.BorderStyle = BorderStyle.None;
            dgvRates.AllowUserToAddRows = false;
            dgvRates.AllowUserToDeleteRows = false;
            dgvRates.ReadOnly = true;
            dgvRates.RowHeadersVisible = false;
            dgvRates.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvRates.RightToLeft = RightToLeft.Yes;
            dgvRates.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvRates.MultiSelect = false;
            dgvRates.EnableHeadersVisualStyles = false;

            dgvRates.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(35, 65, 95);
            dgvRates.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvRates.ColumnHeadersDefaultCellStyle.Font =
                new Font("Tahoma", 9, FontStyle.Bold);
            dgvRates.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvRates.ColumnHeadersHeight = 28;
            dgvRates.DefaultCellStyle.Font = new Font("Tahoma", 9);
            dgvRates.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvRates.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(235, 242, 248);

            dgvRates.RowTemplate.Height = 24;

            dgvRates.Columns.Add("Code", "الرمز");
            dgvRates.Columns.Add("Currency", "العملة");
            dgvRates.Columns.Add("Rate", "لكل دولار");

            layoutPanel.Controls.Add(dgvRates);

            lblRatesInfo = new Label();
            lblRatesInfo.Text = "عدد العملات: 0";
            lblRatesInfo.Font = new Font("Tahoma", 9);
            lblRatesInfo.Location = new Point(0, 415);
            lblRatesInfo.Size = new Size(500, 25);
            lblRatesInfo.TextAlign = ContentAlignment.MiddleRight;
            layoutPanel.Controls.Add(lblRatesInfo);

            this.SizeChanged += (s, e) => CenterLayout(layoutPanel);

            CenterLayout(layoutPanel);
        }

        private void CenterLayout(Panel layoutPanel)
        {
            layoutPanel.Location = new Point(
                Math.Max(0, (this.ClientSize.Width - layoutPanel.Width) / 2),
                Math.Max(0, (this.ClientSize.Height - layoutPanel.Height) / 2)
            );
        }

        private void RefreshDates()
        {
            cmbRateDates.Items.Clear();

            foreach (DateTime date in
                ratesService.Archive.Keys.OrderByDescending(d => d))
            {
                cmbRateDates.Items.Add(
                    date.ToString("dd-MM-yyyy")
                );
            }

            if (cmbRateDates.Items.Count > 0)
            {
                cmbRateDates.SelectedIndex = 0;
            }
            else
            {
                dgvRates.Rows.Clear();
                lblRatesInfo.Text = "لا توجد أسعار متاحة";
            }
        }

        private void CmbRateDates_SelectedIndexChanged(
            object? sender, EventArgs e)
        {
            ShowSelectedRates();
        }

        private void ShowSelectedRates()
        {
            if (cmbRateDates.SelectedItem == null)
                return;

            string selectedDateText =
                cmbRateDates.SelectedItem.ToString()!;

            if (!DateTime.TryParseExact(
                selectedDateText,
                "dd-MM-yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime selectedDate))
                return;

            if (!ratesService.Archive.ContainsKey(selectedDate))
                return;

            DailyExchangeRates dailyRates =
                ratesService.Archive[selectedDate];

            dgvRates.Rows.Clear();

            foreach (var item in dailyRates.Rates)
            {
                dgvRates.Rows.Add(
                    item.Key,
                    GetCurrencyName(item.Key),
                    item.Value.ToString(
                        "F4",
                        CultureInfo.InvariantCulture
                    )
                );
            }

            lblRatesInfo.Text =
                "عدد العملات: " + dailyRates.Rates.Count +
                "     |     تاريخ البيانات: " + selectedDateText;
        }

        private string GetCurrencyName(string code)
        {
            switch (code)
            {
                case "USD": return "دولار أمريكي";
                case "ILS": return "شيكل";
                case "JOD": return "دينار أردني";
                case "EGP": return "جنيه مصري";
                case "SAR": return "ريال سعودي";
                case "AED": return "درهم إماراتي";
                case "KWD": return "دينار كويتي";
                case "QAR": return "ريال قطري";
                case "BHD": return "دينار بحريني";
                case "OMR": return "ريال عماني";
                case "TRY": return "ليرة تركية";
                default: return code;
            }
        }

        private void BtnImportJson_Click(
            object? sender, EventArgs e)
        {
            using OpenFileDialog dialog = new OpenFileDialog();

            dialog.Title = "استيراد ملفات أسعار العملات";
            dialog.Filter =
                "JSON Files (*.json)|*.json|All Files (*.*)|*.*";
            dialog.Multiselect = true;

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                ratesService.ImportFiles(dialog.FileNames);
                RefreshDates();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "تعذر استيراد الملفات:\n" + ex.Message,
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}


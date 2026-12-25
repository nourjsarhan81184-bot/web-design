
using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using CurrencyConverter.Models;
using CurrencyConverter.Services;

namespace CurrencyConverter.Views
{

    public partial class ConverterView : UserControl
    {
        private IRatesService ratesService = null!;
        private ConversionService conversionService = new ConversionService();
        private DailyExchangeRates? latestRates;
        private DateTime latestDate;

        private Panel layoutPanel = null!;

        private ComboBox cmbFrom = null!;
        private ComboBox cmbTo = null!;

        private TextBox txtAmount = null!;
        private TextBox txtResult = null!;

        private Button btnSwap = null!;
        private Button btnConvert = null!;
        private Button btnFavorite = null!;

        private Label lblLatestInfo = null!;
        private Label lblUnitRate = null!;

        private bool isLoading = false;

        public ConverterView()
        {
            InitializeComponent();
        }

        public ConverterView(IRatesService service) : this()
        {
            ratesService = service;

            BuildInterface();
            LoadLatestRates();
        }

        private void BuildInterface()
        {
            this.Controls.Clear();
            this.BackColor = Color.White;
            this.RightToLeft = RightToLeft.Yes;
            this.Dock = DockStyle.Fill;

            layoutPanel = new Panel();
            layoutPanel.Size = new Size(380, 320);
            layoutPanel.BackColor = Color.White;

            this.Controls.Add(layoutPanel);

            Label lblTitle = new Label();
            lblTitle.Text = "تحويل العملات";
            lblTitle.Font = new Font("Tahoma", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(35, 65, 90);
            lblTitle.TextAlign = ContentAlignment.MiddleRight;
            lblTitle.Location = new Point(100, 0);
            lblTitle.Size = new Size(260, 30);

            layoutPanel.Controls.Add(lblTitle);

            lblLatestInfo = new Label();
            lblLatestInfo.Text = "أحدث تاريخ للأسعار";
            lblLatestInfo.Font = new Font("Tahoma", 9);
            lblLatestInfo.TextAlign = ContentAlignment.MiddleRight;
            lblLatestInfo.Location = new Point(0, 30);
            lblLatestInfo.Size = new Size(360, 25);

            layoutPanel.Controls.Add(lblLatestInfo);

            Label lblFrom = new Label();
            lblFrom.Text = "من عملة";
            lblFrom.Font = new Font("Tahoma", 9);
            lblFrom.Location = new Point(240, 60);
            lblFrom.Size = new Size(120, 28);
            lblFrom.TextAlign = ContentAlignment.MiddleRight;

            layoutPanel.Controls.Add(lblFrom);

            cmbFrom = new ComboBox();
            cmbFrom.Font = new Font("Tahoma", 9);
            cmbFrom.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFrom.Location = new Point(0, 60);
            cmbFrom.Size = new Size(230, 28);
            cmbFrom.SelectedIndexChanged += CurrencyChanged;

            layoutPanel.Controls.Add(cmbFrom);

            Label lblAmount = new Label();
            lblAmount.Text = "المبلغ";
            lblAmount.Font = new Font("Tahoma", 9);
            lblAmount.Location = new Point(240, 95);
            lblAmount.Size = new Size(120, 28);
            lblAmount.TextAlign = ContentAlignment.MiddleRight;

            layoutPanel.Controls.Add(lblAmount);

            txtAmount = new TextBox();
            txtAmount.Font = new Font("Tahoma", 9);
            txtAmount.Location = new Point(0, 95);
            txtAmount.Size = new Size(230, 28);
            txtAmount.TextChanged += AmountChanged;

            layoutPanel.Controls.Add(txtAmount);

            btnSwap = new Button();
            btnSwap.Text = "تبديل العملات";
            btnSwap.Font = new Font("Tahoma", 9);
            btnSwap.BackColor = Color.FromArgb(40, 110, 160);
            btnSwap.ForeColor = Color.White;
            btnSwap.FlatStyle = FlatStyle.Flat;
            btnSwap.Location = new Point(0, 130);
            btnSwap.Size = new Size(230, 28);
            btnSwap.Click += BtnSwap_Click;

            layoutPanel.Controls.Add(btnSwap);

            Label lblTo = new Label();
            lblTo.Text = "إلى عملة";
            lblTo.Font = new Font("Tahoma", 9);
            lblTo.Location = new Point(240, 165);
            lblTo.Size = new Size(120, 28);
            lblTo.TextAlign = ContentAlignment.MiddleRight;

            layoutPanel.Controls.Add(lblTo);

            cmbTo = new ComboBox();
            cmbTo.Font = new Font("Tahoma", 9);
            cmbTo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTo.Location = new Point(0, 165);
            cmbTo.Size = new Size(230, 28);
            cmbTo.SelectedIndexChanged += CurrencyChanged;

            layoutPanel.Controls.Add(cmbTo);

            Label lblResult = new Label();
            lblResult.Text = "المبلغ بعد التحويل";
            lblResult.Font = new Font("Tahoma", 9);
            lblResult.Location = new Point(240, 200);
            lblResult.Size = new Size(120, 28);
            lblResult.TextAlign = ContentAlignment.MiddleRight;

            layoutPanel.Controls.Add(lblResult);

            txtResult = new TextBox();
            txtResult.Font = new Font("Tahoma", 9);
            txtResult.Location = new Point(0, 200);
            txtResult.Size = new Size(230, 28);
            txtResult.ReadOnly = true;

            layoutPanel.Controls.Add(txtResult);

            btnConvert = new Button();
            btnConvert.Text = "تحويل";
            btnConvert.Font = new Font("Tahoma", 9);
            btnConvert.BackColor = Color.FromArgb(40, 110, 160);
            btnConvert.ForeColor = Color.White;
            btnConvert.FlatStyle = FlatStyle.Flat;
            btnConvert.Location = new Point(0, 240);
            btnConvert.Size = new Size(110, 30);
            btnConvert.Click += BtnConvert_Click;

            layoutPanel.Controls.Add(btnConvert);

            btnFavorite = new Button();
            btnFavorite.Text = "إضافة للمفضلة";
            btnFavorite.Font = new Font("Tahoma", 9);
            btnFavorite.Location = new Point(120, 240);
            btnFavorite.Size = new Size(110, 30);
            btnFavorite.Click += BtnFavorite_Click;

            layoutPanel.Controls.Add(btnFavorite);

            lblUnitRate = new Label();
            lblUnitRate.Text = "";
            lblUnitRate.Font = new Font("Tahoma", 9);
            lblUnitRate.TextAlign = ContentAlignment.MiddleCenter;
            lblUnitRate.Location = new Point(0, 280);
            lblUnitRate.Size = new Size(360, 30);

            layoutPanel.Controls.Add(lblUnitRate);

            this.SizeChanged += (s, e) => CenterLayout();

            CenterLayout();
        }

        private void CenterLayout()
        {
            layoutPanel.Location = new Point(
                Math.Max(0, (this.ClientSize.Width - layoutPanel.Width) / 2),
                Math.Max(0, (this.ClientSize.Height - layoutPanel.Height) / 2)
            );
        }

        private void LoadLatestRates()
        {
            if (ratesService.Archive.Count == 0)
            {
                lblLatestInfo.Text = "لا توجد أسعار عملات متاحة";
                return;
            }

            latestDate = ratesService.Archive.Keys[
                ratesService.Archive.Count - 1
            ];

            latestRates = ratesService.Archive[latestDate];

            isLoading = true;

            cmbFrom.Items.Clear();
            cmbTo.Items.Clear();

            foreach (string code in latestRates.Rates.Keys.OrderBy(x => x))
            {
                cmbFrom.Items.Add(code);
                cmbTo.Items.Add(code);
            }

            if (cmbFrom.Items.Contains("USD"))
                cmbFrom.SelectedItem = "USD";
            else if (cmbFrom.Items.Count > 0)
                cmbFrom.SelectedIndex = 0;

            if (cmbTo.Items.Contains("ILS"))
                cmbTo.SelectedItem = "ILS";
            else if (cmbTo.Items.Count > 1)
                cmbTo.SelectedIndex = 1;
            else if (cmbTo.Items.Count > 0)
                cmbTo.SelectedIndex = 0;

            isLoading = false;

            UpdateLatestInfo();
            CalculateResult(false);
        }

        private void CurrencyChanged(object? sender, EventArgs e)
        {
            if (isLoading)
                return;

            UpdateLatestInfo();
            CalculateResult(false);
        }

        private void AmountChanged(object? sender, EventArgs e)
        {
            CalculateResult(false);
        }

        private void UpdateLatestInfo()
        {
            if (latestRates == null ||
                cmbFrom.SelectedItem == null ||
                cmbTo.SelectedItem == null)
                return;

            string from = cmbFrom.SelectedItem.ToString()!;
            string to = cmbTo.SelectedItem.ToString()!;

            if (!latestRates.Rates.TryGetValue(from, out decimal sourceRate) ||
                !latestRates.Rates.TryGetValue(to, out decimal targetRate))
                return;

            decimal unitRate = targetRate / sourceRate;

            lblLatestInfo.Text =
                "أحدث تاريخ للأسعار: " +
                latestDate.ToString("yyyy-MM-dd");

            lblUnitRate.Text =
                "1 " + from + " = " +
                unitRate.ToString("F6", CultureInfo.InvariantCulture) +
                " " + to;
        }

        private bool CalculateResult(bool showMessage)
        {
            txtResult.Clear();

            if (latestRates == null)
                return false;

            if (cmbFrom.SelectedItem == null ||
                cmbTo.SelectedItem == null)
            {
                if (showMessage)
                    MessageBox.Show("يرجى اختيار العملتين.");

                return false;
            }

            if (!decimal.TryParse(
                    txtAmount.Text,
                    NumberStyles.Number,
                    CultureInfo.CurrentCulture,
                    out decimal amount)
                &&
                !decimal.TryParse(
                    txtAmount.Text,
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out amount))
            {
                if (showMessage)
                {
                    MessageBox.Show(
                        "يرجى إدخال مبلغ رقمي صحيح.",
                        "تنبيه",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }

                return false;
            }

            if (amount < 0)
            {
                if (showMessage)
                {
                    MessageBox.Show(
                        "لا يمكن إدخال مبلغ سالب.",
                        "تنبيه",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }

                return false;
            }

            string from = cmbFrom.SelectedItem.ToString()!;
            string to = cmbTo.SelectedItem.ToString()!;

            if (!latestRates.Rates.TryGetValue(from, out decimal sourceRate) ||
                !latestRates.Rates.TryGetValue(to, out decimal targetRate))
            {
                if (showMessage)
                    MessageBox.Show("أسعار العملات غير متاحة.");

                return false;
            }

            decimal result = conversionService.Convert(
               amount,
              sourceRate,
              targetRate
            );

            txtResult.Text = result.ToString(
                "F4",
                CultureInfo.InvariantCulture
            ) + " " + to;

            UpdateLatestInfo();

            return true;
        }

        public void SetCurrencies(string from, string to)
        {
            if (!cmbFrom.Items.Contains(from) ||
                !cmbTo.Items.Contains(to))
                return;

            isLoading = true;

            cmbFrom.SelectedItem = from;
            cmbTo.SelectedItem = to;

            isLoading = false;

            UpdateLatestInfo();
            CalculateResult(false);
        }

        private void BtnConvert_Click(object? sender, EventArgs e)
        {
            CalculateResult(true);
        }

        private void BtnSwap_Click(object? sender, EventArgs e)
        {
            if (cmbFrom.SelectedItem == null ||
                cmbTo.SelectedItem == null)
                return;

            object from = cmbFrom.SelectedItem;
            object to = cmbTo.SelectedItem;

            isLoading = true;

            cmbFrom.SelectedItem = to;
            cmbTo.SelectedItem = from;

            isLoading = false;

            UpdateLatestInfo();
            CalculateResult(false);
        }

        private void BtnFavorite_Click(object? sender, EventArgs e)
        {
            if (cmbFrom.SelectedItem == null ||
                cmbTo.SelectedItem == null)
            {
                MessageBox.Show("يرجى اختيار العملتين أولاً.");
                return;
            }

            string from = cmbFrom.SelectedItem.ToString()!;
            string to = cmbTo.SelectedItem.ToString()!;

            Tuple<string, string> pair =
                Tuple.Create(from, to);

            if (Form2.Favorites.Contains(pair))
            {
                MessageBox.Show("زوج العملات موجود بالفعل في المفضلة.");
                return;
            }

            Form2.Favorites.Add(pair);
        }
    }
}

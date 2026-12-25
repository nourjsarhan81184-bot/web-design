

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using CurrencyConverter.Services;

namespace CurrencyConverter.Views
{
    public partial class HistoricalView : UserControl
    {
        private IRatesService ratesService = null!;

        private Panel layoutPanel = null!;
        private Panel chartPanel = null!;

        private DateTimePicker dtpFrom = null!;
        private DateTimePicker dtpTo = null!;

        private ComboBox cmbCurrency = null!;
        private Button btnShowChart = null!;

        private Label lblStatistics = null!;

        private List<(DateTime Date, decimal Rate)> chartData =
            new List<(DateTime Date, decimal Rate)>();

        public HistoricalView()
        {
            InitializeComponent();
        }

        public HistoricalView(IRatesService service) : this()
        {
            ratesService = service;

            BuildInterface();
            LoadAvailableData();
        }

        private void BuildInterface()
        {
            this.Controls.Clear();
            this.BackColor = Color.FromArgb(245, 248, 251);
            this.RightToLeft = RightToLeft.Yes;
            this.Dock = DockStyle.Fill;

            layoutPanel = new Panel();
            layoutPanel.Size = new Size(480, 295);
            layoutPanel.BackColor = Color.FromArgb(245, 248, 251);

            this.Controls.Add(layoutPanel);

            Label lblTitle = new Label();
            lblTitle.Text = "التحليل التاريخي مقابل الدولار";
            lblTitle.Font = new Font("Tahoma", 14, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(35, 65, 90);
            lblTitle.TextAlign = ContentAlignment.MiddleRight;
            lblTitle.Location = new Point(150, 0);
            lblTitle.Size = new Size(320, 28);

            layoutPanel.Controls.Add(lblTitle);

            Label lblFrom = new Label();
            lblFrom.Text = "من تاريخ";
            lblFrom.Font = new Font("Tahoma", 9);
            lblFrom.Location = new Point(390, 30);
            lblFrom.Size = new Size(80, 27);
            lblFrom.TextAlign = ContentAlignment.MiddleRight;

            layoutPanel.Controls.Add(lblFrom);

            dtpFrom = new DateTimePicker();
            dtpFrom.Font = new Font("Tahoma", 9);
            dtpFrom.Format = DateTimePickerFormat.Custom;
            dtpFrom.CustomFormat = "dd-MM-yyyy";
            dtpFrom.Location = new Point(265, 30);
            dtpFrom.Size = new Size(120, 27);

            layoutPanel.Controls.Add(dtpFrom);

            Label lblTo = new Label();
            lblTo.Text = "إلى تاريخ";
            lblTo.Font = new Font("Tahoma", 9);
            lblTo.Location = new Point(390, 62);
            lblTo.Size = new Size(80, 27);
            lblTo.TextAlign = ContentAlignment.MiddleRight;

            layoutPanel.Controls.Add(lblTo);

            dtpTo = new DateTimePicker();
            dtpTo.Font = new Font("Tahoma", 9);
            dtpTo.Format = DateTimePickerFormat.Custom;
            dtpTo.CustomFormat = "dd-MM-yyyy";
            dtpTo.Location = new Point(265, 62);
            dtpTo.Size = new Size(120, 27);

            layoutPanel.Controls.Add(dtpTo);

            Label lblCurrency = new Label();
            lblCurrency.Text = "العملة";
            lblCurrency.Font = new Font("Tahoma", 9);
            lblCurrency.Location = new Point(140, 30);
            lblCurrency.Size = new Size(50, 27);
            lblCurrency.TextAlign = ContentAlignment.MiddleRight;

            layoutPanel.Controls.Add(lblCurrency);

            cmbCurrency = new ComboBox();
            cmbCurrency.Font = new Font("Tahoma", 9);
            cmbCurrency.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCurrency.Location = new Point(5, 30);
            cmbCurrency.Size = new Size(130, 27);

            layoutPanel.Controls.Add(cmbCurrency);

            btnShowChart = new Button();
            btnShowChart.Text = "عرض الرسم";
            btnShowChart.Font = new Font("Tahoma", 9);
            btnShowChart.BackColor = Color.FromArgb(40, 110, 160);
            btnShowChart.ForeColor = Color.White;
            btnShowChart.FlatStyle = FlatStyle.Flat;
            btnShowChart.FlatAppearance.BorderSize = 0;
            btnShowChart.Location = new Point(5, 62);
            btnShowChart.Size = new Size(130, 27);
            btnShowChart.Click += BtnShowChart_Click;

            layoutPanel.Controls.Add(btnShowChart);

            chartPanel = new Panel();
            chartPanel.Location = new Point(0, 103);
            chartPanel.Size = new Size(480, 143);
            chartPanel.BackColor = Color.White;
            chartPanel.BorderStyle = BorderStyle.FixedSingle;
            chartPanel.Paint += ChartPanel_Paint;

            layoutPanel.Controls.Add(chartPanel);

            lblStatistics = new Label();
            lblStatistics.Text = "";
            lblStatistics.Font = new Font("Tahoma", 8);
            lblStatistics.ForeColor = Color.FromArgb(65, 75, 90);
            lblStatistics.TextAlign = ContentAlignment.MiddleCenter;
            lblStatistics.Location = new Point(0, 250);
            lblStatistics.Size = new Size(480, 35);

            layoutPanel.Controls.Add(lblStatistics);

            this.SizeChanged += (s, e) => CenterLayout();

            CenterLayout();
        }

        private void CenterLayout()
        {
            if (layoutPanel == null)
                return;

            layoutPanel.Location = new Point(
                Math.Max(0,
                    (this.ClientSize.Width - layoutPanel.Width) / 2),

                Math.Max(0,
                    (this.ClientSize.Height - layoutPanel.Height) / 2)
            );
        }

        private void LoadAvailableData()
        {
            if (ratesService.Archive.Count == 0)
            {
                lblStatistics.Text = "لا توجد بيانات أسعار متاحة";
                btnShowChart.Enabled = false;
                return;
            }

            DateTime firstDate = ratesService.Archive.Keys.First();
            DateTime lastDate = ratesService.Archive.Keys.Last();

            dtpFrom.MinDate = firstDate;
            dtpFrom.Value = firstDate;
            dtpFrom.MaxDate = lastDate;

            dtpTo.MinDate = firstDate;
            dtpTo.Value = lastDate;
            dtpTo.MaxDate = lastDate;

            var latestRates = ratesService.Archive[lastDate];

            cmbCurrency.Items.Clear();

            foreach (string code in latestRates.Rates.Keys
                .Where(x => x != "USD")
                .OrderBy(x => x))
            {
                cmbCurrency.Items.Add(code);
            }

            if (cmbCurrency.Items.Contains("ILS"))
                cmbCurrency.SelectedItem = "ILS";
            else if (cmbCurrency.Items.Count > 0)
                cmbCurrency.SelectedIndex = 0;

            if (cmbCurrency.Items.Count > 0)
                ShowChart();
            else
                lblStatistics.Text = "لا توجد عملات متاحة للتحليل";
        }

        private void BtnShowChart_Click(object? sender, EventArgs e)
        {
            ShowChart();
        }

        private void ShowChart()
        {
            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                MessageBox.Show(
                    "تاريخ البداية يجب أن يكون قبل تاريخ النهاية.",
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (cmbCurrency.SelectedItem == null)
                return;

            string currency = cmbCurrency.SelectedItem.ToString()!;

            chartData.Clear();

            foreach (var item in ratesService.Archive)
            {
                if (item.Key.Date < dtpFrom.Value.Date ||
                    item.Key.Date > dtpTo.Value.Date)
                    continue;

                if (item.Value.Rates.TryGetValue(
                    currency, out decimal rate))
                {
                    chartData.Add((item.Key, rate));
                }
            }

            chartData = chartData
                .OrderBy(x => x.Date)
                .ToList();

            if (chartData.Count == 0)
            {
                lblStatistics.Text = "لا توجد بيانات ضمن الفترة المحددة";
                chartPanel.Invalidate();

                MessageBox.Show(
                    "لا توجد بيانات لهذه العملة خلال الفترة المحددة.",
                    "لا توجد بيانات",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return;
            }

            decimal minimum = chartData.Min(x => x.Rate);
            decimal maximum = chartData.Max(x => x.Rate);
            decimal average = chartData.Average(x => x.Rate);

            lblStatistics.Text =
                "عدد الأيام: " + chartData.Count +
                "    |    أدنى سعر: " +
                minimum.ToString("F4", CultureInfo.InvariantCulture) +
                "    |    أعلى سعر: " +
                maximum.ToString("F4", CultureInfo.InvariantCulture) +
                "    |    المتوسط: " +
                average.ToString("F4", CultureInfo.InvariantCulture);

            chartPanel.Invalidate();
        }

        private void ChartPanel_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            if (chartData.Count == 0)
            {
                using Font emptyFont = new Font("Tahoma", 9);

                string message = "لا توجد بيانات لعرض الرسم";

                SizeF size = g.MeasureString(message, emptyFont);

                g.DrawString(
                    message,
                    emptyFont,
                    Brushes.Gray,
                    (chartPanel.Width - size.Width) / 2,
                    (chartPanel.Height - size.Height) / 2
                );

                return;
            }

            int left = 48;
            int right = 12;
            int top = 12;
            int bottom = 28;

            int plotWidth = chartPanel.Width - left - right;
            int plotHeight = chartPanel.Height - top - bottom;

            decimal minimum = chartData.Min(x => x.Rate);
            decimal maximum = chartData.Max(x => x.Rate);

            decimal difference = maximum - minimum;
            decimal padding = difference == 0
                ? 0.01m
                : difference * 0.15m;

            decimal chartMinimum = minimum - padding;
            decimal chartMaximum = maximum + padding;

            using Pen gridPen = new Pen(
                Color.FromArgb(225, 230, 235), 1);

            using Pen axisPen = new Pen(Color.Gray, 1);

            using Pen linePen = new Pen(
                Color.FromArgb(45, 115, 155), 2);

            using SolidBrush pointBrush = new SolidBrush(
                Color.FromArgb(45, 115, 155));

            using Font axisFont = new Font("Tahoma", 7);

            using Font dateFont = new Font("Tahoma", 7);

            for (int i = 0; i <= 4; i++)
            {
                float y = top + i * plotHeight / 4f;

                g.DrawLine(
                    gridPen,
                    left,
                    y,
                    left + plotWidth,
                    y
                );

                decimal value = chartMaximum -
                    (chartMaximum - chartMinimum) * i / 4m;

                string text = value.ToString(
                    "F2",
                    CultureInfo.InvariantCulture
                );

                SizeF textSize = g.MeasureString(text, axisFont);

                g.DrawString(
                    text,
                    axisFont,
                    Brushes.DimGray,
                    left - textSize.Width - 5,
                    y - textSize.Height / 2
                );
            }

            g.DrawLine(
                axisPen,
                left,
                top,
                left,
                top + plotHeight
            );

            g.DrawLine(
                axisPen,
                left,
                top + plotHeight,
                left + plotWidth,
                top + plotHeight
            );

            PointF[] points = new PointF[chartData.Count];

            for (int i = 0; i < chartData.Count; i++)
            {
                float x = chartData.Count == 1
                    ? left + plotWidth / 2f
                    : left + i * plotWidth /
                        (float)(chartData.Count - 1);

                decimal ratio =
                    (chartData[i].Rate - chartMinimum) /
                    (chartMaximum - chartMinimum);

                float y = top + plotHeight -
                    (float)ratio * plotHeight;

                points[i] = new PointF(x, y);

                string dateText =
                    chartData[i].Date.ToString("dd-MM");

                SizeF dateSize =
                    g.MeasureString(dateText, dateFont);

                g.DrawString(
                    dateText,
                    dateFont,
                    Brushes.DimGray,
                    x - dateSize.Width / 2,
                    top + plotHeight + 4
                );
            }

            if (points.Length > 1)
                g.DrawLines(linePen, points);

            foreach (PointF point in points)
            {
                g.FillEllipse(
                    pointBrush,
                    point.X - 3,
                    point.Y - 3,
                    6,
                    6
                );
            }
        }
    }
}

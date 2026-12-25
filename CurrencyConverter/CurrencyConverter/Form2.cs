
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using CurrencyConverter.Services;
using System.Globalization;
using CurrencyConverter.Models;
using CurrencyConverter.Views;

namespace CurrencyConverter
{
    public partial class Form2 : Form
    {
        private void Form2_Load(object sender, EventArgs e)
        {
        }
        private Panel sidePanel = null!;
        private Panel contentPanel = null!;
        private Button btnToggle = null!;
        private bool menuExpanded = true;
        private int expandedWidth = 220;
        private int collapsedWidth = 65;

        public static List<Tuple<string, string>> Favorites =
    new List<Tuple<string, string>>();
        private IRatesService ratesService = new RatesService();
        private ConverterView? converterView;


        public Form2()
        {
            InitializeComponent();
            BuildMainInterface();

            try
            {
                ratesService.LoadInitialFiles();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "تعذر تحميل ملفات أسعار العملات:\n" + ex.Message,
                    "خطأ في تحميل الأسعار",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void BuildMainInterface()
        {
            this.Controls.Clear();
            this.Text = "Currency Converter";
            this.Size = new Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.WhiteSmoke;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;

            sidePanel = new Panel();
            sidePanel.Dock = DockStyle.Right;
            sidePanel.Width = expandedWidth;
            sidePanel.BackColor = Color.FromArgb(35, 45, 65);
            this.Controls.Add(sidePanel);

            contentPanel = new Panel();
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.BackColor = Color.WhiteSmoke;
            this.Controls.Add(contentPanel);

            btnToggle = new Button();
            btnToggle.Text = "☰ القائمة";
            btnToggle.Dock = DockStyle.Top;
            btnToggle.Height = 50;
            btnToggle.FlatStyle = FlatStyle.Flat;
            btnToggle.ForeColor = Color.White;
            btnToggle.BackColor = Color.FromArgb(35, 45, 65);
            btnToggle.FlatAppearance.BorderSize = 0;
            btnToggle.Click += BtnToggle_Click;
            sidePanel.Controls.Add(btnToggle);

            AddMenuButton("الرئيسية", 50, ShowHome);
            AddMenuButton("أسعار العملات", 100, ShowRates);
            AddMenuButton("تحويل العملات", 150, ShowConverter);
            AddMenuButton("المفضلة", 200, ShowFavorites);
            AddMenuButton("التحليل التاريخي", 250, ShowHistorical);
            AddMenuButton("تسجيل الخروج", 300, Logout);

            ShowHome();
        }

        private void AddMenuButton(string text, int top, Action action)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Top = top;
            btn.Left = 0;
            btn.Width = expandedWidth;
            btn.Height = 45;
            btn.FlatStyle = FlatStyle.Flat;
            btn.ForeColor = Color.White;
            btn.BackColor = Color.FromArgb(35, 45, 65);
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += (sender, e) => action();
            sidePanel.Controls.Add(btn);
        }

        private void BtnToggle_Click(object? sender, EventArgs e)
        {
            menuExpanded = !menuExpanded;

            sidePanel.Width = menuExpanded
                ? expandedWidth
                : collapsedWidth;

            btnToggle.Text = menuExpanded
                ? "☰ القائمة"
                : "☰";

            foreach (Control control in sidePanel.Controls)
            {
                if (control is Button && control != btnToggle)
                {
                    control.Width = sidePanel.Width;

                    if (!menuExpanded)
                    {
                        control.Text = "";
                    }
                    else
                    {
                        control.Text = GetButtonText(control.Top);
                    }
                }
            }
        }

        private string GetButtonText(int top)
        {
            switch (top)
            {
                case 50: return "الرئيسية";
                case 100: return "أسعار العملات";
                case 150: return "تحويل العملات";
                case 200: return "المفضلة";
                case 250: return "التحليل التاريخي";
                case 300: return "تسجيل الخروج";
                default: return "";
            }
        }

        private void ShowHome()
        {
            contentPanel.Controls.Clear();
            contentPanel.BackColor = Color.FromArgb(245, 248, 251);
            contentPanel.RightToLeft = RightToLeft.Yes;

            Panel homePanel = new Panel();
            homePanel.Size = new Size(520, 170);
            homePanel.BackColor = contentPanel.BackColor;
            homePanel.Location = new Point(
                (contentPanel.ClientSize.Width - homePanel.Width) / 2,
                (contentPanel.ClientSize.Height - homePanel.Height) / 2
            );

            Label lblTitle = new Label();
            lblTitle.Text = "نظام تحويل العملات";
            lblTitle.Font = new Font("Tahoma", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(35, 65, 90);
            lblTitle.TextAlign = ContentAlignment.MiddleRight;
            lblTitle.Location = new Point(0, 0);
            lblTitle.Size = new Size(520, 30);
            homePanel.Controls.Add(lblTitle);

            Label lblWelcome = new Label();
            lblWelcome.Text = "مرحبا بك في نظام تحويل العملات";
            lblWelcome.Font = new Font("Tahoma", 13, FontStyle.Bold);
            lblWelcome.ForeColor = Color.FromArgb(65, 75, 90);
            lblWelcome.TextAlign = ContentAlignment.MiddleRight;
            lblWelcome.Location = new Point(0, 40);
            lblWelcome.Size = new Size(520, 30);
            homePanel.Controls.Add(lblWelcome);

            Label lblDescription = new Label();
            lblDescription.Text = "إدارة أسعار الصرف وتحويل العملات وتحليلها تاريخياً";
            lblDescription.Font = new Font("Tahoma", 10);
            lblDescription.ForeColor = Color.FromArgb(75, 85, 100);
            lblDescription.TextAlign = ContentAlignment.MiddleRight;
            lblDescription.Location = new Point(0, 80);
            lblDescription.Size = new Size(520, 25);
            homePanel.Controls.Add(lblDescription);

            Label lblInstruction = new Label();
            lblInstruction.Text = "اختر إحدى الوظائف من القائمة الجانبية";
            lblInstruction.Font = new Font("Tahoma", 10);
            lblInstruction.ForeColor = Color.FromArgb(75, 85, 100);
            lblInstruction.TextAlign = ContentAlignment.MiddleRight;
            lblInstruction.Location = new Point(0, 120);
            lblInstruction.Size = new Size(520, 25);
            homePanel.Controls.Add(lblInstruction);

            contentPanel.Controls.Add(homePanel);
        }

        private void ShowRates()
        {
            contentPanel.Controls.Clear();

            RatesView ratesView = new RatesView(ratesService);

            ratesView.Dock = DockStyle.Fill;

            contentPanel.Controls.Add(ratesView);
        }

        private void ShowConverter()
        {
            contentPanel.Controls.Clear();

            converterView = new ConverterView(ratesService);

            converterView.Dock = DockStyle.Fill;

            contentPanel.Controls.Add(converterView);
        }

        private void ShowFavorites()
        {
            contentPanel.Controls.Clear();

            FavoritesView favoritesView = new FavoritesView((from, to) =>
            {
                ShowConverter();
                converterView?.SetCurrencies(from, to);
            });

            favoritesView.Dock = DockStyle.Fill;

            contentPanel.Controls.Add(favoritesView);
        }

        private void ShowHistorical()
        {
            contentPanel.Controls.Clear();

            HistoricalView historicalView =
                new HistoricalView(ratesService);

            historicalView.Dock = DockStyle.Fill;

            contentPanel.Controls.Add(historicalView);
        }

        private void ShowPageTitle(string title)
        {
            contentPanel.Controls.Clear();

            Label lbl = new Label();
            lbl.Text = title;
            lbl.Dock = DockStyle.Top;
            lbl.Height = 80;
            lbl.TextAlign = ContentAlignment.MiddleCenter;
            lbl.Font = new Font("Arial", 20, FontStyle.Bold);

            contentPanel.Controls.Add(lbl);
        }

        private void Logout()
        {
            Favorites.Clear();

            Form1? loginForm = Application.OpenForms["Form1"] as Form1;

            if (loginForm != null)
            {
                loginForm.Show();
            }

            this.Close();
        }
    }
}

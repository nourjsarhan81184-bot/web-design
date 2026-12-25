
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverter.Views
{
    public partial class FavoritesView : UserControl
    {
        private DataGridView dgvFavorites = null!;
        private Button btnUse = null!;
        private Button btnDelete = null!;
        private Panel layoutPanel = null!;

        private Action<string, string> usePairAction = null!;

        public FavoritesView(Action<string, string> usePair)
        {
            InitializeComponent();

            usePairAction = usePair;

            BuildInterface();
            RefreshFavorites();
        }

        private void BuildInterface()
        {
            this.Controls.Clear();
            this.BackColor = Color.FromArgb(245, 248, 251);
            this.RightToLeft = RightToLeft.Yes;
            this.Dock = DockStyle.Fill;

            layoutPanel = new Panel();
            layoutPanel.Size = new Size(480, 235);
            layoutPanel.BackColor = Color.FromArgb(245, 248, 251);

            this.Controls.Add(layoutPanel);

            Label lblTitle = new Label();
            lblTitle.Text = "التحويلات المفضلة";
            lblTitle.Font = new Font("Tahoma", 15, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(35, 65, 90);
            lblTitle.TextAlign = ContentAlignment.MiddleRight;
            lblTitle.Location = new Point(0, 0);
            lblTitle.Size = new Size(480, 30);

            layoutPanel.Controls.Add(lblTitle);

            btnUse = new Button();
            btnUse.Text = "استخدام الزوج";
            btnUse.Font = new Font("Tahoma", 9);
            btnUse.BackColor = Color.FromArgb(40, 110, 160);
            btnUse.ForeColor = Color.White;
            btnUse.FlatStyle = FlatStyle.Flat;
            btnUse.FlatAppearance.BorderSize = 0;
            btnUse.Location = new Point(300, 35);
            btnUse.Size = new Size(165, 27);
            btnUse.Click += BtnUse_Click;

            layoutPanel.Controls.Add(btnUse);

            btnDelete = new Button();
            btnDelete.Text = "حذف المحدد";
            btnDelete.Font = new Font("Tahoma", 9);
            btnDelete.BackColor = Color.FromArgb(40, 110, 160);
            btnDelete.ForeColor = Color.White;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.Location = new Point(125, 35);
            btnDelete.Size = new Size(165, 27);
            btnDelete.Click += BtnDelete_Click;

            layoutPanel.Controls.Add(btnDelete);

            dgvFavorites = new DataGridView();
            dgvFavorites.Location = new Point(0, 73);
            dgvFavorites.Size = new Size(480, 122);
            dgvFavorites.BackgroundColor = Color.White;
            dgvFavorites.BorderStyle = BorderStyle.None;

            dgvFavorites.AllowUserToAddRows = false;
            dgvFavorites.AllowUserToDeleteRows = false;
            dgvFavorites.ReadOnly = true;
            dgvFavorites.RowHeadersVisible = false;
            dgvFavorites.MultiSelect = false;

            dgvFavorites.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvFavorites.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvFavorites.RightToLeft = RightToLeft.Yes;
            dgvFavorites.EnableHeadersVisualStyles = false;

            dgvFavorites.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(35, 65, 95);

            dgvFavorites.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvFavorites.ColumnHeadersDefaultCellStyle.Font =
                new Font("Tahoma", 9, FontStyle.Bold);

            dgvFavorites.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvFavorites.ColumnHeadersHeight = 25;

            dgvFavorites.DefaultCellStyle.Font =
                new Font("Tahoma", 9);

            dgvFavorites.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvFavorites.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(235, 242, 248);

            dgvFavorites.RowTemplate.Height = 28;

            dgvFavorites.Columns.Add("From", "من عملة");
            dgvFavorites.Columns.Add("To", "إلى عملة");

            dgvFavorites.CellDoubleClick +=
                DgvFavorites_CellDoubleClick;

            layoutPanel.Controls.Add(dgvFavorites);

            Label lblInstruction = new Label();
            lblInstruction.Text =
                "انقر نقراً مزدوجاً على الصف لاستخدام الزوج";

            lblInstruction.Font = new Font("Tahoma", 9);
            lblInstruction.ForeColor = Color.FromArgb(65, 75, 90);
            lblInstruction.TextAlign = ContentAlignment.MiddleCenter;
            lblInstruction.Location = new Point(0, 202);
            lblInstruction.Size = new Size(480, 25);

            layoutPanel.Controls.Add(lblInstruction);

            this.SizeChanged += (s, e) => CenterLayout();

            CenterLayout();
        }

        private void CenterLayout()
        {
            layoutPanel.Location = new Point(
                Math.Max(0,
                    (this.ClientSize.Width - layoutPanel.Width) / 2),

                Math.Max(0,
                    (this.ClientSize.Height - layoutPanel.Height) / 2)
            );
        }

        private void RefreshFavorites()
        {
            dgvFavorites.Rows.Clear();

            foreach (Tuple<string, string> pair
                in CurrencyConverter.Form2.Favorites)
            {
                dgvFavorites.Rows.Add(
                    pair.Item1,
                    pair.Item2
                );
            }

            if (dgvFavorites.Rows.Count > 0)
            {
                dgvFavorites.Rows[0].Selected = true;
                dgvFavorites.CurrentCell =
                    dgvFavorites.Rows[0].Cells[0];
            }
        }

        private bool TryGetSelectedPair(
            out string from, out string to)
        {
            from = "";
            to = "";

            if (dgvFavorites.CurrentRow == null ||
                dgvFavorites.CurrentRow.Index < 0)
                return false;

            from = Convert.ToString(
                dgvFavorites.CurrentRow.Cells[0].Value) ?? "";

            to = Convert.ToString(
                dgvFavorites.CurrentRow.Cells[1].Value) ?? "";

            return !string.IsNullOrWhiteSpace(from) &&
                   !string.IsNullOrWhiteSpace(to);
        }

        private void BtnUse_Click(object? sender, EventArgs e)
        {
            UseSelectedPair();
        }

        private void UseSelectedPair()
        {
            if (!TryGetSelectedPair(
                out string from, out string to))
                return;

            usePairAction(from, to);
        }

        private void DgvFavorites_CellDoubleClick(
            object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            UseSelectedPair();
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (!TryGetSelectedPair(
                out string from, out string to))
                return;

            CurrencyConverter.Form2.Favorites.Remove(
                Tuple.Create(from, to)
            );

            RefreshFavorites();
        }
    }
}

using System.Drawing;
using System.Windows.Forms;

namespace QLCuaHangSuaVinamilk.GUI
{
    public static class UiTheme
    {
        public static readonly Color PrimaryBlue = Color.FromArgb(0, 51, 153);
        public static readonly Color AccentBlue = Color.FromArgb(0, 82, 204);
        public static readonly Color LightBg = Color.FromArgb(244, 246, 249);
        public static readonly Color CardWhite = Color.White;
        public static readonly Color SuccessGreen = Color.FromArgb(25, 135, 84);
        public static readonly Color DangerRed = Color.FromArgb(220, 53, 69);
        public static readonly Color WarningAmber = Color.FromArgb(255, 193, 7);
        public static readonly Color TextDark = Color.FromArgb(33, 37, 41);
        public static readonly Color TextMuted = Color.FromArgb(108, 117, 125);

        public static Font FontTitle => new Font("Segoe UI", 15F, FontStyle.Bold);
        public static Font FontSubTitle => new Font("Segoe UI", 11F, FontStyle.Bold);
        public static Font FontBody => new Font("Segoe UI", 9.5F, FontStyle.Regular);
        public static Font FontBold => new Font("Segoe UI", 9.5F, FontStyle.Bold);

        public static Button CreateButton(string text, Color backColor, Color foreColor, int width = 135, int height = 36)
        {
            var btn = new Button
            {
                Text = text,
                BackColor = backColor,
                ForeColor = foreColor,
                FlatStyle = FlatStyle.Flat,
                Font = FontBold,
                Width = width,
                Height = height,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        public static void StyleGrid(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = PrimaryBlue;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = FontBold;
            dgv.ColumnHeadersHeight = 36;
            dgv.DefaultCellStyle.Font = FontBody;
            dgv.DefaultCellStyle.ForeColor = TextDark;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(225, 236, 255);
            dgv.DefaultCellStyle.SelectionForeColor = PrimaryBlue;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 253);
            dgv.RowTemplate.Height = 32;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        public static Panel CreateKpiCard(string title, out Label lblValue, Color accentColor)
        {
            var card = new Panel
            {
                BackColor = CardWhite,
                Padding = new Padding(14, 12, 14, 12),
                Margin = new Padding(8)
            };
            var bar = new Panel { Dock = DockStyle.Left, Width = 5, BackColor = accentColor };
            var lblTitle = new Label
            {
                Text = title,
                Dock = DockStyle.Top,
                Height = 24,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                ForeColor = TextMuted,
                Padding = new Padding(10, 0, 0, 0)
            };
            lblValue = new Label
            {
                Text = "0",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 17F, FontStyle.Bold),
                ForeColor = accentColor,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0)
            };
            card.Controls.Add(lblValue);
            card.Controls.Add(lblTitle);
            card.Controls.Add(bar);
            return card;
        }
    }
}

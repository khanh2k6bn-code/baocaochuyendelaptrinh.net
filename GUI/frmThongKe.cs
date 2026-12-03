using System.Drawing;
using System.Windows.Forms;
using QLCuaHangSuaVinamilk.BUS;
using QLCuaHangSuaVinamilk.DTO;

namespace QLCuaHangSuaVinamilk.GUI
{
    public class frmThongKe : Form
    {
        private readonly ThongKeBUS _tkBus = new ThongKeBUS();

        private DateTimePicker _dtTu = null!;
        private DateTimePicker _dtDen = null!;
        private Label _lblTongDT = null!;
        private Panel _pnlChart = null!;
        private DataGridView _dgvTopSP = null!;
        private DataGridView _dgvCanDate = null!;

        private List<DoanhThuNhomDTO> _chartData = new List<DoanhThuNhomDTO>();
        private List<LoHangDTO> _canDateData = new List<LoHangDTO>();

        public frmThongKe()
        {
            InitializeUi();
            LoadReport();
        }

        private void InitializeUi()
        {
            BackColor = UiTheme.LightBg;

            var pnlFilter = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Color.White, Padding = new Padding(12) };
            pnlFilter.Controls.Add(new Label { Text = "Từ ngày:", Location = new Point(12, 18), AutoSize = true, Font = UiTheme.FontBold });
            _dtTu = new DateTimePicker { Location = new Point(80, 14), Width = 135, Format = DateTimePickerFormat.Short, Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1) };
            pnlFilter.Controls.Add(_dtTu);

            pnlFilter.Controls.Add(new Label { Text = "Đến ngày:", Location = new Point(232, 18), AutoSize = true, Font = UiTheme.FontBold });
            _dtDen = new DateTimePicker { Location = new Point(308, 14), Width = 135, Format = DateTimePickerFormat.Short, Value = DateTime.Today };
            pnlFilter.Controls.Add(_dtDen);

            var btnXem = UiTheme.CreateButton("Xem báo cáo", UiTheme.AccentBlue, Color.White, 125, 30);
            btnXem.Location = new Point(460, 12);
            btnXem.Click += (_, _) => LoadReport();
            pnlFilter.Controls.Add(btnXem);

            _lblTongDT = new Label
            {
                Text = "Doanh thu kỳ chọn: 0 VNĐ",
                Dock = DockStyle.Right,
                AutoSize = true,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = UiTheme.PrimaryBlue,
                TextAlign = ContentAlignment.MiddleRight
            };
            pnlFilter.Controls.Add(_lblTongDT);

            var pnlMid = new TableLayoutPanel { Dock = DockStyle.Top, Height = 265, ColumnCount = 2, RowCount = 1, Padding = new Padding(0, 10, 0, 10) };
            pnlMid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            pnlMid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));

            var pnlChartWrap = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(12), Margin = new Padding(0, 0, 10, 0) };
            pnlChartWrap.Controls.Add(new Label { Text = "Biểu đồ doanh thu theo nhóm sản phẩm sữa (VNĐ)", Dock = DockStyle.Top, Height = 26, Font = UiTheme.FontSubTitle });
            _pnlChart = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            _pnlChart.Paint += PnlChart_Paint;
            pnlChartWrap.Controls.Add(_pnlChart);

            var pnlTopWrap = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(12) };
            pnlTopWrap.Controls.Add(new Label { Text = "Top sản phẩm sữa bán chạy", Dock = DockStyle.Top, Height = 26, Font = UiTheme.FontSubTitle });
            _dgvTopSP = new DataGridView { Dock = DockStyle.Fill };
            UiTheme.StyleGrid(_dgvTopSP);
            pnlTopWrap.Controls.Add(_dgvTopSP);

            pnlMid.Controls.Add(pnlChartWrap, 0, 0);
            pnlMid.Controls.Add(pnlTopWrap, 1, 0);

            var pnlWarn = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(12) };
            var lblWarn = new Label
            {
                Text = "  CẢNH BÁO LÔ HÀNG SẮP HẾT HẠN SỬ DỤNG (<= 30 NGÀY)   |   Đỏ: <= 10 ngày • Vàng: 11–30 ngày",
                Dock = DockStyle.Top,
                Height = 32,
                BackColor = UiTheme.DangerRed,
                ForeColor = Color.White,
                Font = UiTheme.FontBold,
                TextAlign = ContentAlignment.MiddleLeft
            };
            _dgvCanDate = new DataGridView { Dock = DockStyle.Fill };
            UiTheme.StyleGrid(_dgvCanDate);
            _dgvCanDate.RowPrePaint += DgvCanDate_RowPrePaint;

            pnlWarn.Controls.Add(_dgvCanDate);
            pnlWarn.Controls.Add(lblWarn);

            Controls.Add(pnlWarn);
            Controls.Add(pnlMid);
            Controls.Add(pnlFilter);
        }

        private void LoadReport()
        {
            var (tongDt, soHd) = _tkBus.GetSummary(_dtTu.Value, _dtDen.Value);
            _lblTongDT.Text = $"Tổng doanh thu: {tongDt:N0} VNĐ ({soHd} HĐ)";

            _chartData = _tkBus.GetDoanhThuTheoNhom(_dtTu.Value, _dtDen.Value);
            _pnlChart.Invalidate();

            _dgvTopSP.DataSource = _tkBus.GetTopSanPham(_dtTu.Value, _dtDen.Value, 5).Select(x => new
            {
                x.MaSP,
                x.TenSP,
                SLBan = x.SoLuongBan,
                DoanhThu = $"{x.DoanhThu:N0} đ"
            }).ToList();

            _canDateData = _tkBus.GetLoCanHan(30);
            _dgvCanDate.DataSource = _canDateData.Select(x => new
            {
                x.MaLo,
                x.TenSP,
                x.SoLoNSX,
                HanSuDung = x.HanSuDung.ToString("dd/MM/yyyy"),
                ConLai = $"{x.SoNgayConLai} ngày",
                TonKho = x.SoLuongTon,
                MucDo = x.SoNgayConLai <= 10 ? "NGUY HIỂM" : "Cảnh báo sớm"
            }).ToList();
        }

        private void DgvCanDate_RowPrePaint(object? sender, DataGridViewRowPrePaintEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _canDateData.Count) return;
            int days = _canDateData[e.RowIndex].SoNgayConLai;
            var row = _dgvCanDate.Rows[e.RowIndex];
            if (days <= 10)
            {
                row.DefaultCellStyle.BackColor = Color.FromArgb(248, 215, 218);
                row.DefaultCellStyle.ForeColor = Color.FromArgb(132, 32, 41);
                row.DefaultCellStyle.Font = UiTheme.FontBold;
            }
            else
            {
                row.DefaultCellStyle.BackColor = Color.FromArgb(255, 243, 205);
                row.DefaultCellStyle.ForeColor = Color.FromArgb(102, 77, 3);
            }
        }

        private void PnlChart_Paint(object? sender, PaintEventArgs e)
        {
            if (_chartData.Count == 0) return;
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int left = 24, right = _pnlChart.Width - 20, top = 24, bottom = _pnlChart.Height - 44;
            if (bottom <= top + 20) return;

            decimal maxVal = Math.Max(1m, _chartData.Max(x => x.DoanhThu));
            g.DrawLine(Pens.LightGray, left, bottom, right, bottom);

            int count = _chartData.Count;
            int slotW = Math.Max(60, (right - left) / count);
            int barW = Math.Min(54, slotW - 24);

            using var barBrush = new SolidBrush(UiTheme.AccentBlue);
            using var valFont = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            using var lblFont = new Font("Segoe UI", 8F);

            for (int i = 0; i < count; i++)
            {
                var item = _chartData[i];
                int bh = (int)((double)(item.DoanhThu / maxVal) * (bottom - top - 16));
                int bx = left + i * slotW + (slotW - barW) / 2;
                int by = bottom - bh;

                g.FillRectangle(barBrush, bx, by, barW, Math.Max(2, bh));

                string valTxt = item.DoanhThu >= 1000000 ? $"{item.DoanhThu / 1000000m:0.##}tr" : $"{item.DoanhThu / 1000m:0}k";
                g.DrawString(valTxt, valFont, Brushes.DarkBlue, bx, Math.Max(2, by - 16));

                string shortName = item.TenLoai.Length > 14 ? item.TenLoai[..14] + "…" : item.TenLoai;
                g.DrawString(shortName, lblFont, Brushes.DimGray, bx - 6, bottom + 6);
            }
        }
    }
}

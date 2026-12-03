using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using QLCuaHangSuaVinamilk.BUS;
using QLCuaHangSuaVinamilk.DTO;

namespace QLCuaHangSuaVinamilk.GUI
{
    public class frmBanHang : Form
    {
        private readonly SanPhamBUS _spBus = new SanPhamBUS();
        private readonly BanHangBUS _banBus = new BanHangBUS();
        private readonly KhachHangBUS _khBus = new KhachHangBUS();

        private TextBox _txtSearch = null!;
        private DataGridView _dgvSanPham = null!;
        private NumericUpDown _numSoLuong = null!;
        private DataGridView _dgvGioHang = null!;
        private TextBox _txtSDT = null!;
        private Label _lblKhachHang = null!;
        private NumericUpDown _numDiemDung = null!;
        private Label _lblTamTinh = null!;
        private Label _lblGiamGia = null!;
        private Label _lblTongThanhToan = null!;

        private List<SanPhamDTO> _dsSanPham = new List<SanPhamDTO>();
        private readonly List<GioHangItemDTO> _gioHang = new List<GioHangItemDTO>();
        private KhachHangDTO? _khachHangChon;

        private HoaDonDTO? _lastHoaDon;
        private List<ChiTietHoaDonDTO> _lastChiTiets = new List<ChiTietHoaDonDTO>();

        public frmBanHang()
        {
            InitializeUi();
            LoadSanPham();
        }

        private void InitializeUi()
        {
            BackColor = UiTheme.LightBg;

            var split = new SplitContainer { Dock = DockStyle.Fill, SplitterDistance = 580 };

            // Trái: Danh mục sản phẩm sẵn bán kèm hạn dùng FEFO
            var pnlLeft = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(12) };
            var pnlFind = new Panel { Dock = DockStyle.Top, Height = 44 };
            _txtSearch = new TextBox { PlaceholderText = "Tìm mã / tên sữa Vinamilk...", Width = 260, Location = new Point(0, 6), Font = UiTheme.FontBody };
            var btnTim = UiTheme.CreateButton("Tìm", UiTheme.AccentBlue, Color.White, 75, 29);
            btnTim.Location = new Point(268, 5);
            btnTim.Click += (_, _) => LoadSanPham();

            pnlFind.Controls.Add(new Label { Text = "SL:", Location = new Point(356, 9), AutoSize = true, Font = UiTheme.FontBold });
            _numSoLuong = new NumericUpDown { Location = new Point(386, 6), Width = 64, Minimum = 1, Maximum = 500, Value = 1, Font = UiTheme.FontBody };
            var btnThemGio = UiTheme.CreateButton("+ Thêm giỏ", UiTheme.SuccessGreen, Color.White, 105, 29);
            btnThemGio.Location = new Point(458, 5);
            btnThemGio.Click += BtnThemGio_Click;

            pnlFind.Controls.AddRange(new Control[] { _txtSearch, btnTim, _numSoLuong, btnThemGio });

            _dgvSanPham = new DataGridView { Dock = DockStyle.Fill };
            UiTheme.StyleGrid(_dgvSanPham);
            _dgvSanPham.CellDoubleClick += (_, _) => BtnThemGio_Click(null, EventArgs.Empty);

            pnlLeft.Controls.Add(_dgvSanPham);
            pnlLeft.Controls.Add(pnlFind);

            // Phải: Giỏ hàng, tích điểm & thanh toán
            var pnlRight = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(14) };
            var lblCart = new Label { Text = "Giỏ hàng & Thanh toán (Xuất kho tự động FEFO)", Dock = DockStyle.Top, Height = 30, Font = UiTheme.FontSubTitle, ForeColor = UiTheme.PrimaryBlue };

            var pnlCheckout = new Panel { Dock = DockStyle.Bottom, Height = 250, Padding = new Padding(0, 10, 0, 0) };

            pnlCheckout.Controls.Add(new Label { Text = "SĐT Khách thành viên:", Location = new Point(0, 10), AutoSize = true, Font = UiTheme.FontBold });
            _txtSDT = new TextBox { Location = new Point(155, 7), Width = 165, Font = UiTheme.FontBody, PlaceholderText = "VD: 0912345678" };
            var btnTraCuu = UiTheme.CreateButton("Tra cứu", UiTheme.AccentBlue, Color.White, 86, 28);
            btnTraCuu.Location = new Point(328, 6);
            btnTraCuu.Click += BtnTraCuu_Click;

            _lblKhachHang = new Label { Text = "Khách lẻ (chưa gắn thành viên)", Location = new Point(0, 38), AutoSize = true, Font = UiTheme.FontBold, ForeColor = UiTheme.TextMuted };

            pnlCheckout.Controls.Add(new Label { Text = "Dùng điểm (1đ = 1.000đ):", Location = new Point(0, 68), AutoSize = true, Font = UiTheme.FontBold });
            _numDiemDung = new NumericUpDown { Location = new Point(175, 65), Width = 100, Minimum = 0, Maximum = 100000, Font = UiTheme.FontBody };
            _numDiemDung.ValueChanged += (_, _) => UpdateTotals();

            _lblTamTinh = new Label { Text = "Tạm tính: 0 đ", Location = new Point(0, 104), AutoSize = true, Font = UiTheme.FontBody };
            _lblGiamGia = new Label { Text = "Giảm giá đổi điểm: 0 đ", Location = new Point(0, 128), AutoSize = true, Font = UiTheme.FontBody, ForeColor = UiTheme.SuccessGreen };
            _lblTongThanhToan = new Label { Text = "TỔNG THANH TOÁN: 0 đ", Location = new Point(0, 154), AutoSize = true, Font = new Font("Segoe UI", 13F, FontStyle.Bold), ForeColor = UiTheme.PrimaryBlue };

            var btnXoaDong = UiTheme.CreateButton("Xóa giỏ", Color.FromArgb(226, 230, 234), UiTheme.TextDark, 105, 42);
            btnXoaDong.Location = new Point(0, 196);
            btnXoaDong.Click += (_, _) => { _gioHang.Clear(); RefreshGioHang(); };

            var btnThanhToan = UiTheme.CreateButton("THANH TOÁN & IN HÓA ĐƠN", UiTheme.AccentBlue, Color.White, 290, 42);
            btnThanhToan.Location = new Point(116, 196);
            btnThanhToan.Click += BtnThanhToan_Click;

            pnlCheckout.Controls.AddRange(new Control[]
            {
                _txtSDT, btnTraCuu, _lblKhachHang, _numDiemDung,
                _lblTamTinh, _lblGiamGia, _lblTongThanhToan, btnXoaDong, btnThanhToan
            });

            _dgvGioHang = new DataGridView { Dock = DockStyle.Fill };
            UiTheme.StyleGrid(_dgvGioHang);

            pnlRight.Controls.Add(_dgvGioHang);
            pnlRight.Controls.Add(lblCart);
            pnlRight.Controls.Add(pnlCheckout);

            split.Panel1.Controls.Add(pnlLeft);
            split.Panel2.Controls.Add(pnlRight);
            Controls.Add(split);
        }

        private void LoadSanPham()
        {
            _dsSanPham = _spBus.GetAll(_txtSearch.Text, onlyActive: true);
            _dgvSanPham.DataSource = _dsSanPham.Select(x => new
            {
                x.MaSP,
                x.TenSP,
                GiaBan = $"{x.GiaBan:N0} đ",
                TonKho = x.TongTonKho,
                HSD_FEFO = x.HanSuDungGanNhat.HasValue ? x.HanSuDungGanNhat.Value.ToString("dd/MM/yyyy") : "Hết hàng"
            }).ToList();
        }

        private void BtnThemGio_Click(object? sender, EventArgs e)
        {
            if (_dgvSanPham.CurrentRow == null || _dgvSanPham.CurrentRow.Index >= _dsSanPham.Count) return;
            var sp = _dsSanPham[_dgvSanPham.CurrentRow.Index];
            int sl = (int)_numSoLuong.Value;

            var existing = _gioHang.FirstOrDefault(x => x.MaSP == sp.MaSP);
            if (existing != null) existing.SoLuong += sl;
            else
            {
                _gioHang.Add(new GioHangItemDTO
                {
                    MaSP = sp.MaSP,
                    TenSP = sp.TenSP,
                    DonViTinh = sp.DonViTinh,
                    SoLuong = sl,
                    DonGiaBan = sp.GiaBan
                });
            }
            RefreshGioHang();
        }

        private void RefreshGioHang()
        {
            _dgvGioHang.DataSource = null;
            _dgvGioHang.DataSource = _gioHang.Select(x => new
            {
                x.MaSP,
                x.TenSP,
                SL = x.SoLuong,
                DonGia = $"{x.DonGiaBan:N0} đ",
                ThanhTien = $"{x.ThanhTien:N0} đ"
            }).ToList();
            UpdateTotals();
        }

        private void UpdateTotals()
        {
            decimal tamTinh = _gioHang.Sum(x => x.ThanhTien);
            decimal giam = Math.Min(_numDiemDung.Value * BanHangBUS.GiaTriMotDiem, tamTinh);
            decimal tong = tamTinh - giam;

            _lblTamTinh.Text = $"Tạm tính: {tamTinh:N0} đ";
            _lblGiamGia.Text = $"Giảm giá đổi điểm: -{giam:N0} đ";
            _lblTongThanhToan.Text = $"TỔNG THANH TOÁN: {tong:N0} đ";
        }

        private void BtnTraCuu_Click(object? sender, EventArgs e)
        {
            _khachHangChon = _khBus.TimTheoSDT(_txtSDT.Text);
            if (_khachHangChon == null)
            {
                _lblKhachHang.Text = "Không tìm thấy thành viên theo SĐT này!";
                _lblKhachHang.ForeColor = UiTheme.DangerRed;
                _numDiemDung.Maximum = 0;
                _numDiemDung.Value = 0;
            }
            else
            {
                _lblKhachHang.Text = $"Thành viên: {_khachHangChon.HoTen} — Điểm hiện có: {_khachHangChon.DiemTichLuy}";
                _lblKhachHang.ForeColor = UiTheme.SuccessGreen;
                _numDiemDung.Maximum = _khachHangChon.DiemTichLuy;
            }
            UpdateTotals();
        }

        private void BtnThanhToan_Click(object? sender, EventArgs e)
        {
            try
            {
                var u = SessionManager.CurrentUser;
                var (ok, msg, hd, cts) = _banBus.ThanhToanFEFO(
                    u?.MaNV ?? "NV002",
                    u?.HoTenNV ?? "Thu ngân",
                    _khachHangChon?.DienThoai,
                    (int)_numDiemDung.Value,
                    _gioHang);

                MessageBox.Show(msg, ok ? "Thanh toán thành công" : "Không thể thanh toán",
                    MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

                if (ok && hd != null)
                {
                    _lastHoaDon = hd;
                    _lastChiTiets = cts;
                    _gioHang.Clear();
                    _khachHangChon = null;
                    _txtSDT.Clear();
                    _numDiemDung.Value = 0;
                    _lblKhachHang.Text = "Khách lẻ (chưa gắn thành viên)";
                    _lblKhachHang.ForeColor = UiTheme.TextMuted;
                    RefreshGioHang();
                    LoadSanPham();

                    if (MessageBox.Show("Bạn có muốn xem trước & in hóa đơn vừa lập không?", "In hóa đơn",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        PreviewInvoice();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lập hóa đơn: " + ex.Message, "Lỗi giao dịch", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PreviewInvoice()
        {
            if (_lastHoaDon == null) return;
            var doc = new PrintDocument();
            doc.PrintPage += PrintInvoicePage;
            using var preview = new PrintPreviewDialog { Document = doc, Width = 800, Height = 600 };
            preview.ShowDialog(this);
        }

        private void PrintInvoicePage(object? sender, PrintPageEventArgs e)
        {
            if (_lastHoaDon == null || e.Graphics == null) return;
            Graphics g = e.Graphics;
            float y = 30;
            g.DrawString("CỬA HÀNG SỮA VINAMILK — GIẤC MƠ SỮA VIỆT", new Font("Segoe UI", 14, FontStyle.Bold), Brushes.DarkBlue, 40, y);
            y += 28;
            g.DrawString($"HÓA ĐƠN BÁN HÀNG: {_lastHoaDon.MaHD}", new Font("Segoe UI", 11, FontStyle.Bold), Brushes.Black, 40, y);
            y += 22;
            g.DrawString($"Ngày lập: {_lastHoaDon.NgayLap:dd/MM/yyyy HH:mm}   |   Thu ngân: {_lastHoaDon.TenNV}", UiTheme.FontBody, Brushes.Black, 40, y);
            y += 20;
            g.DrawString($"Khách hàng: {_lastHoaDon.TenKH}", UiTheme.FontBody, Brushes.Black, 40, y);
            y += 28;
            g.DrawLine(Pens.Gray, 40, y, 740, y);
            y += 10;

            g.DrawString("Sản phẩm", UiTheme.FontBold, Brushes.Black, 40, y);
            g.DrawString("Lô NSX / HSD", UiTheme.FontBold, Brushes.Black, 310, y);
            g.DrawString("SL", UiTheme.FontBold, Brushes.Black, 470, y);
            g.DrawString("Đơn giá", UiTheme.FontBold, Brushes.Black, 530, y);
            g.DrawString("Thành tiền", UiTheme.FontBold, Brushes.Black, 640, y);
            y += 24;

            foreach (var ct in _lastChiTiets)
            {
                g.DrawString(ct.TenSP, UiTheme.FontBody, Brushes.Black, 40, y);
                g.DrawString($"{ct.SoLoNSX} ({ct.HanSuDung:dd/MM/yy})", UiTheme.FontBody, Brushes.Black, 310, y);
                g.DrawString(ct.SoLuong.ToString(), UiTheme.FontBody, Brushes.Black, 470, y);
                g.DrawString($"{ct.DonGiaBan:N0}", UiTheme.FontBody, Brushes.Black, 530, y);
                g.DrawString($"{ct.ThanhTien:N0} đ", UiTheme.FontBody, Brushes.Black, 640, y);
                y += 22;
            }

            y += 12;
            g.DrawLine(Pens.Gray, 40, y, 740, y);
            y += 14;
            g.DrawString($"Giảm giá: {_lastHoaDon.GiamGia:N0} đ", UiTheme.FontBody, Brushes.Black, 520, y);
            y += 22;
            g.DrawString($"TỔNG THANH TOÁN: {_lastHoaDon.TongTien:N0} đ", new Font("Segoe UI", 12, FontStyle.Bold), Brushes.DarkBlue, 480, y);
        }
    }
}

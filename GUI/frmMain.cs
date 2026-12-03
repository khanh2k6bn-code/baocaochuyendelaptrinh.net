using System.Drawing;
using System.Windows.Forms;
using QLCuaHangSuaVinamilk.BUS;

namespace QLCuaHangSuaVinamilk.GUI
{
    public class frmMain : Form
    {
        private readonly ThongKeBUS _thongKeBus = new ThongKeBUS();
        private readonly BanHangBUS _banHangBus = new BanHangBUS();

        private Panel _pnlSidebar = null!;
        private Panel _pnlContent = null!;
        private Label _lblPageTitle = null!;
        private Label _lblUserInfo = null!;
        private Form? _activeChild;

        private Button _btnDashboard = null!;
        private Button _btnSanPham = null!;
        private Button _btnNhapKho = null!;
        private Button _btnBanHang = null!;
        private Button _btnKhachHang = null!;
        private Button _btnNhanVien = null!;
        private Button _btnThongKe = null!;
        private Button _btnDoiMatKhau = null!;
        private Button _btnDangXuat = null!;

        public bool IsLogoutRequested { get; private set; }

        public frmMain()
        {
            InitializeUi();
            ApplyRolePermissions();
            ShowDashboard();
        }

        private void InitializeUi()
        {
            Text = "Phần mềm Quản lý Cửa hàng Sữa Vinamilk — Giấc Mơ Sữa Việt";
            Size = new Size(1340, 790);
            MinimumSize = new Size(1120, 680);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = UiTheme.LightBg;
            KeyPreview = true;
            KeyDown += FrmMain_KeyDown;

            // Thanh điều hướng bên trái
            _pnlSidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 245,
                BackColor = UiTheme.PrimaryBlue,
                Padding = new Padding(0, 14, 0, 14)
            };

            var lblLogo = new Label
            {
                Text = "VINAMILK",
                Dock = DockStyle.Top,
                Height = 42,
                Font = new Font("Segoe UI", 19F, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter
            };
            var lblSub = new Label
            {
                Text = "Giấc Mơ Sữa Việt",
                Dock = DockStyle.Top,
                Height = 26,
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(199, 219, 255),
                TextAlign = ContentAlignment.TopCenter
            };

            _btnDashboard = CreateNavButton("  Tổng quan (Dashboard)", (_, _) => ShowDashboard());
            _btnBanHang = CreateNavButton("  Bán hàng POS [F2]", (_, _) => OpenChild(new frmBanHang(), "Bán hàng & Lập hóa đơn (Xuất kho FEFO)"));
            _btnNhapKho = CreateNavButton("  Nhập kho & Lô HSD [F3]", (_, _) => OpenChild(new frmNhapKho(), "Quản lý nhập kho & Khai báo lô hạn sử dụng"));
            _btnSanPham = CreateNavButton("  Sản phẩm sữa [F4]", (_, _) => OpenChild(new frmSanPham(), "Quản lý danh mục sản phẩm sữa Vinamilk"));
            _btnThongKe = CreateNavButton("  Thống kê & Cận date [F5]", (_, _) => OpenChild(new frmThongKe(), "Thống kê doanh thu & Cảnh báo lô cận hạn"));
            _btnKhachHang = CreateNavButton("  Khách hàng thành viên", (_, _) => OpenChild(new frmKhachHang(), "Quản lý khách hàng & Điểm tích lũy"));
            _btnNhanVien = CreateNavButton("  Nhân viên & Tài khoản", (_, _) => OpenChild(new frmNhanVien(), "Quản lý nhân sự & Phân quyền tài khoản"));
            _btnDoiMatKhau = CreateNavButton("  Đổi mật khẩu", (_, _) => { using var f = new frmDoiMatKhau(); f.ShowDialog(this); });
            _btnDangXuat = CreateNavButton("  Đăng xuất", (_, _) => { IsLogoutRequested = true; Close(); });
            _btnDangXuat.ForeColor = Color.FromArgb(255, 212, 59);

            // Add theo thứ tự ngược vì Dock = Top
            _pnlSidebar.Controls.AddRange(new Control[]
            {
                _btnDangXuat, _btnDoiMatKhau, _btnNhanVien, _btnKhachHang,
                _btnThongKe, _btnSanPham, _btnNhapKho, _btnBanHang, _btnDashboard,
                lblSub, lblLogo
            });

            // Header trên cùng
            var pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 58,
                BackColor = Color.White,
                Padding = new Padding(20, 10, 20, 10)
            };

            _lblPageTitle = new Label
            {
                Text = "Trang chủ tổng quan (Dashboard)",
                Dock = DockStyle.Left,
                AutoSize = true,
                Font = UiTheme.FontTitle,
                ForeColor = UiTheme.PrimaryBlue,
                TextAlign = ContentAlignment.MiddleLeft
            };

            var u = SessionManager.CurrentUser;
            _lblUserInfo = new Label
            {
                Text = u != null ? $"Xin chào, {u.HoTenNV} [{u.Quyen}]" : string.Empty,
                Dock = DockStyle.Right,
                AutoSize = true,
                Font = UiTheme.FontBold,
                ForeColor = UiTheme.TextMuted,
                TextAlign = ContentAlignment.MiddleRight
            };

            pnlHeader.Controls.Add(_lblUserInfo);
            pnlHeader.Controls.Add(_lblPageTitle);

            // Vùng nội dung chính
            _pnlContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UiTheme.LightBg,
                Padding = new Padding(18)
            };

            Controls.Add(_pnlContent);
            Controls.Add(pnlHeader);
            Controls.Add(_pnlSidebar);
        }

        private static Button CreateNavButton(string text, EventHandler onClick)
        {
            var btn = new Button
            {
                Text = text,
                Dock = DockStyle.Top,
                Height = 44,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.FromArgb(225, 236, 255),
                BackColor = UiTheme.PrimaryBlue,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 0, 0),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = UiTheme.AccentBlue;
            btn.Click += onClick;
            return btn;
        }

        private void ApplyRolePermissions()
        {
            if (SessionManager.IsBanHang)
            {
                _btnNhanVien.Visible = false;
                _btnNhapKho.Visible = false;
                _btnThongKe.Visible = false;
            }
            else if (SessionManager.IsKho)
            {
                _btnNhanVien.Visible = false;
                _btnBanHang.Visible = false;
                _btnKhachHang.Visible = false;
            }
        }

        private void FrmMain_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F2 && _btnBanHang.Visible)
                OpenChild(new frmBanHang(), "Bán hàng & Lập hóa đơn (Xuất kho FEFO)");
            else if (e.KeyCode == Keys.F3 && _btnNhapKho.Visible)
                OpenChild(new frmNhapKho(), "Quản lý nhập kho & Khai báo lô hạn sử dụng");
            else if (e.KeyCode == Keys.F4 && _btnSanPham.Visible)
                OpenChild(new frmSanPham(), "Quản lý danh mục sản phẩm sữa Vinamilk");
            else if (e.KeyCode == Keys.F5 && _btnThongKe.Visible)
                OpenChild(new frmThongKe(), "Thống kê doanh thu & Cảnh báo lô cận hạn");
        }

        private void OpenChild(Form child, string title)
        {
            _activeChild?.Close();
            _activeChild = child;
            _pnlContent.Controls.Clear();
            _lblPageTitle.Text = title;

            child.TopLevel = false;
            child.FormBorderStyle = FormBorderStyle.None;
            child.Dock = DockStyle.Fill;
            _pnlContent.Controls.Add(child);
            child.Show();
        }

        private void ShowDashboard()
        {
            _activeChild?.Close();
            _activeChild = null;
            _pnlContent.Controls.Clear();
            _lblPageTitle.Text = "Trang chủ tổng quan (Dashboard)";

            var kpi = _thongKeBus.GetDashboardKpi();

            var tblKpi = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 110,
                ColumnCount = 4,
                RowCount = 1
            };
            for (int i = 0; i < 4; i++)
                tblKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));

            var c1 = UiTheme.CreateKpiCard("Doanh thu hôm nay", out var lblDt, UiTheme.AccentBlue);
            var c2 = UiTheme.CreateKpiCard("Số hóa đơn hôm nay", out var lblHd, UiTheme.SuccessGreen);
            var c3 = UiTheme.CreateKpiCard("Sản phẩm đang kinh doanh", out var lblSp, Color.FromArgb(13, 148, 136));
            var c4 = UiTheme.CreateKpiCard("Lô hàng cận hạn (<= 30 ngày)", out var lblCh, UiTheme.DangerRed);

            lblDt.Text = $"{kpi.DoanhThuHomNay:N0} đ";
            lblHd.Text = $"{kpi.SoHoaDonHomNay} hóa đơn";
            lblSp.Text = $"{kpi.TongSanPhamDangBan} mã sữa";
            lblCh.Text = $"{kpi.SoLoCanHan} lô cần xử lý";

            c1.Dock = c2.Dock = c3.Dock = c4.Dock = DockStyle.Fill;
            tblKpi.Controls.Add(c1, 0, 0);
            tblKpi.Controls.Add(c2, 1, 0);
            tblKpi.Controls.Add(c3, 2, 0);
            tblKpi.Controls.Add(c4, 3, 0);

            var pnlQuick = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 56,
                Padding = new Padding(6, 10, 6, 8)
            };
            if (_btnBanHang.Visible)
            {
                var b = UiTheme.CreateButton("+ Bán hàng POS (F2)", UiTheme.AccentBlue, Color.White, 185, 38);
                b.Click += (_, _) => OpenChild(new frmBanHang(), "Bán hàng & Lập hóa đơn (Xuất kho FEFO)");
                pnlQuick.Controls.Add(b);
            }
            if (_btnNhapKho.Visible)
            {
                var b = UiTheme.CreateButton("+ Lập phiếu nhập (F3)", UiTheme.SuccessGreen, Color.White, 185, 38);
                b.Click += (_, _) => OpenChild(new frmNhapKho(), "Quản lý nhập kho & Khai báo lô hạn sử dụng");
                pnlQuick.Controls.Add(b);
            }
            if (_btnSanPham.Visible)
            {
                var b = UiTheme.CreateButton("Quản lý sữa (F4)", UiTheme.PrimaryBlue, Color.White, 160, 38);
                b.Click += (_, _) => OpenChild(new frmSanPham(), "Quản lý danh mục sản phẩm sữa Vinamilk");
                pnlQuick.Controls.Add(b);
            }
            if (_btnThongKe.Visible)
            {
                var b = UiTheme.CreateButton("Cảnh báo cận date (F5)", UiTheme.DangerRed, Color.White, 195, 38);
                b.Click += (_, _) => OpenChild(new frmThongKe(), "Thống kê doanh thu & Cảnh báo lô cận hạn");
                pnlQuick.Controls.Add(b);
            }

            var pnlRecent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(14)
            };
            var lblRecent = new Label
            {
                Text = "Hóa đơn bán hàng mới nhất",
                Dock = DockStyle.Top,
                Height = 32,
                Font = UiTheme.FontSubTitle,
                ForeColor = UiTheme.TextDark
            };
            var dgv = new DataGridView { Dock = DockStyle.Fill };
            UiTheme.StyleGrid(dgv);
            dgv.DataSource = _banHangBus.GetRecentHoaDon(15).Select(x => new
            {
                MaHD = x.MaHD,
                NgayLap = x.NgayLap.ToString("dd/MM/yyyy HH:mm"),
                NhanVien = x.TenNV,
                KhachHang = x.TenKH,
                GiamGia = $"{x.GiamGia:N0} đ",
                TongTien = $"{x.TongTien:N0} đ"
            }).ToList();

            pnlRecent.Controls.Add(dgv);
            pnlRecent.Controls.Add(lblRecent);

            _pnlContent.Controls.Add(pnlRecent);
            _pnlContent.Controls.Add(pnlQuick);
            _pnlContent.Controls.Add(tblKpi);
        }
    }
}

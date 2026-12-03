using System.Drawing;
using System.Windows.Forms;
using QLCuaHangSuaVinamilk.BUS;
using QLCuaHangSuaVinamilk.DTO;

namespace QLCuaHangSuaVinamilk.GUI
{
    public class frmNhanVien : Form
    {
        private readonly NhanVienBUS _nvBus = new NhanVienBUS();
        private readonly TaiKhoanBUS _tkBus = new TaiKhoanBUS();

        private DataGridView _dgvNV = null!;
        private DataGridView _dgvTK = null!;
        private TextBox _txtMaNV = null!;
        private TextBox _txtHoTen = null!;
        private ComboBox _cboChucVu = null!;
        private TextBox _txtSDT = null!;
        private TextBox _txtUser = null!;
        private TextBox _txtPass = null!;
        private ComboBox _cboQuyen = null!;

        public frmNhanVien()
        {
            InitializeUi();
            LoadData();
        }

        private void InitializeUi()
        {
            BackColor = UiTheme.LightBg;

            var split = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 300 };

            // Phần trên: Quản lý nhân viên
            var pnlNV = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(12) };
            var pnlNvBar = new Panel { Dock = DockStyle.Top, Height = 46 };
            _txtMaNV = new TextBox { PlaceholderText = "Mã NV (VD: NV004)", Location = new Point(0, 8), Width = 120 };
            _txtHoTen = new TextBox { PlaceholderText = "Họ và tên nhân viên", Location = new Point(128, 8), Width = 200 };
            _cboChucVu = new ComboBox { Location = new Point(336, 8), Width = 165, DropDownStyle = ComboBoxStyle.DropDownList };
            _cboChucVu.Items.AddRange(new object[] { "Quản lý cửa hàng", "Nhân viên bán hàng", "Nhân viên kho" });
            _cboChucVu.SelectedIndex = 1;
            _txtSDT = new TextBox { PlaceholderText = "Số điện thoại", Location = new Point(510, 8), Width = 135 };
            var btnThemNV = UiTheme.CreateButton("+ Thêm NV", UiTheme.SuccessGreen, Color.White, 110, 29);
            btnThemNV.Location = new Point(656, 6);
            btnThemNV.Click += (_, _) =>
            {
                var (ok, msg) = _nvBus.Them(new NhanVienDTO
                {
                    MaNV = _txtMaNV.Text.Trim().ToUpperInvariant(),
                    HoTen = _txtHoTen.Text.Trim(),
                    ChucVu = _cboChucVu.Text,
                    DienThoai = _txtSDT.Text.Trim(),
                    NgayVaoLam = DateTime.Today,
                    TrangThai = true
                });
                MessageBox.Show(msg, ok ? "Thành công" : "Cảnh báo", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
                if (ok) LoadData();
            };
            pnlNvBar.Controls.AddRange(new Control[] { _txtMaNV, _txtHoTen, _cboChucVu, _txtSDT, btnThemNV });

            _dgvNV = new DataGridView { Dock = DockStyle.Fill };
            UiTheme.StyleGrid(_dgvNV);
            pnlNV.Controls.Add(_dgvNV);
            pnlNV.Controls.Add(pnlNvBar);
            pnlNV.Controls.Add(new Label { Text = "Danh sách nhân viên cửa hàng", Dock = DockStyle.Top, Height = 26, Font = UiTheme.FontSubTitle, ForeColor = UiTheme.PrimaryBlue });

            // Phần dưới: Quản lý tài khoản & phân quyền
            var pnlTK = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(12) };
            var pnlTkBar = new Panel { Dock = DockStyle.Top, Height = 46 };
            _txtUser = new TextBox { PlaceholderText = "Tên đăng nhập", Location = new Point(0, 8), Width = 140 };
            _txtPass = new TextBox { PlaceholderText = "Mật khẩu (>=6 ký tự)", Location = new Point(148, 8), Width = 155, UseSystemPasswordChar = true };
            _cboQuyen = new ComboBox { Location = new Point(312, 8), Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
            _cboQuyen.Items.AddRange(new object[] { "Admin", "BanHang", "Kho" });
            _cboQuyen.SelectedIndex = 1;

            var btnCapTK = UiTheme.CreateButton("Cấp TK cho NV chọn", UiTheme.AccentBlue, Color.White, 165, 29);
            btnCapTK.Location = new Point(442, 6);
            btnCapTK.Click += (_, _) =>
            {
                if (_dgvNV.CurrentRow == null) return;
                string maNV = _dgvNV.CurrentRow.Cells["MaNV"].Value?.ToString() ?? string.Empty;
                var (ok, msg) = _tkBus.TaoTaiKhoan(_txtUser.Text, _txtPass.Text, _cboQuyen.Text, maNV);
                MessageBox.Show(msg, ok ? "Thành công" : "Cảnh báo", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
                if (ok) LoadData();
            };

            var btnKhoa = UiTheme.CreateButton("Khóa / Mở TK", UiTheme.DangerRed, Color.White, 125, 29);
            btnKhoa.Location = new Point(618, 6);
            btnKhoa.Click += (_, _) =>
            {
                if (_dgvTK.CurrentRow == null) return;
                string user = _dgvTK.CurrentRow.Cells["TenDangNhap"].Value?.ToString() ?? string.Empty;
                bool active = _dgvTK.CurrentRow.Cells["TrangThai"].Value?.ToString() == "Hoạt động";
                _tkBus.KhoaHoacMo(user, !active);
                LoadData();
            };
            pnlTkBar.Controls.AddRange(new Control[] { _txtUser, _txtPass, _cboQuyen, btnCapTK, btnKhoa });

            _dgvTK = new DataGridView { Dock = DockStyle.Fill };
            UiTheme.StyleGrid(_dgvTK);
            pnlTK.Controls.Add(_dgvTK);
            pnlTK.Controls.Add(pnlTkBar);
            pnlTK.Controls.Add(new Label { Text = "Tài khoản đăng nhập & Phân quyền (SHA-256)", Dock = DockStyle.Top, Height = 26, Font = UiTheme.FontSubTitle, ForeColor = UiTheme.PrimaryBlue });

            split.Panel1.Controls.Add(pnlNV);
            split.Panel2.Controls.Add(pnlTK);
            Controls.Add(split);
        }

        private void LoadData()
        {
            _dgvNV.DataSource = _nvBus.GetAll();
            _dgvTK.DataSource = _tkBus.GetAll().Select(x => new
            {
                x.TenDangNhap,
                x.Quyen,
                x.MaNV,
                x.HoTenNV,
                TrangThai = x.TrangThai ? "Hoạt động" : "Đang khóa"
            }).ToList();
        }
    }
}

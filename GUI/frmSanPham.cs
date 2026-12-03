using System.Drawing;
using System.Windows.Forms;
using QLCuaHangSuaVinamilk.BUS;
using QLCuaHangSuaVinamilk.DTO;

namespace QLCuaHangSuaVinamilk.GUI
{
    public class frmSanPham : Form
    {
        private readonly SanPhamBUS _spBus = new SanPhamBUS();
        private readonly LoaiSanPhamBUS _loaiBus = new LoaiSanPhamBUS();

        private TextBox _txtSearch = null!;
        private ComboBox _cboFilterLoai = null!;
        private DataGridView _dgv = null!;

        private TextBox _txtMaSP = null!;
        private TextBox _txtTenSP = null!;
        private ComboBox _cboLoai = null!;
        private TextBox _txtDungTich = null!;
        private TextBox _txtDVT = null!;
        private NumericUpDown _numGiaBan = null!;
        private CheckBox _chkTrangThai = null!;

        private List<SanPhamDTO> _currentList = new List<SanPhamDTO>();

        public frmSanPham()
        {
            InitializeUi();
            LoadDropdowns();
            LoadGrid();
        }

        private void InitializeUi()
        {
            BackColor = UiTheme.LightBg;

            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = Color.White, Padding = new Padding(12) };
            _txtSearch = new TextBox { PlaceholderText = "Tìm theo mã hoặc tên sữa...", Width = 260, Location = new Point(12, 15), Font = UiTheme.FontBody };
            _cboFilterLoai = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 220, Location = new Point(284, 15), Font = UiTheme.FontBody };
            var btnTim = UiTheme.CreateButton("Lọc dữ liệu", UiTheme.AccentBlue, Color.White, 110, 30);
            btnTim.Location = new Point(516, 13);
            btnTim.Click += (_, _) => LoadGrid();

            var btnLamMoi = UiTheme.CreateButton("Làm mới", Color.FromArgb(226, 230, 234), UiTheme.TextDark, 96, 30);
            btnLamMoi.Location = new Point(636, 13);
            btnLamMoi.Click += (_, _) => { _txtSearch.Clear(); _cboFilterLoai.SelectedIndex = 0; ClearForm(); LoadGrid(); };

            pnlTop.Controls.AddRange(new Control[] { _txtSearch, _cboFilterLoai, btnTim, btnLamMoi });

            var pnlRight = new Panel { Dock = DockStyle.Right, Width = 330, BackColor = Color.White, Padding = new Padding(16) };
            var lblForm = new Label { Text = "Thông tin sản phẩm sữa", Font = UiTheme.FontSubTitle, ForeColor = UiTheme.PrimaryBlue, Location = new Point(16, 14), AutoSize = true };

            int y = 50;
            pnlRight.Controls.Add(lblForm);
            pnlRight.Controls.Add(MakeLabel("Mã sản phẩm:", 16, y));
            _txtMaSP = new TextBox { Location = new Point(16, y + 22), Width = 290, Font = UiTheme.FontBody };
            pnlRight.Controls.Add(_txtMaSP);

            y += 58;
            pnlRight.Controls.Add(MakeLabel("Tên sản phẩm sữa:", 16, y));
            _txtTenSP = new TextBox { Location = new Point(16, y + 22), Width = 290, Font = UiTheme.FontBody };
            pnlRight.Controls.Add(_txtTenSP);

            y += 58;
            pnlRight.Controls.Add(MakeLabel("Nhóm sản phẩm:", 16, y));
            _cboLoai = new ComboBox { Location = new Point(16, y + 22), Width = 290, DropDownStyle = ComboBoxStyle.DropDownList, Font = UiTheme.FontBody };
            pnlRight.Controls.Add(_cboLoai);

            y += 58;
            pnlRight.Controls.Add(MakeLabel("Dung tích / Khối lượng:", 16, y));
            _txtDungTich = new TextBox { Location = new Point(16, y + 22), Width = 138, Font = UiTheme.FontBody, PlaceholderText = "180ml / 800g" };
            pnlRight.Controls.Add(_txtDungTich);

            pnlRight.Controls.Add(MakeLabel("Đơn vị tính:", 166, y));
            _txtDVT = new TextBox { Location = new Point(166, y + 22), Width = 140, Font = UiTheme.FontBody, PlaceholderText = "Thùng / Lon" };
            pnlRight.Controls.Add(_txtDVT);

            y += 58;
            pnlRight.Controls.Add(MakeLabel("Giá bán niêm yết (VNĐ):", 16, y));
            _numGiaBan = new NumericUpDown
            {
                Location = new Point(16, y + 22),
                Width = 290,
                Minimum = -1000000,
                Maximum = 50000000,
                Increment = 1000,
                ThousandsSeparator = true,
                Font = UiTheme.FontBody
            };
            pnlRight.Controls.Add(_numGiaBan);

            y += 58;
            _chkTrangThai = new CheckBox { Text = "Đang kinh doanh", Checked = true, Location = new Point(16, y), AutoSize = true, Font = UiTheme.FontBody };
            pnlRight.Controls.Add(_chkTrangThai);

            y += 38;
            var btnThem = UiTheme.CreateButton("Thêm mới", UiTheme.SuccessGreen, Color.White, 140, 36);
            btnThem.Location = new Point(16, y);
            btnThem.Click += BtnThem_Click;

            var btnSua = UiTheme.CreateButton("Cập nhật", UiTheme.AccentBlue, Color.White, 140, 36);
            btnSua.Location = new Point(166, y);
            btnSua.Click += BtnSua_Click;

            var btnClear = UiTheme.CreateButton("Nhập lại", Color.FromArgb(226, 230, 234), UiTheme.TextDark, 290, 34);
            btnClear.Location = new Point(16, y + 44);
            btnClear.Click += (_, _) => ClearForm();

            pnlRight.Controls.AddRange(new Control[] { btnThem, btnSua, btnClear });

            var pnlGrid = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 12, 12, 0) };
            _dgv = new DataGridView { Dock = DockStyle.Fill };
            UiTheme.StyleGrid(_dgv);
            _dgv.SelectionChanged += Dgv_SelectionChanged;
            pnlGrid.Controls.Add(_dgv);

            Controls.Add(pnlGrid);
            Controls.Add(pnlRight);
            Controls.Add(pnlTop);
        }

        private static Label MakeLabel(string text, int x, int y) => new Label
        {
            Text = text, Location = new Point(x, y), AutoSize = true, Font = UiTheme.FontBold, ForeColor = UiTheme.TextDark
        };

        private void LoadDropdowns()
        {
            var loais = _loaiBus.GetAll();
            var filterList = new List<LoaiSanPhamDTO> { new LoaiSanPhamDTO { MaLoai = "", TenLoai = "-- Tất cả nhóm sữa --" } };
            filterList.AddRange(loais);

            _cboFilterLoai.DataSource = filterList;
            _cboFilterLoai.DisplayMember = "TenLoai";
            _cboFilterLoai.ValueMember = "MaLoai";

            _cboLoai.DataSource = loais;
            _cboLoai.DisplayMember = "TenLoai";
            _cboLoai.ValueMember = "MaLoai";
        }

        private void LoadGrid()
        {
            string? maLoai = _cboFilterLoai.SelectedValue?.ToString();
            _currentList = _spBus.GetAll(_txtSearch.Text, string.IsNullOrEmpty(maLoai) ? null : maLoai);
            _dgv.DataSource = _currentList.Select(x => new
            {
                x.MaSP,
                x.TenSP,
                NhomSua = x.TenLoai,
                QuyCach = $"{x.DungTich_KL} / {x.DonViTinh}",
                GiaBan = $"{x.GiaBan:N0} đ",
                TonConHan = x.TongTonKho,
                TrangThai = x.TrangThai ? "Đang bán" : "Ngừng bán"
            }).ToList();
        }

        private void Dgv_SelectionChanged(object? sender, EventArgs e)
        {
            if (_dgv.CurrentRow == null || _dgv.CurrentRow.Index >= _currentList.Count) return;
            var sp = _currentList[_dgv.CurrentRow.Index];
            _txtMaSP.Text = sp.MaSP;
            _txtMaSP.ReadOnly = true;
            _txtTenSP.Text = sp.TenSP;
            _cboLoai.SelectedValue = sp.MaLoai;
            _txtDungTich.Text = sp.DungTich_KL;
            _txtDVT.Text = sp.DonViTinh;
            _numGiaBan.Value = sp.GiaBan;
            _chkTrangThai.Checked = sp.TrangThai;
        }

        private void ClearForm()
        {
            _txtMaSP.ReadOnly = false;
            _txtMaSP.Clear();
            _txtTenSP.Clear();
            _txtDungTich.Clear();
            _txtDVT.Clear();
            _numGiaBan.Value = 0;
            _chkTrangThai.Checked = true;
            _txtMaSP.Focus();
        }

        private SanPhamDTO ReadForm() => new SanPhamDTO
        {
            MaSP = _txtMaSP.Text.Trim(),
            TenSP = _txtTenSP.Text.Trim(),
            MaLoai = _cboLoai.SelectedValue?.ToString() ?? string.Empty,
            DungTich_KL = _txtDungTich.Text.Trim(),
            DonViTinh = _txtDVT.Text.Trim(),
            GiaBan = _numGiaBan.Value,
            TrangThai = _chkTrangThai.Checked
        };

        private void BtnThem_Click(object? sender, EventArgs e)
        {
            var (ok, msg) = _spBus.Them(ReadForm());
            MessageBox.Show(msg, ok ? "Thành công" : "Cảnh báo", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            if (ok) { ClearForm(); LoadGrid(); }
        }

        private void BtnSua_Click(object? sender, EventArgs e)
        {
            var (ok, msg) = _spBus.Sua(ReadForm());
            MessageBox.Show(msg, ok ? "Thành công" : "Cảnh báo", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            if (ok) LoadGrid();
        }
    }
}

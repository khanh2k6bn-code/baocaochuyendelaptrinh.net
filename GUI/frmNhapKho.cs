using System.Drawing;
using System.Windows.Forms;
using QLCuaHangSuaVinamilk.BUS;
using QLCuaHangSuaVinamilk.DTO;

namespace QLCuaHangSuaVinamilk.GUI
{
    public class frmNhapKho : Form
    {
        private readonly NhapKhoBUS _nhapBus = new NhapKhoBUS();
        private readonly SanPhamBUS _spBus = new SanPhamBUS();
        private readonly NhaCungCapBUS _nccBus = new NhaCungCapBUS();

        private ComboBox _cboNCC = null!;
        private ComboBox _cboSP = null!;
        private TextBox _txtSoLo = null!;
        private DateTimePicker _dtNSX = null!;
        private DateTimePicker _dtHSD = null!;
        private NumericUpDown _numSL = null!;
        private NumericUpDown _numGiaNhap = null!;
        private Label _lblTongTien = null!;
        private DataGridView _dgvTam = null!;
        private DataGridView _dgvLichSu = null!;

        private readonly List<ChiTietPhieuNhapDTO> _dongNhap = new List<ChiTietPhieuNhapDTO>();

        public frmNhapKho()
        {
            InitializeUi();
            LoadSources();
            LoadLichSu();
        }

        private void InitializeUi()
        {
            BackColor = UiTheme.LightBg;

            var lblBanner = new Label
            {
                Text = "  Chính sách nhập kho Vinamilk: Hạn sử dụng phải lớn hơn Ngày SX và còn tối thiểu 30 ngày tính từ hôm nay.",
                Dock = DockStyle.Top,
                Height = 36,
                BackColor = Color.FromArgb(207, 244, 252),
                ForeColor = Color.FromArgb(5, 81, 96),
                Font = UiTheme.FontBold,
                TextAlign = ContentAlignment.MiddleLeft
            };

            var pnlInput = new Panel { Dock = DockStyle.Top, Height = 155, BackColor = Color.White, Padding = new Padding(14) };

            pnlInput.Controls.Add(new Label { Text = "Nhà cung cấp / Tổng kho:", Location = new Point(14, 12), AutoSize = true, Font = UiTheme.FontBold });
            _cboNCC = new ComboBox { Location = new Point(14, 34), Width = 340, DropDownStyle = ComboBoxStyle.DropDownList, Font = UiTheme.FontBody };
            pnlInput.Controls.Add(_cboNCC);

            pnlInput.Controls.Add(new Label { Text = "Sản phẩm sữa:", Location = new Point(370, 12), AutoSize = true, Font = UiTheme.FontBold });
            _cboSP = new ComboBox { Location = new Point(370, 34), Width = 330, DropDownStyle = ComboBoxStyle.DropDownList, Font = UiTheme.FontBody };
            pnlInput.Controls.Add(_cboSP);

            pnlInput.Controls.Add(new Label { Text = "Số lô NSX:", Location = new Point(716, 12), AutoSize = true, Font = UiTheme.FontBold });
            _txtSoLo = new TextBox { Location = new Point(716, 34), Width = 170, Font = UiTheme.FontBody, Text = "VNM-" + DateTime.Now.ToString("yyMMdd") };
            pnlInput.Controls.Add(_txtSoLo);

            pnlInput.Controls.Add(new Label { Text = "Ngày sản xuất:", Location = new Point(14, 76), AutoSize = true, Font = UiTheme.FontBold });
            _dtNSX = new DateTimePicker { Location = new Point(14, 98), Width = 145, Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddDays(-5) };
            pnlInput.Controls.Add(_dtNSX);

            pnlInput.Controls.Add(new Label { Text = "Hạn sử dụng:", Location = new Point(174, 76), AutoSize = true, Font = UiTheme.FontBold });
            _dtHSD = new DateTimePicker { Location = new Point(174, 98), Width = 145, Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddMonths(6) };
            pnlInput.Controls.Add(_dtHSD);

            pnlInput.Controls.Add(new Label { Text = "Số lượng nhập:", Location = new Point(334, 76), AutoSize = true, Font = UiTheme.FontBold });
            _numSL = new NumericUpDown { Location = new Point(334, 98), Width = 110, Minimum = 1, Maximum = 10000, Value = 50, Font = UiTheme.FontBody };
            pnlInput.Controls.Add(_numSL);

            pnlInput.Controls.Add(new Label { Text = "Đơn giá nhập (VNĐ):", Location = new Point(460, 76), AutoSize = true, Font = UiTheme.FontBold });
            _numGiaNhap = new NumericUpDown { Location = new Point(460, 98), Width = 150, Minimum = 1000, Maximum = 50000000, Increment = 5000, Value = 320000, ThousandsSeparator = true, Font = UiTheme.FontBody };
            pnlInput.Controls.Add(_numGiaNhap);

            var btnAddRow = UiTheme.CreateButton("+ Thêm vào phiếu", UiTheme.AccentBlue, Color.White, 150, 34);
            btnAddRow.Location = new Point(628, 94);
            btnAddRow.Click += BtnAddRow_Click;

            var btnSave = UiTheme.CreateButton("Lưu phiếu nhập kho", UiTheme.SuccessGreen, Color.White, 170, 34);
            btnSave.Location = new Point(790, 94);
            btnSave.Click += BtnSave_Click;

            pnlInput.Controls.AddRange(new Control[] { btnAddRow, btnSave });

            var split = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 230 };

            var pnlTopGrid = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(12) };
            var pnlTopHeader = new Panel { Dock = DockStyle.Top, Height = 30 };
            pnlTopHeader.Controls.Add(new Label { Text = "Danh sách lô hàng trong phiếu nhập hiện tại", Dock = DockStyle.Left, AutoSize = true, Font = UiTheme.FontSubTitle });
            _lblTongTien = new Label { Text = "Tổng tiền nhập: 0 VNĐ", Dock = DockStyle.Right, AutoSize = true, Font = UiTheme.FontSubTitle, ForeColor = UiTheme.PrimaryBlue };
            pnlTopHeader.Controls.Add(_lblTongTien);

            _dgvTam = new DataGridView { Dock = DockStyle.Fill };
            UiTheme.StyleGrid(_dgvTam);
            pnlTopGrid.Controls.Add(_dgvTam);
            pnlTopGrid.Controls.Add(pnlTopHeader);

            var pnlBotGrid = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(12) };
            pnlBotGrid.Controls.Add(new Label { Text = "Lịch sử phiếu nhập kho", Dock = DockStyle.Top, Height = 28, Font = UiTheme.FontSubTitle });
            _dgvLichSu = new DataGridView { Dock = DockStyle.Fill };
            UiTheme.StyleGrid(_dgvLichSu);
            pnlBotGrid.Controls.Add(_dgvLichSu);

            split.Panel1.Controls.Add(pnlTopGrid);
            split.Panel2.Controls.Add(pnlBotGrid);

            Controls.Add(split);
            Controls.Add(pnlInput);
            Controls.Add(lblBanner);
        }

        private void LoadSources()
        {
            _cboNCC.DataSource = _nccBus.GetAll();
            _cboNCC.DisplayMember = "TenNCC";
            _cboNCC.ValueMember = "MaNCC";

            _cboSP.DataSource = _spBus.GetAll(onlyActive: true);
            _cboSP.DisplayMember = "TenSP";
            _cboSP.ValueMember = "MaSP";
        }

        private void RefreshTam()
        {
            _dgvTam.DataSource = null;
            _dgvTam.DataSource = _dongNhap.Select(x => new
            {
                x.MaSP,
                x.TenSP,
                x.SoLoNSX,
                NSX = x.NgaySanXuat.ToString("dd/MM/yyyy"),
                HSD = x.HanSuDung.ToString("dd/MM/yyyy"),
                SL = x.SoLuongNhap,
                DonGia = $"{x.DonGiaNhap:N0} đ",
                ThanhTien = $"{x.ThanhTien:N0} đ"
            }).ToList();
            _lblTongTien.Text = $"Tổng tiền nhập: {_dongNhap.Sum(x => x.ThanhTien):N0} VNĐ";
        }

        private void LoadLichSu()
        {
            _dgvLichSu.DataSource = _nhapBus.GetAllPhieuNhap().Select(x => new
            {
                x.MaPN,
                NgayNhap = x.NgayNhap.ToString("dd/MM/yyyy HH:mm"),
                NhanVien = x.TenNV,
                NhaCungCap = x.TenNCC,
                TongTien = $"{x.TongTienNhap:N0} đ"
            }).ToList();
        }

        private void BtnAddRow_Click(object? sender, EventArgs e)
        {
            if (_cboSP.SelectedItem is not SanPhamDTO sp) return;
            _dongNhap.Add(new ChiTietPhieuNhapDTO
            {
                MaSP = sp.MaSP,
                TenSP = sp.TenSP,
                SoLoNSX = _txtSoLo.Text.Trim(),
                NgaySanXuat = _dtNSX.Value.Date,
                HanSuDung = _dtHSD.Value.Date,
                SoLuongNhap = (int)_numSL.Value,
                DonGiaNhap = _numGiaNhap.Value
            });
            RefreshTam();
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            string maNV = SessionManager.CurrentUser?.MaNV ?? "NV001";
            string maNCC = _cboNCC.SelectedValue?.ToString() ?? string.Empty;
            var (ok, msg, _) = _nhapBus.LapPhieuNhap(maNV, maNCC, _dongNhap);
            MessageBox.Show(msg, ok ? "Nhập kho thành công" : "Vi phạm quy định nhập kho",
                MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            if (ok)
            {
                _dongNhap.Clear();
                RefreshTam();
                LoadLichSu();
            }
        }
    }
}

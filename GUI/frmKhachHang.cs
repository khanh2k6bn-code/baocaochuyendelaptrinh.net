using System.Drawing;
using System.Windows.Forms;
using QLCuaHangSuaVinamilk.BUS;
using QLCuaHangSuaVinamilk.DTO;

namespace QLCuaHangSuaVinamilk.GUI
{
    public class frmKhachHang : Form
    {
        private readonly KhachHangBUS _khBus = new KhachHangBUS();
        private TextBox _txtSearch = null!;
        private DataGridView _dgv = null!;
        private TextBox _txtMaKH = null!;
        private TextBox _txtHoTen = null!;
        private TextBox _txtSDT = null!;
        private TextBox _txtDiaChi = null!;
        private NumericUpDown _numDiem = null!;
        private List<KhachHangDTO> _list = new List<KhachHangDTO>();

        public frmKhachHang()
        {
            InitializeUi();
            LoadGrid();
        }

        private void InitializeUi()
        {
            BackColor = UiTheme.LightBg;

            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 54, BackColor = Color.White, Padding = new Padding(12) };
            _txtSearch = new TextBox { PlaceholderText = "Tìm theo họ tên hoặc số điện thoại...", Width = 280, Location = new Point(12, 14), Font = UiTheme.FontBody };
            var btnTim = UiTheme.CreateButton("Tìm kiếm", UiTheme.AccentBlue, Color.White, 100, 29);
            btnTim.Location = new Point(304, 12);
            btnTim.Click += (_, _) => LoadGrid();
            pnlTop.Controls.AddRange(new Control[] { _txtSearch, btnTim });

            var pnlRight = new Panel { Dock = DockStyle.Right, Width = 320, BackColor = Color.White, Padding = new Padding(16) };
            pnlRight.Controls.Add(new Label { Text = "Thông tin thành viên", Font = UiTheme.FontSubTitle, ForeColor = UiTheme.PrimaryBlue, Location = new Point(16, 14), AutoSize = true });

            int y = 52;
            pnlRight.Controls.Add(new Label { Text = "Mã khách hàng:", Location = new Point(16, y), AutoSize = true, Font = UiTheme.FontBold });
            _txtMaKH = new TextBox { Location = new Point(16, y + 22), Width = 280, PlaceholderText = "Để trống tự sinh mã" };
            pnlRight.Controls.Add(_txtMaKH);

            y += 58;
            pnlRight.Controls.Add(new Label { Text = "Họ và tên:", Location = new Point(16, y), AutoSize = true, Font = UiTheme.FontBold });
            _txtHoTen = new TextBox { Location = new Point(16, y + 22), Width = 280 };
            pnlRight.Controls.Add(_txtHoTen);

            y += 58;
            pnlRight.Controls.Add(new Label { Text = "Số điện thoại:", Location = new Point(16, y), AutoSize = true, Font = UiTheme.FontBold });
            _txtSDT = new TextBox { Location = new Point(16, y + 22), Width = 280 };
            pnlRight.Controls.Add(_txtSDT);

            y += 58;
            pnlRight.Controls.Add(new Label { Text = "Địa chỉ:", Location = new Point(16, y), AutoSize = true, Font = UiTheme.FontBold });
            _txtDiaChi = new TextBox { Location = new Point(16, y + 22), Width = 280 };
            pnlRight.Controls.Add(_txtDiaChi);

            y += 58;
            pnlRight.Controls.Add(new Label { Text = "Điểm tích lũy:", Location = new Point(16, y), AutoSize = true, Font = UiTheme.FontBold });
            _numDiem = new NumericUpDown { Location = new Point(16, y + 22), Width = 280, Maximum = 1000000 };
            pnlRight.Controls.Add(_numDiem);

            y += 64;
            var btnThem = UiTheme.CreateButton("Thêm mới", UiTheme.SuccessGreen, Color.White, 134, 36);
            btnThem.Location = new Point(16, y);
            btnThem.Click += (_, _) =>
            {
                var (ok, msg) = _khBus.Them(ReadForm());
                MessageBox.Show(msg, ok ? "Thành công" : "Cảnh báo", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
                if (ok) { ClearForm(); LoadGrid(); }
            };

            var btnSua = UiTheme.CreateButton("Cập nhật", UiTheme.AccentBlue, Color.White, 134, 36);
            btnSua.Location = new Point(162, y);
            btnSua.Click += (_, _) =>
            {
                var (ok, msg) = _khBus.Sua(ReadForm());
                MessageBox.Show(msg, ok ? "Thành công" : "Cảnh báo", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
                if (ok) LoadGrid();
            };
            pnlRight.Controls.AddRange(new Control[] { btnThem, btnSua });

            var pnlGrid = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 12, 12, 0) };
            _dgv = new DataGridView { Dock = DockStyle.Fill };
            UiTheme.StyleGrid(_dgv);
            _dgv.SelectionChanged += (_, _) =>
            {
                if (_dgv.CurrentRow == null || _dgv.CurrentRow.Index >= _list.Count) return;
                var kh = _list[_dgv.CurrentRow.Index];
                _txtMaKH.Text = kh.MaKH;
                _txtHoTen.Text = kh.HoTen;
                _txtSDT.Text = kh.DienThoai;
                _txtDiaChi.Text = kh.DiaChi ?? string.Empty;
                _numDiem.Value = kh.DiemTichLuy;
            };
            pnlGrid.Controls.Add(_dgv);

            Controls.Add(pnlGrid);
            Controls.Add(pnlRight);
            Controls.Add(pnlTop);
        }

        private void LoadGrid()
        {
            _list = _khBus.GetAll(_txtSearch.Text);
            _dgv.DataSource = _list;
        }

        private KhachHangDTO ReadForm() => new KhachHangDTO
        {
            MaKH = _txtMaKH.Text.Trim(),
            HoTen = _txtHoTen.Text.Trim(),
            DienThoai = _txtSDT.Text.Trim(),
            DiaChi = _txtDiaChi.Text.Trim(),
            DiemTichLuy = (int)_numDiem.Value
        };

        private void ClearForm()
        {
            _txtMaKH.Clear(); _txtHoTen.Clear(); _txtSDT.Clear(); _txtDiaChi.Clear(); _numDiem.Value = 0;
        }
    }
}

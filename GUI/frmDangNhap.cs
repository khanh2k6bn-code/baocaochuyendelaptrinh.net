using System.Drawing;
using System.Windows.Forms;
using QLCuaHangSuaVinamilk.BUS;

namespace QLCuaHangSuaVinamilk.GUI
{
    public class frmDangNhap : Form
    {
        private readonly TaiKhoanBUS _taiKhoanBus = new TaiKhoanBUS();
        private TextBox _txtUser = null!;
        private TextBox _txtPass = null!;
        private CheckBox _chkRemember = null!;
        private Button _btnLogin = null!;
        private Button _btnExit = null!;

        public frmDangNhap()
        {
            InitializeUi();
        }

        private void InitializeUi()
        {
            Text = "Đăng nhập — Phần mềm Quản lý Cửa hàng Sữa Vinamilk";
            Size = new Size(460, 470);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = UiTheme.PrimaryBlue;

            var card = new Panel
            {
                Size = new Size(380, 380),
                Location = new Point(32, 26),
                BackColor = Color.White,
                Padding = new Padding(26)
            };

            var lblBrand = new Label
            {
                Text = "VINAMILK",
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                ForeColor = UiTheme.PrimaryBlue,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(328, 42),
                Location = new Point(26, 20)
            };

            var lblSub = new Label
            {
                Text = "Hệ thống Quản lý Cửa hàng Giấc Mơ Sữa Việt",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = UiTheme.TextMuted,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(328, 22),
                Location = new Point(26, 62)
            };

            var lblUser = new Label
            {
                Text = "Tên đăng nhập",
                Font = UiTheme.FontBold,
                ForeColor = UiTheme.TextDark,
                Location = new Point(26, 102),
                AutoSize = true
            };

            _txtUser = new TextBox
            {
                Location = new Point(26, 126),
                Size = new Size(328, 30),
                Font = new Font("Segoe UI", 10.5F),
                Text = "admin"
            };

            var lblPass = new Label
            {
                Text = "Mật khẩu",
                Font = UiTheme.FontBold,
                ForeColor = UiTheme.TextDark,
                Location = new Point(26, 168),
                AutoSize = true
            };

            _txtPass = new TextBox
            {
                Location = new Point(26, 192),
                Size = new Size(328, 30),
                Font = new Font("Segoe UI", 10.5F),
                UseSystemPasswordChar = true,
                Text = "123456"
            };

            _chkRemember = new CheckBox
            {
                Text = "Ghi nhớ đăng nhập",
                Font = UiTheme.FontBody,
                ForeColor = UiTheme.TextMuted,
                Location = new Point(26, 232),
                AutoSize = true,
                Checked = true
            };

            _btnLogin = UiTheme.CreateButton("ĐĂNG NHẬP", UiTheme.AccentBlue, Color.White, 210, 40);
            _btnLogin.Location = new Point(26, 266);
            _btnLogin.Click += BtnLogin_Click;

            _btnExit = UiTheme.CreateButton("THOÁT", Color.FromArgb(226, 230, 234), UiTheme.TextDark, 108, 40);
            _btnExit.Location = new Point(246, 266);
            _btnExit.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

            var lblHint = new Label
            {
                Text = "Tài khoản mẫu (MK: 123456): admin | banhang | kho",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Italic),
                ForeColor = UiTheme.TextMuted,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(328, 24),
                Location = new Point(26, 326)
            };

            card.Controls.AddRange(new Control[]
            {
                lblBrand, lblSub, lblUser, _txtUser, lblPass, _txtPass,
                _chkRemember, _btnLogin, _btnExit, lblHint
            });

            Controls.Add(card);
            AcceptButton = _btnLogin;
            CancelButton = _btnExit;
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            try
            {
                var user = _taiKhoanBus.DangNhap(_txtUser.Text, _txtPass.Text);
                if (user == null)
                {
                    MessageBox.Show("Sai tên đăng nhập, mật khẩu hoặc tài khoản đang bị khóa!",
                        "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _txtPass.SelectAll();
                    _txtPass.Focus();
                    return;
                }

                SessionManager.CurrentUser = user;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể kết nối tới SQL Server.
Vui lòng chạy script Database/QLCuaHangSuaVinamilk.sql và kiểm tra chuỗi kết nối trong DAL/DataProvider.cs.

Chi tiết: " + ex.Message,
                    "Lỗi kết nối CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

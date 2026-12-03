using System.Drawing;
using System.Windows.Forms;
using QLCuaHangSuaVinamilk.BUS;

namespace QLCuaHangSuaVinamilk.GUI
{
    public class frmDoiMatKhau : Form
    {
        private readonly TaiKhoanBUS _tkBus = new TaiKhoanBUS();
        private TextBox _txtCu = null!;
        private TextBox _txtMoi = null!;
        private TextBox _txtXacNhan = null!;

        public frmDoiMatKhau()
        {
            Text = "Đổi mật khẩu tài khoản";
            Size = new Size(380, 295);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = Color.White;
            Padding = new Padding(20);

            Controls.Add(new Label { Text = "Mật khẩu hiện tại:", Location = new Point(22, 18), AutoSize = true, Font = UiTheme.FontBold });
            _txtCu = new TextBox { Location = new Point(22, 40), Width = 315, UseSystemPasswordChar = true };
            Controls.Add(_txtCu);

            Controls.Add(new Label { Text = "Mật khẩu mới (>= 6 ký tự):", Location = new Point(22, 78), AutoSize = true, Font = UiTheme.FontBold });
            _txtMoi = new TextBox { Location = new Point(22, 100), Width = 315, UseSystemPasswordChar = true };
            Controls.Add(_txtMoi);

            Controls.Add(new Label { Text = "Nhập lại mật khẩu mới:", Location = new Point(22, 138), AutoSize = true, Font = UiTheme.FontBold });
            _txtXacNhan = new TextBox { Location = new Point(22, 160), Width = 315, UseSystemPasswordChar = true };
            Controls.Add(_txtXacNhan);

            var btnLuu = UiTheme.CreateButton("Cập nhật mật khẩu", UiTheme.AccentBlue, Color.White, 175, 36);
            btnLuu.Location = new Point(22, 204);
            btnLuu.Click += BtnLuu_Click;

            var btnHuy = UiTheme.CreateButton("Hủy", Color.FromArgb(226, 230, 234), UiTheme.TextDark, 125, 36);
            btnHuy.Location = new Point(212, 204);
            btnHuy.Click += (_, _) => Close();

            Controls.AddRange(new Control[] { btnLuu, btnHuy });
        }

        private void BtnLuu_Click(object? sender, EventArgs e)
        {
            if (_txtMoi.Text != _txtXacNhan.Text)
            {
                MessageBox.Show("Mật khẩu xác nhận không khớp!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string user = SessionManager.CurrentUser?.TenDangNhap ?? string.Empty;
            var (ok, msg) = _tkBus.DoiMatKhau(user, _txtCu.Text, _txtMoi.Text);
            MessageBox.Show(msg, ok ? "Thành công" : "Thất bại", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            if (ok) Close();
        }
    }
}

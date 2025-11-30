using QUANLYNHANSU.BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace QUANLYNHANSU.GUI
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new System.Drawing.Size(650, 420);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
        }
        //
        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string tenDangNhap = txtTenDangNhap.Text.Trim();
            string matKhau = txtMatKhau.Text.Trim();

            if (string.IsNullOrEmpty(tenDangNhap))
            {
                lblThongBao.Text = "Vui lòng nhập tên đăng nhập!";
                lblThongBao.ForeColor = Color.Red;
                lblThongBao.Visible = true;
                lblThongBao.Left = (paBoxDangNhap.Width - lblThongBao.Width) / 2;
                txtTenDangNhap.Focus();
                return;
            }

            if (string.IsNullOrEmpty(matKhau))
            {
                lblThongBao.Text = "Vui lòng nhập  mật khẩu!";
                lblThongBao.ForeColor = Color.Red;
                lblThongBao.Visible = true;
                lblThongBao.Left = (paBoxDangNhap.Width - lblThongBao.Width) / 2;
                txtMatKhau.Focus();
                return;
            }

            NhanVienBLL nvBll = new NhanVienBLL();
            DataRow userRow = nvBll.KiemTraDangNhap(tenDangNhap, matKhau);
            if (userRow != null)
            {
                string vaiTro = userRow["VaiTro"].ToString();
                string maNV = userRow["MaNV"].ToString();
                
                this.Hide();
                if (vaiTro.Equals("Quản trị viên", StringComparison.OrdinalIgnoreCase))
                    new frmMain(tenDangNhap, maNV).Show();
                else
                    new frmMainNhanVien(maNV,tenDangNhap).Show();

            }
            else
            {
                lblThongBao.Text = "Sai tên đăng nhập hoặc mật khẩu!";
                lblThongBao.ForeColor = Color.Red;
                lblThongBao.Visible = true;

                lblThongBao.AutoSize = true; 
                lblThongBao.Left = (paBoxDangNhap.Width - lblThongBao.Width) / 2;

            }
        }
        private void chbHienMK_CheckedChanged(object sender, EventArgs e)
        {
            txtMatKhau.UseSystemPasswordChar = !chbHienMK.Checked;
        }

        private void txtMatKhau_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnDangNhap.PerformClick();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {

        }
    }
}

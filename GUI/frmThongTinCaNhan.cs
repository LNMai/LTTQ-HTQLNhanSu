using QUANLYNHANSU.BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QUANLYNHANSU.GUI
{
    public partial class frmThongTinCaNhan : Form
    {
        private NhanVienBLL bll = new NhanVienBLL();
        private TaiKhoanBLL tkBLL = new TaiKhoanBLL();
        private string tenDangNhap;

        public frmThongTinCaNhan(string tenDangNhap)
        {
            InitializeComponent();
            this.tenDangNhap = tenDangNhap;
        }
        private void CenterControl(Control c, Control container)
        {
            c.Left = (container.ClientSize.Width - c.Width) / 2;
            c.Top = (container.ClientSize.Height - c.Height) / 2;
        }

        private void frmThongTinCaNhan_Load(object sender, EventArgs e)
        {
            CenterControl(label1, panel5);
            CenterControl(label22, panel8);
            CenterControl(label23, panel29);

            txtMatKhau.UseSystemPasswordChar = true;
            btnShowHide.FlatStyle = FlatStyle.Flat;
            btnShowHide.FlatAppearance.BorderSize = 0;
            btnShowHide.BackColor = Color.White;
            btnShowHide.TabStop = false; 
            btnShowHide.Cursor = Cursors.Hand;

            HienThiThongTinCaNhan();

            EnableForm(false);
        }
        private void EnableForm(bool enable)
        {
            txtMaNV.ReadOnly = !enable;
            txtHoTen.ReadOnly = !enable;
            txtGioiTinh.ReadOnly = !enable;
            dtpNgaySinh.Enabled = enable;
            txtSDT.ReadOnly = !enable;
            txtCCCD.ReadOnly = !enable;
            txtDiaChi.ReadOnly = !enable;
            txtEmail.ReadOnly = !enable;
            txtTrangThai.ReadOnly = !enable;
            txtPhongBan.ReadOnly = !enable;
            txtTrinhDo.ReadOnly = !enable;
            txtChucVu.ReadOnly = !enable;
            txtSoBH.ReadOnly = !enable;
            txtMucDongBH.ReadOnly = !enable;
            txtSTK.ReadOnly = !enable;
            txtTrangThai.ReadOnly = !enable;
            txtMaNgDung.ReadOnly = !enable;
            txtVaiTro.ReadOnly = !enable;
            txtTenDangNhap.ReadOnly = !enable;
            txtMatKhau.ReadOnly = !enable;
        }
        private void HienThiThongTinCaNhan()
        {
            DataTable dt = bll.LayNhanVienTheoTenDangNhap(tenDangNhap);
            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                txtMaNV.Text = row["MaNV"].ToString();
                txtHoTen.Text = row["HoTen"].ToString();
                bool gioiTinh = Convert.ToBoolean(row["GioiTinh"]);
                txtGioiTinh.Text = gioiTinh ? "Nam" : "Nữ";
                if (DateTime.TryParse(row["NgaySinh"].ToString(), out DateTime ns))
                    dtpNgaySinh.Value = ns;
                txtDiaChi.Text = row["DiaChi"].ToString();
                txtSDT.Text = row["SDT"].ToString();
                txtEmail.Text = row["Email"].ToString();
                txtChucVu.Text = row["ChucVu"].ToString();
                txtTrinhDo.Text = row["TenTrinhDo"].ToString();
                txtPhongBan.Text = row["TenPhongBan"].ToString();
                txtCCCD.Text = row["CCCD"].ToString();
                txtSoBH.Text = row["SoBaoHiemXaHoi"].ToString();
                txtMucDongBH.Text = row["MucDong"].ToString();
                txtSTK.Text = row["SoTaiKhoan"].ToString();
                txtTrangThai.Text = row["TrangThai"].ToString();
            }
            else
            {
                MessageBox.Show("Không tìm thấy thông tin nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            DataTable dtb = tkBLL.LayTaiKhoanTheoTenDangNhap(tenDangNhap);
            if (dtb.Rows.Count > 0)
            {
                DataRow row = dtb.Rows[0];
                txtMaNgDung.Text = row["MaNguoiDung"].ToString();
                txtTenDangNhap.Text = row["TenDangNhap"].ToString();
                txtMatKhau.Text = row["MatKhau"].ToString();
                txtVaiTro.Text = row["VaiTro"].ToString();
            }
            else
            {
                MessageBox.Show("Không tìm thấy thông tin tài khoản của nhân viên ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
                
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            txtTenDangNhap.ReadOnly = false;
            txtMatKhau.ReadOnly = false;
            txtVaiTro.ReadOnly = true;  
            btnLuu.Enabled = true;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                string tenDangNhap = txtTenDangNhap.Text.Trim();
                string matKhau = txtMatKhau.Text.Trim();
                string vaiTro = txtVaiTro.Text.Trim();

                if (string.IsNullOrWhiteSpace(tenDangNhap))
                {
                    MessageBox.Show("Vui lòng nhập tên đăng nhập mới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (string.IsNullOrWhiteSpace(matKhau))
                {
                    MessageBox.Show("Vui lòng nhập mật khẩu mới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                bool result = tkBLL.CapNhatTaiKhoan(tenDangNhap, matKhau, vaiTro);
                if (result)
                {
                    MessageBox.Show("Cập nhật tài khoản thành công!", "Thông báo");
                    txtMatKhau.ReadOnly = true;
                    btnLuu.Enabled = false;
                }
                else
                {
                    MessageBox.Show("Không thể cập nhật tài khoản!", "Lỗi");
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        bool isPasswordVisible = false;
        private void btnShowHide_Click(object sender, EventArgs e)
        {
            if (isPasswordVisible)
            {
                txtMatKhau.UseSystemPasswordChar = true;
                btnShowHide.Text = "👁"; 
                isPasswordVisible = false;
            }
            else
            {
                txtMatKhau.UseSystemPasswordChar = false;
                btnShowHide.Text = "🙈"; 
                isPasswordVisible = true;
            }
        }

    }
}

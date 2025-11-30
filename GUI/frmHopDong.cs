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

namespace QUANLYNHANSU.GUI
{
    public partial class frmHopDong : Form
    {
        private HopDongBLL hopDongBLL = new HopDongBLL();
        private PhuCap_NhanVienBLL pcnvBLL = new PhuCap_NhanVienBLL();
        private string tenDangNhap;
        private string maNhanVien;

        public frmHopDong(string tenDangNhap)
        {
            InitializeComponent();
            this.tenDangNhap = tenDangNhap;
        }

        private void frmHopDong_Load(object sender, EventArgs e)
        {
            label1.Left = (panel8.ClientSize.Width - label1.Width) / 2;
            if (HienThiThongTinCaNhan())
                HienThiPhuCap();
            EnableForm(false);
        }
        private bool HienThiThongTinCaNhan()
        {
            DataTable dt = hopDongBLL.LayHopDong(tenDangNhap);

            if (dt.Rows.Count == 0)
            {
                txtMaHD.Clear();
                txtMaNV.Clear();
                txtThoiHan.Clear();
                txtNoiDung.Clear();
                txtLanKi.Clear();
                txtHSLuong.Clear();
                txtLuongCB.Clear();
                dgvPhuCap_NhanVien.DataSource = null;
                EnableForm(false);

                this.BeginInvoke(new Action(() =>
                {
                    MessageBox.Show("Không tìm thấy thông tin hợp đồng!", "Thông báo");
                }));
                return false;
            }
            DataRow row = dt.Rows[0];
            txtMaHD.Text = row["MaHopDong"].ToString();
            txtMaNV.Text = row["MaNV"].ToString();
            txtThoiHan.Text = row["ThoiHan"].ToString();
            txtNoiDung.Text = row["NoiDung"].ToString();
            txtLanKi.Text = row["LanKi"].ToString();
            txtHSLuong.Text = row["HeSoLuong"].ToString();
            if (DateTime.TryParse(row["NgayBatDau"].ToString(), out DateTime nbd))
                dtpNgayBD.Value = nbd;
            if (DateTime.TryParse(row["NgayKetThuc"].ToString(), out DateTime nkt))
                dtpNgayKT.Value = nkt;
            txtLuongCB.Text = row["LuongCoBan"].ToString();
            maNhanVien = row["MaNV"].ToString();

            return true;
        }
        private void EnableForm(bool enable)
        {
            // Khóa/Mở toàn bộ control nhập liệu
            txtMaNV.ReadOnly = !enable;
            txtMaHD.ReadOnly = !enable;
            dtpNgayBD.Enabled = enable;
            dtpNgayKT.Enabled = enable;
            txtNoiDung.ReadOnly = !enable;
            txtLanKi.ReadOnly = !enable;
            txtThoiHan.ReadOnly = !enable;
            txtHSLuong.ReadOnly = !enable;
            txtLuongCB.ReadOnly = !enable;
        }
        private void HienThiPhuCap()
        {
            if (string.IsNullOrEmpty(maNhanVien))
            {
                dgvPhuCap_NhanVien.DataSource = null;
                return;
            }
            DataTable dtPhuCap = pcnvBLL.LayNhanVien(maNhanVien);

            dgvPhuCap_NhanVien.DataSource = dtPhuCap;

            if (dtPhuCap == null || dtPhuCap.Rows.Count == 0)
            {
                this.BeginInvoke(new Action(() =>
                {
                    MessageBox.Show("Nhân viên này chưa có phụ cấp", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }));
                return;
            }

            dgvPhuCap_NhanVien.Columns["MaNV"].HeaderText = "Mã nhân viên";
            dgvPhuCap_NhanVien.Columns["HoTen"].HeaderText = "Họ tên";
            dgvPhuCap_NhanVien.Columns["MaPhuCap"].HeaderText = "Mã phụ cấp";
            dgvPhuCap_NhanVien.Columns["TenPhuCap"].HeaderText = "Tên phụ cấp";
            dgvPhuCap_NhanVien.Columns["TienPhuCap"].HeaderText = "Tiền phụ cấp";
            dgvPhuCap_NhanVien.Columns["TienPhuCap"].DefaultCellStyle.Format = "N0";

            dgvPhuCap_NhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnThoat_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

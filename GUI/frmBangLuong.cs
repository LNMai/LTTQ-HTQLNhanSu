using QUANLYNHANSU.BLL;
using QUANLYNHANSU.DAL;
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
    public partial class frmBangLuong : Form
    {
        private BangLuongBLL blBLL = new BangLuongBLL();
        private string maNV;
        public frmBangLuong(string maNV)
        {
            InitializeComponent();
            this.maNV = maNV;
        }

        private void frmBangLuong_Load(object sender, EventArgs e)
        {
            label1.Left = (panel8.ClientSize.Width - label1.Width) / 2;
            label1.Top = (panel8.ClientSize.Height - label1.Height) / 2;

            SetupDataGridView(dgvBangLuong);
            LoadTatCaBangLuong();

            cbThang.DataSource = Enumerable.Range(1, 12).ToList();
            cbNam.DataSource = Enumerable.Range(DateTime.Now.Year - 5, 10).ToList();

            cbThang.SelectedIndex = DateTime.Now.Month - 1;
            cbNam.SelectedItem = DateTime.Now.Year;

        }
        private void SetupDataGridView(DataGridView dgv)
        {
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void LoadTatCaBangLuong()
        {
            try
            {
                DataTable dtBangLuong = blBLL.LayBangLuongNhanVien(maNV);

                dgvBangLuong.DataSource = dtBangLuong;
                SetupDataGridView(dgvBangLuong);

                dgvBangLuong.Columns["MaBangLuong"].HeaderText = "Mã bảng lương";
                dgvBangLuong.Columns["MaNV"].HeaderText = "Mã nhân viên";
                dgvBangLuong.Columns["Thang"].HeaderText = "Tháng";
                dgvBangLuong.Columns["Nam"].HeaderText = "Năm";
                dgvBangLuong.Columns["SoNgayCong"].HeaderText = "Số ngày công";
                dgvBangLuong.Columns["SoGioTangCa"].HeaderText = "Số giờ tăng ca";
                dgvBangLuong.Columns["TongPhuCap"].HeaderText = "Tổng phụ cấp";
                dgvBangLuong.Columns["TongThuong"].HeaderText = "Tổng tiền thưởng";
                dgvBangLuong.Columns["TongPhat"].HeaderText = "Tổng tiền phạt";
                dgvBangLuong.Columns["LuongCoBan"].HeaderText = "Lương cơ bản";
                dgvBangLuong.Columns["HeSoLuong"].HeaderText = "Hệ số lương";
                dgvBangLuong.Columns["LuongThucLinh"].HeaderText = "Lương thực lĩnh";

                if (dtBangLuong == null || dtBangLuong.Rows.Count == 0)
                {
                    this.BeginInvoke(new Action(() =>
                    {
                        MessageBox.Show("Không có dữ liệu bảng lương.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXem_Click(object sender, EventArgs e)
        {

            if (cbThang.SelectedItem == null || cbNam.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn Tháng và Năm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int thang = Convert.ToInt32(cbThang.SelectedItem);
            int nam = Convert.ToInt32(cbNam.SelectedItem);
            try
            {
                DataTable dtBL = blBLL.LayBangLuong(thang, nam, maNV);

                dgvBangLuong.DataSource = dtBL;
                SetupDataGridView(dgvBangLuong);

                if (dtBL == null || dtBL.Rows.Count == 0)
                {
                    this.BeginInvoke(new Action(() =>
                    {
                        MessageBox.Show($"Không có bảng lương cho tháng {thang}/{nam}.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

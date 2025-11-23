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
    public partial class frmBangCong : Form
    {
        private LoaiCong_NhanVienBLL lcnvBll = new LoaiCong_NhanVienBLL();
        private NhanVienBLL nvBll = new NhanVienBLL();
        private string maNV;
        public frmBangCong(string maNV)
        {
            InitializeComponent();
            this.maNV = maNV;
        }
        private void frmBangCong_Load(object sender, EventArgs e)
        {
            label1.Left = (panel8.ClientSize.Width - label1.Width) / 2;
            label1.Top = (panel8.ClientSize.Height - label1.Height) / 2;

            LoadTatCaBangCong();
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

            DataTable dt = lcnvBll.LayDanhSach();

            if (dt == null)
                dt = new DataTable();

            // Lọc theo nhân viên
            if (!string.IsNullOrEmpty(maNV) && dt.Rows.Count > 0)
            {
                var rows = dt.AsEnumerable().Where(r => r.Field<string>("MaNV") == maNV);
                dt = rows.Any() ? rows.CopyToDataTable() : new DataTable();
            }

            // Lọc theo tháng/năm
            if (dt.Rows.Count > 0 && dt.Columns.Contains("NgayLam"))
            {
                var filtered = dt.AsEnumerable()
                                 .Where(r => r.Field<DateTime>("NgayLam").Month == thang &&
                                             r.Field<DateTime>("NgayLam").Year == nam);
                dt = filtered.Any() ? filtered.CopyToDataTable() : new DataTable();
            }

            dgvBangCong.DataSource = dt;
            SetupDataGridView(dgvBangCong);

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show($"Không có dữ liệu chấm công cho tháng {thang}/{nam}.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void SetupDataGridView(DataGridView dgv)
        {
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void LoadTatCaBangCong()
        {
            try
            {
                DataTable dt = lcnvBll.LocCongNV(maNV) ?? new DataTable();

                if (!string.IsNullOrEmpty(maNV) && dt.Rows.Count > 0)
                {
                    var rows = dt.AsEnumerable().Where(r => r.Field<string>("MaNV") == maNV);
                    dt = rows.Any() ? rows.CopyToDataTable() : new DataTable();
                }

                dgvBangCong.DataSource = dt;
                SetupDataGridView(dgvBangCong);

                if (dt.Rows.Count > 0)
                {
                    if (dt.Columns.Contains("MaNV")) dgvBangCong.Columns["MaNV"].HeaderText = "Mã nhân viên";
                    if (dt.Columns.Contains("TenLoaiCong")) dgvBangCong.Columns["TenLoaiCong"].HeaderText = "Loại công";
                    if (dt.Columns.Contains("NgayLam")) dgvBangCong.Columns["NgayLam"].HeaderText = "Ngày làm";
                    if (dt.Columns.Contains("GioVao")) dgvBangCong.Columns["GioVao"].HeaderText = "Giờ vào";
                    if (dt.Columns.Contains("GioRa")) dgvBangCong.Columns["GioRa"].HeaderText = "Giờ ra";
                    if (dt.Columns.Contains("HeSo")) dgvBangCong.Columns["HeSo"].HeaderText = "Hệ số";
                }
                else
                {
                    MessageBox.Show("Không có dữ liệu chấm công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải bảng công: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

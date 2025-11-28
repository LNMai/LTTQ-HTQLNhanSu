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
    public partial class frmQLTPPhat : Form
    {
        private KiLuatBLL klBLL = new KiLuatBLL();
        private KiLuat_NhanVienBLL klNVBLL = new KiLuat_NhanVienBLL();
        private NhanVienBLL nvBLL = new NhanVienBLL();
        private string currentAction = "";

        public frmQLTPPhat()
        {
            InitializeComponent();
        }

        private void frmQLTPPhat_Load(object sender, EventArgs e)
        {
            HienThiDSKL();
            HienThiDSKL_NV();
            dgvKiLuat.ReadOnly = true;
            dgvKiLuat.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKiLuat.AllowUserToAddRows = false;
            dgvKiLuat.CellClick += dgvKiLuat_CellClick;
            EnableForm(false);
            SetDefaultButtonState();
        }
        private void EnableForm(bool enable)
        {
            txtMaKL.Enabled = enable;
            txtMaNV.Enabled = enable;
            txtNoiDung.Enabled = enable;
            txtTienKL.Enabled = enable;
            dtpNgayKL.Enabled = enable;
        }
        private void SetDefaultButtonState()
        {
            btnThem.Enabled = true;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
            btnThoat.Enabled = true;
        }
        private void HienThiDSKL()
        {
            DataTable dt = klBLL.LayDanhSach();
            dgvKiLuat.DataSource = dt;

            dgvKiLuat.Columns["MaKiLuat"].HeaderText = "Mã kỉ luật";
            dgvKiLuat.Columns["TienPhat"].HeaderText = "Tiền phạt";
            dgvKiLuat.Columns["NoiDung"].HeaderText = "Nội dung";
            dgvKiLuat.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void HienThiDSKL_NV()
        {
            DataTable dt = klNVBLL.LayDanhSach();
            dgvKiLuat.DataSource = dt;

            dgvKiLuat.Columns["MaKiLuat"].HeaderText = "Mã kỉ luật";
            dgvKiLuat.Columns["NgayKiLuat"].HeaderText = "Ngày kỉ luật";
            dgvKiLuat.Columns["MaNV"].HeaderText = "Mã nhân viên";
            dgvKiLuat.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            currentAction = "Them";
            EnableForm(true);

            txtMaKL.Enabled = true;
            txtMaNV.Enabled = true;
            dtpNgayKL.Enabled = true;

            txtNoiDung.Enabled = false;
            txtTienKL.Enabled = false;

            ClearForm();
            txtMaKL.Focus();

            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnLuu.Enabled = true;
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaKL.Text))
            {
                MessageBox.Show("Vui lòng chọn khen thưởng cần sửa!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            currentAction = "Sua";

            txtMaKL.Enabled = true;
            txtMaNV.Enabled = true;
            dtpNgayKL.Enabled = true;

            btnThem.Enabled = false;
            btnXoa.Enabled = false;
            btnLuu.Enabled = true;
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvKiLuat.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn bản ghi cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string maKL = dgvKiLuat.CurrentRow.Cells["MaKiLuat"].Value.ToString();
            string maNV = dgvKiLuat.CurrentRow.Cells["MaNV"].Value.ToString();

            DialogResult confirm = MessageBox.Show($"Bạn có chắc muốn xóa kỷ luật {maKL} của nhân viên {maNV} không?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    klNVBLL.Xoa(maKL, maNV);
                    klBLL.Xoa(maKL);
                    HienThiDSKL_NV();
                    ClearForm();
                    MessageBox.Show("Xóa kỷ luật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void dgvKiLuat_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvKiLuat.Rows[e.RowIndex];
                txtMaKL.Text = row.Cells["MaKiLuat"].Value.ToString();
                txtMaNV.Text = row.Cells["MaNV"].Value.ToString();
                txtNoiDung.Text = row.Cells["NoiDung"].Value.ToString();
                dtpNgayKL.Value = Convert.ToDateTime(row.Cells["NgayKiLuat"].Value);
                txtTienKL.Text = row.Cells["TienPhat"].Value.ToString();
            }
        }
        private void ClearForm()
        {
            txtMaKL.Clear();
            txtMaNV.Clear();
            dtpNgayKL.Value = DateTime.Now;
            txtNoiDung.Clear();
            txtTienKL.Clear();
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                string maKL = txtMaKL.Text.Trim();
                string maNV = txtMaNV.Text.Trim();
                string noiDung = txtNoiDung.Text.Trim();
                DateTime ngayKL = dtpNgayKL.Value;
                decimal tienPhat;

                // ===== Kiểm tra dữ liệu cơ bản =====

                if (string.IsNullOrEmpty(maKL))
                {
                    MessageBox.Show("Vui lòng nhập Mã Kỷ Luật!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (string.IsNullOrEmpty(maNV))
                {
                    MessageBox.Show("Vui lòng nhập Mã Nhân Viên!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                else if (!nvBLL.KiemTraTonTai("MaNV", txtMaNV.Text.Trim()))
                {
                    MessageBox.Show("Không tồn tại nhân viên có mã này!", "Cảnh báo");
                    return;
                }
                if (!dtpNgayKL.Checked)
                {
                    MessageBox.Show("Ngày kỉ luật không được để trống!", "Cảnh báo");
                    return;
                }
                else if (dtpNgayKL.Value.Date > DateTime.Now.Date)
                {
                    MessageBox.Show("Ngày kỉ luật không được lớn hơn ngày hôm nay!", "Canh bao");
                    return;
                }
                if (string.IsNullOrEmpty(noiDung))
                {
                    MessageBox.Show("Noi dung kỉ luật không được để trống!", "Cảnh báo");
                    return;
                }
                if (!decimal.TryParse(txtTienKL.Text.Trim(), out tienPhat))
                {
                    MessageBox.Show("Tiền phạt không hợp lệ!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (currentAction == "Them")
                {
                    // Kiểm tra trùng mã
                    if (klBLL.KiemTraTrungMa(maKL))
                    {
                        MessageBox.Show($" Mã kỷ luật '{maKL}' đã tồn tại!", "Trùng mã", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (klNVBLL.KiemTraTrung(maKL, maNV))
                    {
                        MessageBox.Show("Nhân viên này đã có kỷ luật với mã này rồi!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Thêm mới
                    klBLL.Them(maKL, noiDung, tienPhat);
                    klNVBLL.Them(maKL, maNV, ngayKL);

                    MessageBox.Show("Thêm kỷ luật mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (currentAction == "Sua")
                {
                    klBLL.CapNhat(maKL, noiDung, tienPhat);
                    klNVBLL.CapNhat(maKL, maNV, ngayKL);

                    MessageBox.Show("Cập nhật kỷ luật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn Thêm hoặc Sửa trước khi Lưu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Làm mới
                HienThiDSKL_NV();
                ClearForm();
                EnableForm(false);
                currentAction = "";
                btnThem.Enabled = true;
                btnSua.Enabled = true;
                btnXoa.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu kỷ luật: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {

            try
            {
                string maNV = txtMaNVTimKiem.Text.Trim();
                if (string.IsNullOrEmpty(maNV))
                {
                    MessageBox.Show("Vui lòng nhập Mã nhân viên cần tìm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DataTable dt = klNVBLL.LayDanhSach();

                // Lọc dữ liệu theo mã nhân viên
                var ketQua = dt.AsEnumerable()
                               .Where(row => row.Field<string>("MaNV").Equals(maNV, StringComparison.OrdinalIgnoreCase));

                if (ketQua.Any())
                {
                    dgvKiLuat.DataSource = ketQua.CopyToDataTable();
                }
                else
                {
                    dgvKiLuat.DataSource = null;
                    MessageBox.Show("Không tìm thấy nhân viên có mã: " + maNV, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm: " + ex.Message);
            }
        }

        private void btnLoc_Click(object sender, EventArgs e)
        {
            try
            {
                int thang = 0, nam = 0;
                int.TryParse(txtThangLoc.Text.Trim(), out thang);
                int.TryParse(txtNamLoc.Text.Trim(), out nam);

                DataTable dt = klNVBLL.LayDanhSach();
                var ketQua = dt.AsEnumerable();

                if (thang > 0)
                    ketQua = ketQua.Where(row => ((DateTime)row["NgayKiLuat"]).Month == thang);

                if (nam > 0)
                    ketQua = ketQua.Where(row => ((DateTime)row["NgayKiLuat"]).Year == nam);

                if (ketQua.Any())
                {
                    MessageBox.Show("Tìm thấy " + dt.Rows.Count + " kết quả!");
                    dgvKiLuat.DataSource = ketQua.CopyToDataTable();
                }
                else
                {
                    dgvKiLuat.DataSource = null;
                    MessageBox.Show("Không có kết quả phù hợp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lọc dữ liệu: " + ex.Message);
            }
        }

        private void XemDSKL_Click(object sender, EventArgs e)
        {
            try
            {
                HienThiDSKL_NV();
                txtMaNVTimKiem.Clear();
                ClearForm();
                EnableForm(false);
                SetDefaultButtonState();
                MessageBox.Show("Đã tải lại danh sách tất cả khen thưởng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách: " + ex.Message);
            }
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnThemNDKT_Click(object sender, EventArgs e)
        {
            currentAction = "ThemND";

            txtMaKL.Enabled = true;
            txtNoiDung.Enabled = true;
            txtTienKL.Enabled = true;

            txtMaNV.Enabled = false;
            dtpNgayKL.Enabled = false;

            ClearForm();
            txtMaKL.Focus();
        }
    }
}

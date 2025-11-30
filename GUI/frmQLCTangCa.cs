using QUANLYNHANSU.BLL;
using QUANLYNHANSU.DAL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QUANLYNHANSU.GUI
{
    public partial class frmQLCTangCa : Form
    {
        private TangCa_NhanVienBLL nvtcbll = new TangCa_NhanVienBLL();
        private string currentAction = "";
        public frmQLCTangCa()
        {
            InitializeComponent();
            dgvTangCa.CellClick += dgvTangCa_CellClick;
        }

        private void frmQLCTangCa_Load(object sender, EventArgs e)
        {
            HienThiDanhSach();
            dgvTangCa.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTangCa.ReadOnly = true;
            dgvTangCa.AllowUserToAddRows = false;
            EnableForm(false);
        }
        private void EnableForm(bool enable)
        {
            txtMaNV.Enabled = enable;
            txtSoGioTC.Enabled = enable;
            dtpNgayTC.Enabled = enable;
        }
        private void HienThiDanhSach()
        {
            DataTable dt = nvtcbll.LayDanhSach();
            dgvTangCa.DataSource = dt;

            dgvTangCa.Columns["MaNV"].HeaderText = "Mã nhân viên";
            dgvTangCa.Columns["NgayTangCa"].HeaderText = "Ngày tăng ca";
            dgvTangCa.Columns["SoGioTangCa"].HeaderText = "Số giờ tăng ca";
            dgvTangCa.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        }
        private void ClearForm()
        {
            txtMaNV.Clear();
            dtpNgayTC.Value = DateTime.Now;
            txtSoGioTC.Clear();
        }

        private void dgvTangCa_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    DataGridViewRow row = dgvTangCa.Rows[e.RowIndex];
                    
                    txtMaNV.Text = row.Cells["MaNV"].Value?.ToString() ?? "";
                    dtpNgayTC.Value = row.Cells["NgayTangCa"].Value != null ? Convert.ToDateTime(row.Cells["NgayTangCa"].Value) : DateTime.Now;
                    txtSoGioTC.Text = row.Cells["SoGioTangCa"].Value?.ToString() ?? "";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi chọn dòng: " + ex.Message);
                }
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        //---------Thêm, sủa, xóa-------------
        private void btnThem_Click(object sender, EventArgs e)
        {
            currentAction = "Them";
            EnableForm(true);
            ClearForm();

            txtMaNV.Enabled = true;

            btnSua.Enabled = false;
            btnXoa.Enabled = false;
        }

        private void btnSua_Click_1(object sender, EventArgs e)
        {
            if (txtMaNV.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng chọn một dòng để sửa.");
                return;
            }

            DialogResult result = MessageBox.Show(
                    "Bạn có chắc chắn muốn sửa thông tin tăng ca này không?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );
            if (result == DialogResult.No) return;

            currentAction = "Sua";
            EnableForm(true);

            txtMaNV.Enabled = false;

            btnThem.Enabled = false;
            btnXoa.Enabled = false;
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!ValidateTangCa())
            {
                return;
            }
            string maNV = txtMaNV.Text.Trim();
            string soGio = txtSoGioTC.Text.Trim();

            if (string.IsNullOrEmpty(maNV) || string.IsNullOrEmpty(soGio))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            if (!int.TryParse(soGio, out int soGioTC) || soGioTC <= 0)
            {
                MessageBox.Show("Số giờ tăng ca phải là số nguyên dương!");
                return;
            }

            DateTime ngay = dtpNgayTC.Value;

            if (currentAction == "Them")
            {
                if (nvtcbll.KiemTraTonTai(ngay, maNV))
                {
                    MessageBox.Show("Đã có dữ liệu tăng ca này!");
                    ClearForm();
                    EnableForm(false);
                    currentAction = "";
                    btnThem.Enabled = true;
                    btnSua.Enabled = true;
                    btnXoa.Enabled = true;
                    return;
                }

                nvtcbll.Them(maNV, soGioTC, ngay);
                MessageBox.Show("Thêm thành công!");
            }
            else if (currentAction == "Sua")
            {

                nvtcbll.Sua(maNV, ngay, soGioTC);
                MessageBox.Show("Cập nhật thành công!");
            }
            else
            {
                MessageBox.Show("Bạn cần chọn Thêm hoặc Sửa trước.");
                return;
            }

            HienThiDanhSach();
            ClearForm();
            EnableForm(false);

            currentAction = "";
            btnThem.Enabled = true;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;

        }
        private void btnXoa_Click_1(object sender, EventArgs e)
        {
            if (txtMaNV.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng chọn dòng cần xóa.");
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa?", "Xác nhận",
                MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            nvtcbll.Xoa(dtpNgayTC.Value,txtMaNV.Text.Trim());
            HienThiDanhSach();
            ClearForm();
        }
        //----Lọc------
        private void btnXemBC_Click(object sender, EventArgs e)
        {
            HienThiDanhSach();
            txtThang.Clear();
            txtNam.Clear();
        }

        private void btnLoc_Click_1(object sender, EventArgs e)
        {
            string thangStr = txtThang.Text.Trim();
            string namStr = txtNam.Text.Trim();

            if (string.IsNullOrEmpty(thangStr) || string.IsNullOrEmpty(namStr))
            {
                MessageBox.Show("Vui lòng nhập Tháng/Năm để lọc!",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(thangStr, out int thang))
            {
                MessageBox.Show("Tháng nhập không hợp lệ!", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(namStr, out int nam))
            {
                MessageBox.Show("Năm nhập không hợp lệ!", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DataTable dt = nvtcbll.LocTangCaThangNam(thang, nam);

                if (dt == null || dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy dữ liệu phù hợp!",
                                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dgvTangCa.DataSource = null;
                    return;
                }

                dgvTangCa.DataSource = dt;
                MessageBox.Show($"Đã tìm thấy {dt.Rows.Count} dòng dữ liệu phù hợp.",
                                "Kết quả", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lọc dữ liệu: " + ex.Message,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        //-----Validate(errorProvider)
        private bool ValidateTangCa()
        {
            ePLoiValidate.Clear();
            bool ok = true;
            string maNV = txtMaNV.Text.Trim();
            string soGioText = txtSoGioTC.Text.Trim();
            DateTime ngay = dtpNgayTC.Value;

            ePLoiValidate.Clear();

            // Validate mã nhân viên
            if (string.IsNullOrEmpty(maNV))
            {
                ePLoiValidate.SetError(txtMaNV, "Mã nhân viên không được để trống!");
                ok = false;
            }
            else if (!nvtcbll.KiemTraNhanVienTonTai(maNV))
            {
                ePLoiValidate.SetError(txtMaNV, "Nhân viên này chưa tồn tại!");
                ok = false;
            }

            // Validate ngày tăng ca
            if (ngay == null)
            {
                ePLoiValidate.SetError(dtpNgayTC, "Ngày tăng ca không được để trống!");
                ok = false;
            }

            // Validate số giờ tăng ca
            if (string.IsNullOrEmpty(soGioText))
            {
                ePLoiValidate.SetError(txtSoGioTC, "Số giờ tăng ca không được để trống!");
                ok = false;
            }
            else
            {
                if (!decimal.TryParse(soGioText, out decimal soGio) || soGio <= 0)
                {
                    ePLoiValidate.SetError(txtSoGioTC, "Số giờ tăng ca phải là số lớn hơn 0!");
                    ok = false;
                }
            }

            return ok;
        }
    }
}

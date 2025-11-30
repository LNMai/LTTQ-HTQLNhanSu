using QUANLYNHANSU.BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
        private string currentDataType = "";
        public frmQLTPPhat()
        {
            InitializeComponent();
        }

        private void ClearForm()
        {
            txtMaKL.Clear();
            txtMaNV.Clear();
            dtpNgayKL.Value = DateTime.Now;
            txtNoiDung.Clear();
            txtTienKL.Clear();
        }
        private void frmQLTPPhat_Load(object sender, EventArgs e)
        {
            EnableForm(false);
            SetDefaultButtonState();
            HienThiDSKL();
            HienThiDSKL_NV();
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
            currentDataType = "KL";
            DataTable dt = klBLL.LayDanhSach();
            dgvKL.DataSource = dt;

            dgvKL.Columns["MaKiLuat"].HeaderText = "Mã kỉ luật";
            dgvKL.Columns["TienPhat"].HeaderText = "Tiền phạt";
            dgvKL.Columns["NoiDung"].HeaderText = "Nội dung";
            dgvKL.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void HienThiDSKL_NV()
        {
            currentDataType = "KLNV";
            DataTable dt = klNVBLL.LayDanhSach();
            dgvKiLuat.DataSource = dt;

            dgvKiLuat.Columns["MaKiLuat"].HeaderText = "Mã kỉ luật";
            dgvKiLuat.Columns["NgayKiLuat"].HeaderText = "Ngày kỉ luật";
            dgvKiLuat.Columns["MaNV"].HeaderText = "Mã nhân viên";
            dgvKiLuat.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void dgvKL_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                currentDataType = "KL";
                DataGridViewRow row = dgvKL.Rows[e.RowIndex];
                txtMaKL.Text = row.Cells["MaKiLuat"].Value.ToString();
                txtNoiDung.Text = row.Cells["NoiDung"].Value.ToString();
                txtTienKL.Text = row.Cells["TienPhat"].Value.ToString();
            }
        }
        private void dgvKiLuat_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                currentDataType = "KLNV";
                DataGridViewRow row = dgvKiLuat.Rows[e.RowIndex];
                txtMaKL.Text = row.Cells["MaKiLuat"].Value.ToString();
                txtMaNV.Text = row.Cells["MaNV"].Value.ToString();
                dtpNgayKL.Value = Convert.ToDateTime(row.Cells["NgayKiLuat"].Value);
            }
        }


        //-----Thêm, sửa, xóa----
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
            if (currentDataType == "KLNV")
            {
                if (string.IsNullOrWhiteSpace(txtMaKL.Text))
                {
                    MessageBox.Show("Vui lòng chọn Kỉ luật của nhân viên cần sửa!", "Cảnh báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                DialogResult confirm = MessageBox.Show(
                    $"Bạn có chắc chắn muốn sửa kỉ luật {txtMaKL.Text.Trim()} của nhân viên {txtMaNV.Text.Trim()} không?",
                    "Xác nhận sửa", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                if (confirm != DialogResult.OK)
                    return;
                currentAction = "Sua";

                txtMaKL.Enabled = false;
                txtMaNV.Enabled = false;
                dtpNgayKL.Enabled = true;

                btnThem.Enabled = false;
                btnXoa.Enabled = false;
                btnLuu.Enabled = true;
                var row = klBLL.LayThongTinTheoMa(txtMaKL.Text.Trim());
                if (row != null)
                {
                    txtNoiDung.Text = row["NoiDung"].ToString();
                    txtTienKL.Text = row["TienPhat"].ToString();
                }
            }
            else if (currentDataType == "KL")
            {
                if (string.IsNullOrWhiteSpace(txtMaKL.Text))
                {
                    MessageBox.Show("Vui lòng chọn loại kỉ luật cần sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Hỏi xác nhận
                DialogResult confirm = MessageBox.Show(
                    $"Bạn có chắc chắn muốn sửa loại kỉ luật {txtMaKL.Text.Trim()} không?",
                    "Xác nhận sửa", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

                if (confirm == DialogResult.OK)
                {
                    currentAction = "SuaKL"; 
                    txtMaKL.Enabled = false;
                    txtNoiDung.Enabled = true; 
                    txtTienKL.Enabled = true;
                    txtMaNV.Enabled = false;
                    dtpNgayKL.Enabled = false;

                    btnThem.Enabled = false;
                    btnXoa.Enabled = false;
                    btnLuu.Enabled = true;

                    MessageBox.Show("Bạn có thể chỉnh sửa Nội dung và Tiền phạt, sau đó nhấn Lưu để cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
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
                if (currentAction == "Them")
                {
                    if (!ValidateKLNV())
                    {
                        MessageBox.Show("Vui lòng kiểm tra lại thông tin!", "Cảnh báo",
                                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    if (!klBLL.KiemTraTrungMa(maKL))
                    {
                        MessageBox.Show("Mã kỉ luật chưa tồn tại! Vui lòng thêm loại kỉ luật mới!", "Cảnh báo");
                        txtMaKL.Focus();
                        return;
                    }
                    if (klNVBLL.KiemTraTrung(maKL, maNV))
                    {
                        MessageBox.Show("Nhân viên đã có kỉ luật này!");
                        return;
                    }

                    klNVBLL.Them(maKL, maNV, ngayKL);
                    MessageBox.Show("Thêm kỉ luật cho nhân viên thành công!");
                }

                else if (currentAction == "Sua")
                {
                    if (!ValidateKLNV())
                        return;
                    klNVBLL.CapNhat(maKL, maNV, ngayKL);
                    MessageBox.Show("Cập nhật kỉ luật nhân viên thành công!");
                }
                else if (currentAction == "ThemND")
                {
                    if (!decimal.TryParse(txtTienKL.Text.Trim(), out decimal tienKL))
                    {
                        MessageBox.Show("Tiền kỉ luật phải là số!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    if (!ValidateKL())
                    {
                        MessageBox.Show("Vui lòng kiểm tra lại thông tin!", "Cảnh báo",
                                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    if (klBLL.KiemTraTrungMa(maKL))
                    {
                        MessageBox.Show("Mã kỉ luật đã tồn tại!", "Cảnh báo");
                        txtMaKL.Focus();
                        return;
                    }

                    klBLL.Them(maKL, noiDung, tienKL);
                    MessageBox.Show("Thêm loại kỉ luật mới thành công!");
                }
                else if (currentAction == "SuaKL")
                {
                    if (!decimal.TryParse(txtTienKL.Text.Trim(), out decimal tienKL))
                    {
                        MessageBox.Show("Tiền kỉ luật phải là số!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    if (!ValidateKL())
                    {
                        MessageBox.Show("Vui lòng kiểm tra lại thông tin!", "Cảnh báo",
                                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }


                    klBLL.CapNhat(maKL, noiDung, tienKL);
                    MessageBox.Show("Cập nhật loại kỉ luật thành công!");
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn Thêm hoặc Sửa trước khi Lưu!");
                    return;
                }

                HienThiDSKL();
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
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (currentDataType == "KLNV")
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
            else if (currentDataType == "KL")
            {
                if (dgvKL.CurrentRow == null) return;
                string maKiLuat = dgvKL.CurrentRow.Cells["MaKiLuat"].Value.ToString();

                if (MessageBox.Show($"Xóa loại khen thưởng {maKiLuat}?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    klBLL.Xoa(maKiLuat);
                    HienThiDSKL();
                    ClearForm();
                }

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

                var ketQua = dt.AsEnumerable()
                               .Where(row => row.Field<string>("MaNV").Equals(maNV, StringComparison.OrdinalIgnoreCase));

                if (ketQua.Any())
                {
                    dgvKiLuat.DataSource = ketQua.CopyToDataTable();
                    MessageBox.Show("Tìm thấy " + ketQua.Count() + " kết quả!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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


        //-------Lọc-----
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
                MessageBox.Show("Đã tải lại danh sách tất cả kỉ luật !", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách: " + ex.Message);
            }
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
        //validate
        private bool ValidateKL()
        {
            ePLoiValidate.Clear();
            bool ok = true;
            Regex regexMaKT = new Regex(@"^KL\d{2}$");

            if (string.IsNullOrWhiteSpace(txtMaKL.Text))
            {
                ePLoiValidate.SetError(txtMaKL, "Mã kỉ luật không được để trống!");
                ok = false;
            }
            else if (!regexMaKT.IsMatch(txtMaKL.Text.Trim()))
            {
                ePLoiValidate.SetError(txtMaKL, "Mã kỉ luật phải có dạng KL01, KL02 ...");
                ok = false;
            }
            if (string.IsNullOrWhiteSpace(txtNoiDung.Text))
            {
                ePLoiValidate.SetError(txtNoiDung, "Nội dung không được để trống!");
                ok = false;
            }
            decimal tien;
            if (!decimal.TryParse(txtTienKL.Text, out tien))
            {
                ePLoiValidate.SetError(txtTienKL, "Tiền kỉ luật phải là số!");
                ok = false;
            }
            else if (tien < 100000)
            {
                ePLoiValidate.SetError(txtTienKL, "Tiền kỉ luật phải >= 100,000!");
                ok = false;
            }

            return ok;
        }
        private bool ValidateKLNV()
        {
            ePLoiValidate.Clear();
            bool ok = true;
            Regex regexMaKT = new Regex(@"^KL\d{2}$");

            if (string.IsNullOrWhiteSpace(txtMaKL.Text))
            {
                ePLoiValidate.SetError(txtMaKL, "Mã kỉ luật không được để trống!");
                ok = false;
            }
            else if (!regexMaKT.IsMatch(txtMaKL.Text.Trim()))
            {
                ePLoiValidate.SetError(txtMaKL, "Mã kỉ luật phải có dạng KL01, KL02 ...");
                ok = false;
            }
            if (string.IsNullOrWhiteSpace(txtMaNV.Text))
            {
                ePLoiValidate.SetError(txtMaNV, "Mã nhân viên không được để trống!");
                ok = false;
            }
            else if (!nvBLL.KiemTraTonTai("MaNV", txtMaNV.Text.Trim()))
            {
                ePLoiValidate.SetError(txtMaNV, "Không tồn tại nhân viên có mã này!");
                ok = false;
            }
            if (dtpNgayKL.Value.Date > DateTime.Now.Date)
            {
                ePLoiValidate.SetError(dtpNgayKL, "Ngày kỉ luật không được lớn hơn ngày hôm nay!");
                ok = false;
            }
            return ok;
        }

        
    }

}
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
    public partial class frmQLTPKhen : Form
    {
        private KhenThuongBLL ktBLL = new KhenThuongBLL();
        private Khen_NhanVienBLL ktnvBLL = new Khen_NhanVienBLL();
        private NhanVienBLL nvBLL = new NhanVienBLL();

        private string currentAction = "";
        public frmQLTPKhen()
        {
            InitializeComponent();
        }

        private void frmQLTPKhen_Load(object sender, EventArgs e)
        {
            dgvKhenThuong.CellClick += dgvKhenThuong_CellClick;
            dgvKT.CellClick += dgvKT_CellClick;
            EnableForm(false);
            SetDefaultButtonState();

            hienThiDSKT();
            hienThiDSKT_NV();
        }
        private void EnableForm(bool enable)
        {
            txtMaKT.Enabled = enable;
            txtMaNV.Enabled = enable;
            txtNoiDung.Enabled = enable;
            dtpNgayKhen.Enabled = enable;
            txtTienKhen.Enabled = enable;
        }
        private void ClearForm()
        {
            txtMaKT.Clear();
            txtMaNV.Clear();
            dtpNgayKhen.Value = DateTime.Now;
            txtNoiDung.Clear();
            txtTienKhen.Clear();
        }
        private void SetDefaultButtonState()
        {
            btnThem.Enabled = true;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
            btnThoat.Enabled = true;
        }
        private void hienThiDSKT()
        {
            DataTable dt = ktBLL.LayDanhSach();
            dgvKT.DataSource = dt;

            dgvKT.Columns["MaKhenThuong"].HeaderText = "Mã khen thưởng";
            dgvKT.Columns["TienKhenThuong"].HeaderText = "Tiền khen thưởng";
            dgvKT.Columns["NoiDung"].HeaderText = "Nội dung";
            dgvKT.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void hienThiDSKT_NV()
        {
            DataTable dt = ktnvBLL.LayDanhSach();
            dgvKhenThuong.DataSource = dt;

            dgvKhenThuong.Columns["MaKhenThuong"].HeaderText = "Mã khen thưởng";
            dgvKhenThuong.Columns["NgayKhenThuong"].HeaderText = "Ngày khen thưởng";
            dgvKhenThuong.Columns["MaNV"].HeaderText = "Mã nhân viên";
            dgvKhenThuong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void dgvKhenThuong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                currentDataType = "KTNV";
                DataGridViewRow row = dgvKhenThuong.Rows[e.RowIndex];
                txtMaKT.Text = row.Cells["MaKhenThuong"].Value.ToString();
                txtMaNV.Text = row.Cells["MaNV"].Value.ToString();
                dtpNgayKhen.Value = Convert.ToDateTime(row.Cells["NgayKhenThuong"].Value);
            }
        }


        //
        private void btnThem_Click(object sender, EventArgs e)
        {
            currentAction = "Them";
            EnableForm(true);

            txtMaKT.Enabled = true;
            txtMaNV.Enabled = true;
            dtpNgayKhen.Enabled = true;

            txtNoiDung.Enabled = false;
            txtTienKhen.Enabled = false;

            ClearForm();
            txtMaKT.Focus();

            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnLuu.Enabled = true;
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (currentDataType == "KTNV")
            {
                if (string.IsNullOrWhiteSpace(txtMaKT.Text))
                {
                    MessageBox.Show("Vui lòng chọn khen thưởng cần sửa!", "Cảnh báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                DialogResult confirm = MessageBox.Show(
                    $"Bạn có chắc chắn muốn sửa khen thưởng {txtMaKT.Text.Trim()} của nhân viên {txtMaNV.Text.Trim()} không?",
                    "Xác nhận sửa", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                if (confirm != DialogResult.OK)
                    return;
                currentAction = "Sua";

                txtMaKT.Enabled = false;  
                txtNoiDung.ReadOnly = true;
                txtTienKhen.ReadOnly = true;

                txtMaNV.Enabled = false;
                dtpNgayKhen.Enabled = true;

                btnThem.Enabled = false;
                btnXoa.Enabled = false;
                btnLuu.Enabled = true;

                var row = ktBLL.LayThongTinTheoMa(txtMaKT.Text.Trim());
                if (row != null)
                {
                    txtNoiDung.Text = row["NoiDung"].ToString();
                    txtTienKhen.Text = row["TienKhenThuong"].ToString();
                }
            }
            else if (currentDataType == "KT")
            {
                if (string.IsNullOrWhiteSpace(txtMaKT.Text))
                {
                    MessageBox.Show("Vui lòng chọn loại khen thưởng cần sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult confirm = MessageBox.Show(
                    $"Bạn có chắc chắn muốn sửa loại khen thưởng {txtMaKT.Text.Trim()} không?",
                    "Xác nhận sửa", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                if (confirm == DialogResult.OK)
                {
                    currentAction = "SuaKT"; 
                    txtMaKT.Enabled = false; 
                    txtNoiDung.Enabled = true;  
                    txtTienKhen.Enabled = true;
                    txtMaNV.Enabled = false;
                    dtpNgayKhen.Enabled = false;

                    btnThem.Enabled = false;
                    btnXoa.Enabled = false;
                    btnLuu.Enabled = true;

                    MessageBox.Show("Bạn có thể chỉnh sửa Nội dung và Tiền khen thưởng, sau đó nhấn Lưu để cập nhật.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }


        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (currentDataType == "KTNV")
            {
                if (dgvKhenThuong.CurrentRow == null)
                {
                    MessageBox.Show("Vui lòng chọn bản ghi cần xóa!", "Thông báo");
                    return;
                }

                string maKT = dgvKhenThuong.CurrentRow.Cells["MaKhenThuong"].Value.ToString();
                string maNV = dgvKhenThuong.CurrentRow.Cells["MaNV"].Value.ToString();

                DialogResult confirm = MessageBox.Show(
                    $"Bạn có chắc muốn xóa khen thưởng {maKT} của nhân viên {maNV} không?",
                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    try
                    {
                        ktnvBLL.Xoa(maKT, maNV);

                        hienThiDSKT_NV();
                        ClearForm();
                        MessageBox.Show("Xóa khen thưởng thành công!");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi xóa: " + ex.Message);
                    }
                }
            }
            else if (currentDataType == "KT")
            {
                if (dgvKT.CurrentRow == null) return;
                string maKT = dgvKT.CurrentRow.Cells["MaKhenThuong"].Value.ToString();

                if (MessageBox.Show($"Xóa loại khen thưởng {maKT}?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    ktBLL.Xoa(maKT);
                    hienThiDSKT();
                    ClearForm();
                }

            }

        }
        private void btnThemNDKT_Click(object sender, EventArgs e)
        {
            currentAction = "ThemND";

            txtMaKT.Enabled = true;
            txtNoiDung.Enabled = true;
            txtTienKhen.Enabled = true;

            txtMaNV.Enabled = false;
            dtpNgayKhen.Enabled = false;

            ClearForm();
            txtMaKT.Focus();

        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                string maKT = txtMaKT.Text.Trim();
                string maNV = txtMaNV.Text.Trim();
                string noiDung = txtNoiDung.Text.Trim();
                DateTime ngayKT = dtpNgayKhen.Value;

                if (currentAction == "Them")
                {
                    if (!ValidateKTNV())
                    {
                        MessageBox.Show("Vui lòng kiểm tra lại thông tin!", "Cảnh báo",
                                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    if (!ktBLL.KiemTraTrungMa(maKT))
                    {
                        MessageBox.Show("Mã khen thưởng chưa tồn tại! Vui lòng thêm loại khen thưởng mới!", "Cảnh báo");
                        txtMaKT.Focus();
                        return;
                    }
                    if (ktnvBLL.KiemTraTrung(maKT, maNV))
                    {
                        MessageBox.Show("Nhân viên đã có khen thưởng này!");
                        return;
                    }

                    ktnvBLL.Them(maKT, maNV, ngayKT);
                    MessageBox.Show("Thêm khen thưởng cho nhân viên thành công!");
                }

                else if (currentAction == "Sua")
                {
                    if (!ValidateKTNV())
                        return;

                    ktnvBLL.Sua(maKT, maNV, ngayKT);
                    MessageBox.Show("Cập nhật khen thưởng nhân viên thành công!");
                }

                // Thêm Loại khen thưởng (NDKT)
                else if (currentAction == "ThemND")
                {
                    if (!decimal.TryParse(txtTienKhen.Text.Trim(), out decimal tienKT))
                    {
                        MessageBox.Show("Tiền khen thưởng phải là số!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    if (!ValidateKT())
                    {
                        MessageBox.Show("Vui lòng kiểm tra lại thông tin!", "Cảnh báo",
                                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    if (ktBLL.KiemTraTrungMa(maKT))
                    {
                        MessageBox.Show("Mã khen thưởng đã tồn tại!", "Cảnh báo");
                        txtMaKT.Focus();
                        return;
                    }

                    ktBLL.Them(maKT, noiDung, tienKT);
                    MessageBox.Show("Thêm loại khen thưởng mới thành công!");
                }

                else if (currentAction == "SuaKT")
                {
                    if (!decimal.TryParse(txtTienKhen.Text.Trim(), out decimal tienKT))
                    {
                        MessageBox.Show("Tiền khen thưởng phải là số!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    if (!ValidateKT())
                    {
                        MessageBox.Show("Vui lòng kiểm tra lại thông tin!", "Cảnh báo",
                                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    ktBLL.Sua(maKT, noiDung, tienKT);
                    MessageBox.Show("Cập nhật loại khen thưởng thành công!");
                }

                else
                {
                    MessageBox.Show("Vui lòng chọn Thêm hoặc Sửa trước khi Lưu!");
                    return;
                }
                hienThiDSKT();
                hienThiDSKT_NV();
                ClearForm();
                EnableForm(false);
                currentAction = "";
                btnThem.Enabled = true;
                btnSua.Enabled = true;
                btnXoa.Enabled = true;
            }
            catch (System.Data.SqlClient.SqlException sqlEx)
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("Lỗi SQL khi lưu:");
                foreach (System.Data.SqlClient.SqlError err in sqlEx.Errors)
                {
                    sb.AppendLine($"- Lỗi {err.Number}: {err.Message} (Line {err.LineNumber})");
                }
                MessageBox.Show(sb.ToString(), "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

                DataTable dt = ktnvBLL.LayDanhSach();

                var ketQua = dt.AsEnumerable()
                               .Where(row => row.Field<string>("MaNV").Equals(maNV, StringComparison.OrdinalIgnoreCase));

                if (ketQua.Any())
                {
                    dgvKhenThuong.DataSource = ketQua.CopyToDataTable();
                    MessageBox.Show("Tìm thấy " + ketQua.Count() + " kết quả!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    dgvKhenThuong.DataSource = null;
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

                DataTable dt = ktnvBLL.LayDanhSach();
                var ketQua = dt.AsEnumerable();

                if (thang > 0)
                    ketQua = ketQua.Where(row => ((DateTime)row["NgayKhenThuong"]).Month == thang);

                if (nam > 0)
                    ketQua = ketQua.Where(row => ((DateTime)row["NgayKhenThuong"]).Year == nam);

                if (ketQua.Any())
                {
                    MessageBox.Show("Tìm thấy " + ketQua.Count() + " kết quả!");
                    dgvKhenThuong.DataSource = ketQua.CopyToDataTable();
                }
                else
                {
                    dgvKhenThuong.DataSource = null;
                    MessageBox.Show("Không có kết quả phù hợp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lọc dữ liệu: " + ex.Message);
            }
        }

        private void btnXemDSKT_Click(object sender, EventArgs e)
        {
            try
            {
                hienThiDSKT_NV();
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
        //validate
        private bool ValidateKT()
        {
            ePLoiValidate.Clear();
            bool ok = true;
            Regex regexMaKT = new Regex(@"^KT\d{2}$");

            if (string.IsNullOrWhiteSpace(txtMaKT.Text))
            {
                ePLoiValidate.SetError(txtMaKT, "Mã khen thưởng không được để trống!");
                ok = false;
            }
            else if (!regexMaKT.IsMatch(txtMaKT.Text.Trim()))
            {
                ePLoiValidate.SetError(txtMaKT, "Mã khen thưởng phải có dạng KT01, KT02 ...");
                ok = false;
            }
            if (string.IsNullOrWhiteSpace(txtNoiDung.Text))
            {
                ePLoiValidate.SetError(txtNoiDung, "Nội dung không được để trống!");
                ok = false;
            }

            decimal tien;
            if (!decimal.TryParse(txtTienKhen.Text, out tien))
            {
                ePLoiValidate.SetError(txtTienKhen, "Tiền khen thưởng phải là số!");
                ok = false;
            }
            else if (tien < 100000)
            {
                ePLoiValidate.SetError(txtTienKhen, "Tiền khen thưởng phải >= 100,000!");
                ok = false;
            }

            return ok;
        }
        private bool ValidateKTNV()
        {
            ePLoiValidate.Clear();
            bool ok = true;
            Regex regexMaKT = new Regex(@"^KT\d{2}$");

            if (string.IsNullOrWhiteSpace(txtMaKT.Text))
            {
                ePLoiValidate.SetError(txtMaKT, "Mã khen thưởng không được để trống!");
                ok = false;
            }
            else if (!regexMaKT.IsMatch(txtMaKT.Text.Trim()))
            {
                ePLoiValidate.SetError(txtMaKT, "Mã khen thưởng phải có dạng KT01, KT02 ...");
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
            if (dtpNgayKhen.Value.Date > DateTime.Now.Date)
            {
                ePLoiValidate.SetError(dtpNgayKhen, "Ngày khen thưởng không được lớn hơn ngày hôm nay!");
                ok = false;
            }
            return ok;
        }

        private void txtMaKT_TextChanged(object sender, EventArgs e)
        {
            if (currentAction == "Them")
            {
                string maKT = txtMaKT.Text.Trim();
                if (maKT.Length >= 4) 
                {
                    var row = ktBLL.LayThongTinTheoMa(maKT);
                    if (row != null)
                    {
                        txtNoiDung.Text = row["NoiDung"].ToString();
                        txtTienKhen.Text = row["TienKhenThuong"].ToString();
                    }
                    else
                    {
                        txtNoiDung.Clear();
                        txtTienKhen.Clear();
                    }
                }
            }
        }
        private string currentDataType = "";
        private void dgvKT_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                currentDataType = "KT";
                DataGridViewRow row = dgvKT.Rows[e.RowIndex];
                txtMaKT.Text = row.Cells["MaKhenThuong"].Value.ToString();
                txtNoiDung.Text = row.Cells["NoiDung"].Value.ToString();
                txtTienKhen.Text = row.Cells["TienKhenThuong"].Value.ToString();
            }
        }


    }
}
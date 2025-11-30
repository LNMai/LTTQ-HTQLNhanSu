using Microsoft.Office.Interop.Excel;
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
using DataTable = System.Data.DataTable;
using Excel = Microsoft.Office.Interop.Excel;


namespace QUANLYNHANSU.GUI
{
    public partial class frmQLCDuLieuChamCong : Form
    {
        private LoaiCongBLL lcBll = new LoaiCongBLL();
        private LoaiCong_NhanVienBLL lcnvBll = new LoaiCong_NhanVienBLL();
        private NhanVienBLL nvBll = new NhanVienBLL();

        private string currentAction = "";
        public frmQLCDuLieuChamCong()
        {
            InitializeComponent();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void LoadLoaiCong()
        {
            DataTable dtLoaiCong = lcBll.LayDanhSach();
            if (dtLoaiCong != null && dtLoaiCong.Rows.Count > 0)
            {
                cbLoaiCong.DataSource = dtLoaiCong;
                cbLoaiCong.DisplayMember = "TenLoaiCong";  
                cbLoaiCong.ValueMember = "MaLoaiCong";     
                cbLoaiCong.SelectedIndex = -1;
            }
        }
        private void frmQLCDuLieuChamCong_Load(object sender, EventArgs e)
        {
            LoadDanhSach();
            EnableForm(false);
            txtMaNV.Enabled = true;
            txtTenNV.Enabled = false;
            dgvChamCong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChamCong.ReadOnly = true;
            LoadLoaiCong();
        }
        private void LoadDanhSach()
        {
            dgvChamCong.DataSource = lcnvBll.LayDanhSach();

            dgvChamCong.Columns["MaLoaiCong"].HeaderText = "Mã loại công";
            dgvChamCong.Columns["TenLoaiCong"].HeaderText = "Tên loại công";
            dgvChamCong.Columns["HeSo"].HeaderText = "Hệ số";
            dgvChamCong.Columns["MaNV"].HeaderText = "Mã nhân viên";
            dgvChamCong.Columns["NgayLam"].HeaderText = "Ngày làm";
            dgvChamCong.Columns["GioVao"].HeaderText = "Giờ vào";
            dgvChamCong.Columns["GioRa"].HeaderText = "Giờ ra";

        }
        private void EnableForm(bool enable)
        {
            txtMaNV.Enabled = enable;
            cbLoaiCong.Enabled = enable;
            dtpNgayChamCong.Enabled = enable;
            dtpGioVao.Enabled = enable;
            dtpGioRa.Enabled = enable;
        }
        private void ClearForm()
        {
            txtMaNV.Clear();

            txtTenNV.Clear();
            cbLoaiCong.SelectedIndex = -1;

            dtpNgayChamCong.Value = DateTime.Now;
            dtpGioVao.Value = DateTime.Now;
            dtpGioRa.Value = DateTime.Now;
        }
        private void dgvChamCong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvChamCong.Rows[e.RowIndex];

            cbLoaiCong.SelectedValue = row.Cells["MaLoaiCong"].Value.ToString();
            txtMaNV.Text = row.Cells["MaNV"].Value.ToString();
            txtTenNV.Text = nvBll.LayNhanVienTheoMa(txtMaNV.Text)?.Rows[0]["HoTen"].ToString();
            dtpNgayChamCong.Value = Convert.ToDateTime(row.Cells["NgayLam"].Value);
            dtpGioVao.Value = DateTime.Today.Add((TimeSpan)row.Cells["GioVao"].Value);
            dtpGioRa.Value = DateTime.Today.Add((TimeSpan)row.Cells["GioRa"].Value);
        }


        //--------Thêm, sửa, xóa---
        private void btnThem_Click(object sender, EventArgs e)
        {
            currentAction = "Them";
            EnableForm(true);
            ClearForm();

            txtMaNV.Enabled = true;
            cbLoaiCong.Enabled = true;

            btnXoa.Enabled = false;
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMaNV.Text.Trim() == "" || cbLoaiCong.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn dòng để sửa.");
                return;
            }

            DialogResult result = MessageBox.Show(
                    "Bạn có chắc chắn muốn sửa dữ liệu chấm công này không?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );
            if (result == DialogResult.No) return;

            currentAction = "Sua";
            EnableForm(true);

            txtMaNV.Enabled = false;
            cbLoaiCong.Enabled = false;

            btnThem.Enabled = false;
            btnXoa.Enabled = false;
        }
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!ValidateChamCong()) return;
            string maNV = txtMaNV.Text.Trim();
            string maLoai = cbLoaiCong.SelectedValue?.ToString();


            if (maNV == "" || maLoai == "")
            {
                MessageBox.Show("Mã NV và mã loại công không được để trống.");
                return;
            }

            DateTime ngay = dtpNgayChamCong.Value;
            TimeSpan gioVao = dtpGioVao.Value.TimeOfDay;
            TimeSpan gioRa = dtpGioRa.Value.TimeOfDay;


            if (currentAction == "Them")
            {
                if (!lcBll.KiemTraTonTai(maLoai))
                {
                    MessageBox.Show("Mã loại công không tồn tại.");
                    return;
                }

                if (lcnvBll.KiemTraTonTai(maLoai, maNV))
                {
                    MessageBox.Show("Dữ liệu chấm công này đã tồn tại.");
                    return;
                }

                lcnvBll.Them(maLoai, maNV, ngay, gioVao, gioRa);

                MessageBox.Show("Thêm thành công.");
            }
            else if (currentAction == "Sua")
            {

                lcnvBll.Sua(maLoai, maNV, ngay, gioVao, gioRa);
                MessageBox.Show("Cập nhật thành công.");
            }
            else
            {
                MessageBox.Show("Vui lòng chọn Thêm hoặc Sửa trước.");
                return;
            }

            LoadDanhSach();
            ClearForm();
            EnableForm(false);

            currentAction = "";
            btnThem.Enabled = true;
            btnXoa.Enabled = true;
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMaNV.Text.Trim() == "" || cbLoaiCong.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn dòng để xóa.");
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa?", "Xóa", MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            lcnvBll.Xoa(cbLoaiCong.Text.Trim(), txtMaNV.Text.Trim());
            LoadDanhSach();
            ClearForm();
        }

        //Validate-----
        private bool ValidateChamCong()
        {
            ePLoiValidate.Clear();
            bool ok = true;

            string maNV = txtMaNV.Text.Trim();
            string loaiCong = cbLoaiCong.Text.Trim();
            DateTime? ngayCham = dtpNgayChamCong.Value;
            TimeSpan gioVao = dtpGioVao.Value.TimeOfDay;
            TimeSpan gioRa = dtpGioRa.Value.TimeOfDay;

            if (string.IsNullOrEmpty(maNV))
            {
                ePLoiValidate.SetError(txtMaNV, "Mã nhân viên không được để trống!");
                ok = false;
            }
            else if (!lcnvBll.KiemTraNhanVienTonTai(maNV))
            {
                ePLoiValidate.SetError(txtMaNV, "Nhân viên này chưa tồn tại!");
                ok = false;
            }

            if (string.IsNullOrEmpty(loaiCong))
            {
                ePLoiValidate.SetError(cbLoaiCong, "Loại công không được để trống!");
                ok = false;
            }
            else if (!lcBll.KiemTraTonTai(cbLoaiCong.SelectedValue?.ToString()))
            {
                ePLoiValidate.SetError(cbLoaiCong, "Loại công này không tồn tại!");
                ok = false;
            }

            if (ngayCham == null)
            {
                ePLoiValidate.SetError(dtpNgayChamCong, "Ngày chấm công không được để trống!");
                ok = false;
            }

            
            if (gioVao == null)
            {
                ePLoiValidate.SetError(dtpGioVao, "Giờ vào không được để trống!");
                ok = false;
            }
            if (gioRa == null)
            {
                ePLoiValidate.SetError(dtpGioRa, "Giờ ra không được để trống!");
                ok = false;
            }
            else if (gioRa <= gioVao)
            {
                ePLoiValidate.SetError(dtpGioRa, "Giờ ra phải lớn hơn giờ vào!");
                ok = false;
            }

            return ok;
        }
        //-----XUất Excel------
        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = (DataTable)dgvChamCong.DataSource;
                if (dt == null || dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Excel.Application excelApp = new Excel.Application();
                excelApp.Visible = false;

                Excel.Workbook workbook = excelApp.Workbooks.Add(Type.Missing);
                Excel.Worksheet worksheet = workbook.ActiveSheet;
                worksheet.Name = "ChamCong";

                for (int i = 1; i <= dt.Columns.Count; i++)
                {
                    worksheet.Cells[1, i] = dt.Columns[i - 1].ColumnName;
                }

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    for (int j = 0; j < dt.Columns.Count; j++)
                    {
                        worksheet.Cells[i + 2, j + 1] = dt.Rows[i][j]?.ToString();
                    }
                }

                Excel.Range headerRange = worksheet.Range[worksheet.Cells[1, 1], worksheet.Cells[1, dt.Columns.Count]];
                headerRange.Font.Bold = true;
                worksheet.Columns.AutoFit();

                SaveFileDialog saveDialog = new SaveFileDialog
                {
                    Filter = "Excel files (*.xlsx)|*.xlsx",
                    FileName = "DuLieuChamCong.xlsx"
                };

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    workbook.SaveAs(saveDialog.FileName);
                    workbook.Close();
                    excelApp.Quit();

                    MessageBox.Show("Xuất Excel thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    System.Diagnostics.Process.Start(saveDialog.FileName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất Excel: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        //-------Lọc------
        private void btnXem_Click(object sender, EventArgs e)
        {
            string maNV = txtMaNV.Text.Trim();
            if (string.IsNullOrEmpty(maNV))
            {
                MessageBox.Show("Vui lòng nhập Mã nhân viên!",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                string tenNV =  lcnvBll.LayTenNhanVien(maNV);
                if (!string.IsNullOrEmpty(tenNV))
                {
                    txtTenNV.Text = tenNV;
                }
                else
                {
                    txtTenNV.Text = "";
                }

                txtTenNV.ReadOnly = true;

                DataTable dt = lcnvBll.LocCongNV(maNV);

                if (dt == null || dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy dữ liệu phù hợp!",
                                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dgvChamCong.DataSource = null;
                    return;
                }

                dgvChamCong.DataSource = dt;
                MessageBox.Show($"Đã tìm thấy {dt.Rows.Count} dòng dữ liệu phù hợp.",
                                "Kết quả", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lọc dữ liệu: " + ex.Message,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnLoc_Click(object sender, EventArgs e)
        {
            
            string ngay = txtNgay.Text.Trim();
            string thang = txtThang.Text.Trim();
            string nam = txtNam.Text.Trim();

            if ( string.IsNullOrEmpty(ngay) &&
                string.IsNullOrEmpty(thang) && string.IsNullOrEmpty(nam))
            {
                MessageBox.Show("Vui lòng nhập Mã nhân viên hoặc Ngày/Tháng/Năm để lọc!",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DataTable dt = lcnvBll.LocLoaiCongNV(ngay, thang, nam);

                if (dt == null || dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy dữ liệu phù hợp!",
                                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dgvChamCong.DataSource = null;
                    return;
                }

                dgvChamCong.DataSource = dt;

                dgvChamCong.Columns["MaLoaiCong"].HeaderText = "Mã loại công";
                dgvChamCong.Columns["MaNV"].HeaderText = "Mã nhân viên";
                dgvChamCong.Columns["NgayLam"].HeaderText = "Ngày làm";
                dgvChamCong.Columns["GioVao"].HeaderText = "Giờ vào";
                dgvChamCong.Columns["GioRa"].HeaderText = "Giờ ra";


                dgvChamCong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                MessageBox.Show($"Đã tìm thấy {dt.Rows.Count} dòng dữ liệu phù hợp.",
                                "Kết quả", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lọc dữ liệu: " + ex.Message,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXemBC_Click(object sender, EventArgs e)
        {
            LoadDanhSach();
            txtNgay.Clear();
            txtThang.Clear();
            txtNam.Clear();
        }

        
    }
}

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
using Excel = Microsoft.Office.Interop.Excel;


namespace QUANLYNHANSU.GUI
{
    public partial class frmQLLBangLuong : Form
    {
        private BangLuongBLL bll = new BangLuongBLL();
        private BangLuongDAL dal = new BangLuongDAL();
        public frmQLLBangLuong()
        {
            InitializeComponent();
        }
        private void frmQLLBangLuong_Load(object sender, EventArgs e)
        {
            cbThang.Enabled = false;
            cbNam.Enabled = false;
            hienThiBangLuong();
            btnTao.Enabled = false;
        }
        private void hienThiBangLuong()
        {
            dgvBangLuong.DataSource = bll.LayDanhSachBangLuong();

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
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string maNV = txtMaNV.Text.Trim();
            if (maNV == "")
            {
                MessageBox.Show("Vui lòng nhập mã nhân viên!");
                return;
            }
            DataTable dt = bll.LayBangLuongNhanVien(maNV);

            if (dt == null || dt.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy bảng lương cho nhân viên này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dgvBangLuong.DataSource = null;
                return;
            }
            MessageBox.Show("Đã hiển thị các bảng lương của nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            dgvBangLuong.DataSource = bll.LayBangLuongNhanVien(maNV);
        }

        private void bnTaoBL_Click(object sender, EventArgs e)
        {
            cbThang.Enabled = true;
            cbNam.Enabled = true;

            btnTao.Enabled = true;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnTao_Click(object sender, EventArgs e)
        {
            string maNV = txtMaNV.Text.Trim();
            int thang = int.Parse(cbThang.Text);
            int nam = int.Parse(cbNam.Text);

            bool thanhCong = bll.TaoBangLuong(maNV, thang, nam, out string thongBao);
            MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK,
                thanhCong ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (thanhCong)
            {
                dgvBangLuong.DataSource = bll.LayDanhSachBangLuong();
                cbThang.SelectedIndex = -1;
            }
        }


        private void btnXem_Click(object sender, EventArgs e)
        {
            dgvBangLuong.DataSource = bll.LayDanhSachBangLuong();
        }
        private bool ValidateBangLuong()
        {
            ePLoiValidate.Clear(); 
            bool ok = true;

            // Validate mã nhân viên
            string maNV = txtMaNV.Text.Trim();
            if (string.IsNullOrEmpty(maNV))
            {
                ePLoiValidate.SetError(txtMaNV, "Mã nhân viên không được để trống!");
                ok = false;
            }
            else
            {
                // Kiểm tra xem nhân viên có tồn tại
                BangLuongBLL bllCheck = new BangLuongBLL();
                string hoTen = bllCheck.LayHoTenNhanVien(maNV);
                if (string.IsNullOrEmpty(hoTen))
                {
                    ePLoiValidate.SetError(txtMaNV, "Nhân viên không tồn tại!");
                    ok = false;
                }
            }
            return ok;
        }
        private bool ValidateBL()
        {
            ePLoiValidate.Clear();
            bool ok = true;
            if (string.IsNullOrEmpty(cbThang.Text))
            {
                ePLoiValidate.SetError(cbThang, "Vui lòng chọn tháng!");
                ok = false;
            }

            // Validate năm
            if (string.IsNullOrEmpty(cbNam.Text))
            {
                ePLoiValidate.SetError(cbNam, "Vui lòng chọn năm!");
                ok = false;
            }
            return ok;
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = (DataTable)dgvBangLuong.DataSource;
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

                // Ghi tiêu đề cột
                for (int i = 1; i <= dt.Columns.Count; i++)
                {
                    worksheet.Cells[1, i] = dt.Columns[i - 1].ColumnName;
                }

                // Ghi dữ liệu
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    for (int j = 0; j < dt.Columns.Count; j++)
                    {
                        worksheet.Cells[i + 2, j + 1] = dt.Rows[i][j]?.ToString();
                    }
                }

                // Định dạng
                Excel.Range headerRange = worksheet.Range[worksheet.Cells[1, 1], worksheet.Cells[1, dt.Columns.Count]];
                headerRange.Font.Bold = true;
                worksheet.Columns.AutoFit();

                SaveFileDialog saveDialog = new SaveFileDialog
                {
                    Filter = "Excel files (*.xlsx)|*.xlsx",
                    FileName = "BangLuong.xlsx"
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
    }
}

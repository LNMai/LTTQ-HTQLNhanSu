using QUANLYNHANSU.BLL;
using QUANLYNHANSU.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QUANLYNHANSU.DAL
{
    public class LoaiCong_NhanVienDAL : DBConnection
    {

        private LoaiCongDAL lc = new LoaiCongDAL();
        public DataTable LayDanhSach()
        {
            string sql = "SELECT lcnv.MaloaiCong, lcnv.MaNV, lc.TenLoaiCong, lcnv.NgayLam, lcnv.GioVao, lcnv.GioRa, lc.HeSo  " +
                "FROM LoaiCong_NhanVien lcnv " +
                "JOIN LoaiCong lc ON lcnv.MaLoaiCong = lc.MaLoaiCong";
            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
        public DataTable LayBangCongTheoThangNam(string maNV, int thang, int nam)
        {
            string sql = @"
                    SELECT nv.MaNV, nv.HoTen, lcnv.NgayLam, lcnv.GioVao, lcnv.GioRa, 
                           lc.TenLoaiCong, lc.HeSo
                    FROM LoaiCong_NhanVien lcnv
                    INNER JOIN LoaiCong lc ON lc.MaLoaiCong = lcnv.MaLoaiCong
                    INNER JOIN NhanVien nv ON nv.MaNV = lcnv.MaNV
                    WHERE nv.MaNV = @maNV
                      AND MONTH(lcnv.NgayLam) = @thang
                      AND YEAR(lcnv.NgayLam) = @nam
                    ORDER BY lcnv.NgayLam ASC";

            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@maNV", maNV?.Trim() ?? string.Empty);
                cmd.Parameters.AddWithValue("@thang", thang);
                cmd.Parameters.AddWithValue("@nam", nam);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        public string LayNhanVienTheoMa(string maNV)
        {
            string sql = "SELECT HoTen FROM NhanVien WHERE MaNV = @MaNV";
            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@MaNV", maNV);
                con.Open();
                object result = cmd.ExecuteScalar();
                return result != null ? result.ToString() : null;
            }
        }
        // Kiểm tra nhân viên tồn tại trong bảng NhanVien
        public bool KiemTraNhanVienTonTai(string maNV)
        {
            if (string.IsNullOrEmpty(maNV))
                return false;

            string sql = "SELECT COUNT(*) FROM NhanVien WHERE MaNV = @MaNV";

            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaNV", maNV);

                if (conn.State != ConnectionState.Open)
                    conn.Open();

                int count = (int)cmd.ExecuteScalar();
                conn.Close();
                return count > 0;
            }
        }

        public bool KiemTraTonTai(string maLoaiCong, string maNV)
        {
            string sql = "SELECT COUNT(*) FROM LoaiCong_NhanVien WHERE MaLoaiCong = @MaLoaiCong AND MaNV = @MaNV";
            try
            {
                using (SqlConnection con = new SqlConnection(conn.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@MaLoaiCong", maLoaiCong);
                    cmd.Parameters.AddWithValue("@MaNV", maNV);

                    con.Open();
                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kiểm tra tồn tại bảng công: " + ex.Message);
                return false;
            }
        }
        //--
        private decimal LayHeSoCongTheoMa(string maLoaiCong)
        {
            try
            {
                string sql = "SELECT HeSo FROM LoaiCong WHERE MaLoaiCong = @MaLoaiCong";
                using (SqlConnection con = new SqlConnection(conn.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@MaLoaiCong", maLoaiCong);
                    con.Open();
                    object result = cmd.ExecuteScalar();
                    return result != null && result != DBNull.Value ? Convert.ToDecimal(result) : 1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy hệ số công: " + ex.Message);
                return 1;
            }
        }
        //-----Thêm, sửa, xóa-----
        public void Them(string maLoaiCong, string maNV, DateTime ngayLam, TimeSpan gioVao, TimeSpan gioRa)
        {
            decimal heSo = LayHeSoCongTheoMa(maLoaiCong);
            string sql = "INSERT INTO LoaiCong_NhanVien VALUES (@MaLoaiCong, @MaNV, @NgayLam, @GioVao, @GioRa)";
            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@MaLoaiCong", maLoaiCong);
                cmd.Parameters.AddWithValue("@MaNV", maNV);
                cmd.Parameters.AddWithValue("@NgayLam", ngayLam);
                cmd.Parameters.AddWithValue("@GioVao", gioVao);
                cmd.Parameters.AddWithValue("@GioRa", gioRa);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void XoaVaCapNhatLoaiCong(string maLoaiCong, string maNV)
        {
            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            {
                con.Open();

                // Xóa công
                string sqlDelete = "DELETE FROM LoaiCong_NhanVien WHERE MaLoaiCong = @MaLoaiCong AND MaNV = @MaNV";
                using (SqlCommand cmd = new SqlCommand(sqlDelete, con))
                {
                    cmd.Parameters.AddWithValue("@MaLoaiCong", maLoaiCong);
                    cmd.Parameters.AddWithValue("@MaNV", maNV);
                    cmd.ExecuteNonQuery();
                }

                string sqlCheck = "SELECT COUNT(*) FROM LoaiCong_NhanVien WHERE MaLoaiCong = @MaLoaiCong";
                using (SqlCommand cmd = new SqlCommand(sqlCheck, con))
                {
                    cmd.Parameters.AddWithValue("@MaLoaiCong", maLoaiCong);
                    int count = (int)cmd.ExecuteScalar();
                    if (count == 0)
                    {
                        lc.Xoa(maLoaiCong); 
                    }
                }
            }
        }

        public void Xoa(string maLoaiCong, string maNV)
        {

            string sql = "DELETE FROM LoaiCong_NhanVien WHERE MaLoaiCong = @MaLoaiCong AND MaNV = @MaNV";
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaLoaiCong", maLoaiCong);
                cmd.Parameters.AddWithValue("@MaNV", maNV);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void Xoa( string maNV)
        {

            string sql = "DELETE FROM LoaiCong_NhanVien WHERE MaNV = @MaNV";
            using (SqlConnection connection = new SqlConnection(conn.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@MaNV", maNV);

                connection.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Sua(string maLoaiCong, string maNV, DateTime ngayLam, TimeSpan gioVao, TimeSpan gioRa)
        {
            string sql = "UPDATE LoaiCong_NhanVien " +
                         "SET NgayLam = @NgayLam, GioVao = @GioVao, GioRa = @GioRa " +
                         "WHERE MaLoaiCong = @MaLoaiCong AND MaNV = @MaNV";
            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@NgayLam", ngayLam);
                cmd.Parameters.AddWithValue("@GioVao", gioVao);
                cmd.Parameters.AddWithValue("@GioRa", gioRa);
                cmd.Parameters.AddWithValue("@MaLoaiCong", maLoaiCong);
                cmd.Parameters.AddWithValue("@MaNV", maNV);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        //-----Lọc-----
        public DataTable LocCongNV(string maNV)
        {
            string sql = "SELECT * FROM LoaiCong_NhanVien WHERE 1=1";

            if (!string.IsNullOrEmpty(maNV))
                sql += " AND MaNV LIKE @MaNV";

            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                if (!string.IsNullOrEmpty(maNV))
                    cmd.Parameters.AddWithValue("@MaNV", "%" + maNV + "%");

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }
        public DataTable LocLoaiCongNV(string ngay, string thang, string nam)
        {
            string sql = "SELECT * FROM LoaiCong_NhanVien WHERE 1=1";

            
            if (!string.IsNullOrEmpty(ngay))
                sql += " AND DAY(NgayLam) = @Ngay";
            if (!string.IsNullOrEmpty(thang))
                sql += " AND MONTH(NgayLam) = @Thang";
            if (!string.IsNullOrEmpty(nam))
                sql += " AND YEAR(NgayLam) = @Nam";

            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                if (!string.IsNullOrEmpty(ngay))
                    cmd.Parameters.AddWithValue("@Ngay", ngay);
                if (!string.IsNullOrEmpty(thang))
                    cmd.Parameters.AddWithValue("@Thang", thang);
                if (!string.IsNullOrEmpty(nam))
                    cmd.Parameters.AddWithValue("@Nam", nam);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }
    }
}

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
    public class KiLuat_NhanVienDAL : DBConnection
    {
        public DataTable LayDanhSach()
        {
            string sql = @"
                SELECT nv.MaNV, kl.MaKiLuat, kl.NoiDung, nv.NgayKiLuat, kl.TienPhat
                FROM KiLuat_NhanVien nv
                JOIN KiLuat kl ON nv.MaKiLuat = kl.MaKiLuat";

            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
        public DataTable LayKiLuatTheoNV(string maNV)
        {
            string sql = "SELECT * FROM KiLuat_NhanVien WHERE MaNV = @MaNV";
            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@MaNV", maNV);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }
        public DataTable GetKiLuatByMaNV_ThangNam(string maNV, int thang, int nam)
        {
            DataTable dt = new DataTable();
            string query = @"
                SELECT kl.MaKiLuat, kl.NoiDung, kl.TienPhat, klnv.NgayKiLuat
                FROM KiLuat kl
                INNER JOIN KiLuat_NhanVien klnv ON kl.MaKiLuat = klnv.MaKiLuat
                WHERE klnv.MaNV = @MaNV 
                  AND MONTH(klnv.NgayKiLuat) = @Thang
                  AND YEAR(klnv.NgayKiLuat) = @Nam";

            try
            {
                using (SqlConnection con = new SqlConnection(conn.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@MaNV", SqlDbType.NVarChar).Value = maNV;
                    cmd.Parameters.Add("@Thang", SqlDbType.Int).Value = thang;
                    cmd.Parameters.Add("@Nam", SqlDbType.Int).Value = nam;

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy kỷ luật theo tháng/năm: " + ex.Message);
            }
            return dt;
        }
        public bool ThemKLNV(string maKL, string maNV, DateTime ngayKL)
        {
            string sql = "INSERT INTO KiLuat_NhanVien(MaKiLuat, MaNV, NgayKiLuat) VALUES(@MaKiLuat, @MaNV, @NgayKiLuat)";
            try
            {
                using (SqlConnection con = new SqlConnection(conn.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@MaKiLuat", maKL);
                    cmd.Parameters.AddWithValue("@MaNV", maNV);
                    cmd.Parameters.AddWithValue("@NgayKiLuat", ngayKL);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm chi tiết: " + ex.Message);
                return false;
            }
        }

        public void Xoa(string maKL, string maNV)
        {
            string sql = "DELETE FROM KiLuat_NhanVien WHERE MaKiLuat = @MaKiLuat AND MaNV = @MaNV";
            using (SqlConnection connection = new SqlConnection(conn.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@MaNV", maNV);
                cmd.Parameters.AddWithValue("@MaKiLuat", maKL);
                connection.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void Xoa(string maNV)
        {
            string sql = "DELETE FROM KiLuat_NhanVien WHERE MaNV = @MaNV";
            using (SqlConnection connection = new SqlConnection(conn.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@MaNV", maNV);

                connection.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public bool SuaChiTiet(string maKL, string maNV, DateTime ngayMoi)
        {
            string sql = "UPDATE KiLuat_NhanVien SET NgayKiLuat=@NgayMoi WHERE MaKiLuat=@MaKiLuat AND MaNV=@MaNV";
            try
            {
                using (SqlConnection con = new SqlConnection(conn.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@NgayMoi", ngayMoi);
                    cmd.Parameters.AddWithValue("@MaKiLuat", maKL);
                    cmd.Parameters.AddWithValue("@MaNV", maNV);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật chi tiết: " + ex.Message);
                return false;
            }
        }
        public bool TonTaiKiLuatNhanVien(string maKL, string maNV)
        {
            string sql = "SELECT COUNT(*) FROM KiLuat_NhanVien WHERE MaKiLuat = @MaKL AND MaNV = @MaNV";
            try
            {
                using (SqlConnection con = new SqlConnection(conn.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@MaKL", maKL);
                    cmd.Parameters.AddWithValue("@MaNV", maNV);

                    con.Open();
                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kiểm tra tồn tại: " + ex.Message);
                return false;
            }
        }

    }
}

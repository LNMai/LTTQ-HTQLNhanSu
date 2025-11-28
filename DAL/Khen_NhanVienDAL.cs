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
    public class KhenThuong_NhanVienDAL : DBConnection
    {
        public DataTable LayDanhSach()
        {
            string sql = "SELECT MaKhenThuong, MaNV, NgayKhenThuong FROM Khen_NhanVien";

            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
        public DataTable LayKhenThuongTheoNV(string maNV)
        {
            string sql = "SELECT * FROM Khen_NhanVien WHERE MaNV = @MaNV";
            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@MaNV", maNV);

                DataTable dt = new DataTable();
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
                return dt;
            }
        }
        
        public DataTable layKhenThuongTheoMaNV_ThangNam(string maNV, int thang, int nam)
        {
            string sql = @"
                    SELECT kt.MaKhenThuong, kt.NoiDung, kt.TienKhenThuong, knv.NgayKhenThuong
                    FROM KhenThuong kt
                    INNER JOIN Khen_NhanVien knv ON kt.MaKhenThuong = knv.MaKhenThuong
                    WHERE knv.MaNV = @MaNV 
                      AND MONTH(knv.NgayKhenThuong) = @Thang
                      AND YEAR(knv.NgayKhenThuong) = @Nam";

            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@MaNV", maNV);
                cmd.Parameters.AddWithValue("@Thang", thang);
                cmd.Parameters.AddWithValue("@Nam", nam);

                DataTable dt = new DataTable();
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
                return dt;
            }
        }

        //public bool Them(string maKT, string maNV, DateTime ngayKT)
        //{
        //    string sql = "INSERT INTO KhenThuong(MaKhenThuong, MaNV, NgayKhenThuong) VALUES(@MaKhenThuong, @MaNV, @NgayKhenThuong)";
        //    try
        //    {
        //        using (SqlConnection con = new SqlConnection(conn.ConnectionString))
        //        using (SqlCommand cmd = new SqlCommand(sql, con))
        //        {
        //            cmd.Parameters.AddWithValue("@MaKhenThuong", maKT);
        //            cmd.Parameters.AddWithValue("@MaNV", maNV);
        //            cmd.Parameters.AddWithValue("@NgayKhenThuong", ngayKT);

        //            con.Open();
        //            cmd.ExecuteNonQuery();
        //        }
        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Lỗi khi thêm: " + ex.Message);
        //        return false;
        //    }
        //}
        public bool Them(string maKT, string maNV, DateTime ngayKT)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(conn.ConnectionString))
                {
                    con.Open();

                    // Debug database đang kết nối
                    MessageBox.Show("DAL đang kết nối database: " + con.Database);

                    string sql = "INSERT INTO Khen_NhanVien (MaKhenThuong, MaNV, NgayKhenThuong) " +
                                 "VALUES(@MaKhenThuong, @MaNV, @NgayKhenThuong)";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@MaKhenThuong", maKT);
                        cmd.Parameters.AddWithValue("@MaNV", maNV);
                        cmd.Parameters.AddWithValue("@NgayKhenThuong", ngayKT);

                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi DAL: " + ex.Message);
                return false;
            }
        }


        public void Xoa(string maKT, string maNV)
        {
            string sql = "DELETE FROM Khen_NhanVien WHERE MaKhenThuong = @MaKhenThuong AND MaNV = @MaNV";
            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@MaKhenThuong", maKT);
                cmd.Parameters.AddWithValue("@MaNV", maNV);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void XoaTheoNV(string maNV)
        {
            string sql = "DELETE FROM Khen_NhanVien WHERE MaNV = @MaNV";
            using (SqlConnection connection = new SqlConnection(conn.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@MaNV", maNV);

                connection.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public bool Sua(string maKT, string maNV, DateTime ngayMoi)
        {
            string sql = "UPDATE Khen_NhanVien SET NgayKhenThuong=@NgayMoi " +
                         "WHERE MaKhenThuong=@MaKhenThuong AND MaNV=@MaNV";

            try
            {
                using (SqlConnection con = new SqlConnection(conn.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@NgayMoi", ngayMoi);
                    cmd.Parameters.AddWithValue("@MaKhenThuong", maKT);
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
        public bool TonTaiKhenNhanVien(string maKT, string maNV)
        {
            string sql = "SELECT COUNT(*) FROM Khen_NhanVien " +
                         "WHERE MaKhenThuong=@MaKT AND MaNV=@MaNV";

            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@MaKT", maKT);
                cmd.Parameters.AddWithValue("@MaNV", maNV);

                con.Open();
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }

    }
}

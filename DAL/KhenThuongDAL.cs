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
    public class KhenThuongDAL : DBConnection
    {
        public DataTable LayDanhSachKhenThuong()
        {
            string sql = "SELECT * FROM KhenThuong";
            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
        public bool Them(string maKhenThuong, string noiDung, decimal tienKhenThuong)
        {
            string sql = "INSERT INTO KhenThuong(MaKhenThuong, NoiDung, TienKhenThuong) VALUES(@MaKhenThuong, @NoiDung, @TienKhenThuong)";
            try
            {
                using (SqlConnection con = new SqlConnection(conn.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@MaKhenThuong", maKhenThuong);
                    cmd.Parameters.AddWithValue("@NoiDung", noiDung);
                    cmd.Parameters.AddWithValue("@TienKhenThuong", tienKhenThuong);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm: " + ex.Message);
                return false;
            }
        }
        public bool Sua(string maKhenThuong, string noiDung, decimal tienKT)
        {
            string sql = "UPDATE KhenThuong SET NoiDung=@NoiDung, TienKhenThuong=@TienKhenThuong WHERE MaKhenThuong=@MaKhenThuong";

            try
            {
                using (SqlConnection con = new SqlConnection(conn.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@MaKhenThuong", maKhenThuong);
                    cmd.Parameters.AddWithValue("@NoiDung", noiDung);
                    cmd.Parameters.AddWithValue("@TienKhenThuong", tienKT);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật: " + ex.Message);
                return false;
            }
        }
        public bool Xoa(string maKhenThuong)
        {
            string sql = "DELETE FROM KhenThuong WHERE MaKhenThuong=@MaKhenThuong";

            try
            {
                using (SqlConnection con = new SqlConnection(conn.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@MaKhenThuong", maKhenThuong);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa: " + ex.Message);
                return false;
            }
        }
        public bool TonTaiMaKhenThuong(string maKhenThuong)
        {
            string sql = "SELECT COUNT(*) FROM KhenThuong WHERE MaKhenThuong = @MaKhenThuong";
            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@MaKhenThuong", maKhenThuong);

                con.Open();
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }

        //public string LayMaKhenThuongLonNhat()
        //{
        //    string sql = "SELECT MAX(MaKhenThuong) FROM KhenThuong";
        //    using (SqlConnection con = new SqlConnection(conn.ConnectionString))
        //    using (SqlCommand cmd = new SqlCommand(sql, con))
        //    {
        //        con.Open();
        //        var result = cmd.ExecuteScalar();
        //        return result == DBNull.Value ? null : result.ToString();
        //    }
        //}

    }
}

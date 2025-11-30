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
    public class KiLuatDAL : DBConnection
    {
        public DataTable LayDanhSachKiLuat()
        {
            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            using (SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM KiLuat", con))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
        public bool Them(string maKiLuat, string noiDung, decimal tienPhat)
        {
            string sql = "INSERT INTO KiLuat(MaKiLuat, NoiDung, TienPhat) VALUES(@MaKiLuat, @NoiDung, @TienPhat)";
            try
            {
                using (SqlConnection con = new SqlConnection(conn.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@MaKiLuat", maKiLuat);
                    cmd.Parameters.AddWithValue("@NoiDung", noiDung);
                    cmd.Parameters.AddWithValue("@TienPhat", tienPhat);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm kỷ luật: " + ex.Message);
                return false;
            }
        }


        public bool  Sua(string maKiLuat, string noiDung, decimal soTien)
        {
            string sql = "UPDATE KiLuat SET NoiDung=@NoiDung, TienPhat=@TienPhat WHERE MaKiLuat=@MaKiLuat";
            try
            {
                using (SqlConnection con = new SqlConnection(conn.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@MaKiLuat", maKiLuat);
                    cmd.Parameters.AddWithValue("@NoiDung", noiDung);
                    cmd.Parameters.AddWithValue("@TienPhat", soTien);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật kỷ luật: " + ex.Message);
                return false;
            }
        }

        public bool Xoa(string maKiLuat)
        {
            string sql = "DELETE FROM KiLuat WHERE MaKiLuat=@MaKiLuat";
            try
            {
                using (SqlConnection con = new SqlConnection(conn.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@MaKiLuat", maKiLuat);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa kỷ luật: " + ex.Message);
                return false;
            }
        }
        public bool TonTaiMaKiLuat(string maKiLuat)
        {
            string sql = "SELECT COUNT(*) FROM KiLuat WHERE MaKiLuat = @MaKiLuat";
            try
            {
                using (SqlConnection con = new SqlConnection(conn.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@MaKiLuat", maKiLuat);
                    con.Open();
                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kiểm tra tồn tại kỷ luật: " + ex.Message);
                return false;
            }
        }
        public DataRow LayThongTinTheoMa(string maKT)
        {
            string sql = "SELECT * FROM KhenThuong WHERE MaKhenThuong = @MaKT";
            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            da.SelectCommand.Parameters.AddWithValue("@MaKT", maKT);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
                return dt.Rows[0];
            return null;
        }
    }
}

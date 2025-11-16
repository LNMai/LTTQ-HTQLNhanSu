using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QUANLYNHANSU.DAL
{
    public class LoaiCongDAL : DBConnection
    {
        public DataTable LayDanhSachLoaiCong()
        {
            string sql = "SELECT * FROM LoaiCong";
            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public bool KiemTraTonTai(string maLoaiCong)
        {
            if (string.IsNullOrEmpty(maLoaiCong))
                return false;

            string sql = "SELECT COUNT(*) FROM LoaiCong WHERE MaLoaiCong = @MaLoaiCong";
            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@MaLoaiCong", SqlDbType.NVarChar).Value = maLoaiCong.Trim();
                con.Open();
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }

        public void Them(string ma, string ten, decimal heSo)
        {
            string sql = "INSERT INTO LoaiCong VALUES(@Ma, @Ten, @HeSo)";
            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@Ma", ma);
                cmd.Parameters.AddWithValue("@Ten", ten);
                cmd.Parameters.AddWithValue("@HeSo", heSo);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void Sua(string ma, string ten, decimal heSo)
        {
            string sql = "UPDATE LoaiCong SET TenLoaiCong=@Ten, HeSo=@HeSo WHERE MaLoaiCong=@Ma";
            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@Ma", ma);
                cmd.Parameters.AddWithValue("@Ten", ten);
                cmd.Parameters.AddWithValue("@HeSo", heSo);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void Xoa(string ma)
        {
            string sql = "DELETE FROM LoaiCong WHERE MaLoaiCong=@Ma";
            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@Ma", ma);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}

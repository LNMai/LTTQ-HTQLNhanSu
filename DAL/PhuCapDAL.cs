using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QUANLYNHANSU.DAL
{
    public class PhuCapDAL : DBConnection
    {
        public DataTable LayDanhSachPhuCap()
        {
            string sql = "SELECT * FROM PhuCap";
            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
        public void Them(string maPC, string tenPC, decimal tienPC)
        {
            string sql = "INSERT INTO PhuCap (MaPhuCap, TenPhuCap, TienPhuCap) VALUES (@MaPC, @TenPC, @TienPC)";
            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@MaPC", SqlDbType.VarChar, 10).Value = maPC;
                cmd.Parameters.Add("@TenPC", SqlDbType.NVarChar, 100).Value = tenPC;
                cmd.Parameters.Add("@TienPC", SqlDbType.Decimal).Value = tienPC;

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Sua(string maPC, string tenPC, decimal tienPC)
        {
            string sql = "UPDATE PhuCap SET TenPhuCap=@TenPC, TienPhuCap=@TienPC WHERE MaPhuCap=@MaPC";
            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@MaPC", SqlDbType.VarChar, 10).Value = maPC;
                cmd.Parameters.Add("@TenPC", SqlDbType.NVarChar, 100).Value = tenPC;
                cmd.Parameters.Add("@TienPC", SqlDbType.Decimal).Value = tienPC;

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Xoa(string maPC)
        {
            string sql = "DELETE FROM PhuCap WHERE MaPhuCap=@MaPC";
            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@MaPC", SqlDbType.VarChar, 10).Value = maPC;

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}

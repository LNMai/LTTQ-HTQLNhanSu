using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QUANLYNHANSU.DAL
{
    public class TrinhDoDAL : DBConnection
    {
        public DataTable LayDanhSachTrinhDo()
        {
            string sql = "SELECT * FROM TrinhDo";
            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
        public void Them(string ma, string ten)
        {
            string sql = "INSERT INTO TrinhDo VALUES (@Ma, @Ten)";
            using (SqlConnection connection = new SqlConnection(conn.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@Ma", ma);
                cmd.Parameters.AddWithValue("@Ten", ten);

                connection.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Sua(string ma, string ten)
        {
            string sql = "UPDATE TrinhDo SET TenTrinhDo=@Ten WHERE MaTrinhDo=@Ma";
            using (SqlConnection connection = new SqlConnection(conn.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@Ma", ma);
                cmd.Parameters.AddWithValue("@Ten", ten);

                connection.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Xoa(string ma)
        {
            string sql = "DELETE FROM TrinhDo WHERE MaTrinhDo=@Ma";
            using (SqlConnection connection = new SqlConnection(conn.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@Ma", ma);

                connection.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}

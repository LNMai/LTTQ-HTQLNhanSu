using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QUANLYNHANSU.DAL
{
    public class PhongBanDAL : DBConnection
    {
        public DataTable LayDanhSachPhongBan()
        {
            string sql = "SELECT * FROM PhongBan";
            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
        public DataTable LayNhanVienTheoMaPhongBan(string ma)
        {
            DataTable dt = new DataTable();
            string sql = @"
                SELECT nv.MaNV, nv.HoTen, nv.MaPhong, pb.TenPhongBan
                FROM NhanVien nv
                INNER JOIN PhongBan pb ON nv.MaPhong = pb.MaPhongBan
                WHERE pb.MaPhongBan = @Ma";

            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Ma", ma);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }

            return dt;
        }
        public async Task<DataTable> LayNhanVienTheoMaPhongBanAsync(string maPB)
        {
            DataTable dt = new DataTable();
            string sql = @"
                SELECT nv.MaNV, nv.HoTen, nv.MaPhong, pb.TenPhongBan
                FROM NhanVien nv
                INNER JOIN PhongBan pb ON nv.MaPhong = pb.MaPhongBan
                WHERE pb.MaPhongBan = @MaPB";

            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaPB", SqlDbType.VarChar, 10).Value = maPB;
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    await Task.Run(() => da.Fill(dt));
                }
            }
            return dt;
        }
        public bool KiemTraTonTaiMa(string maPB)
        {
            string sql = "SELECT COUNT(*) FROM PhongBan WHERE MaPhongBan = @MaPB";
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaPB", SqlDbType.VarChar, 10).Value = maPB;
                if (conn.State != ConnectionState.Open) conn.Open();
                int count = (int)cmd.ExecuteScalar();
                conn.Close();
                return count > 0;
            }
        }

        public bool KiemTraTonTaiTen(string tenPB, string maPBHienTai = null)
        {
            string sql = "SELECT COUNT(*) FROM PhongBan WHERE TenPhongBan = @TenPB";
            if (!string.IsNullOrEmpty(maPBHienTai))
                sql += " AND MaPhongBan <> @MaPB";

            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@TenPB", SqlDbType.NVarChar, 50).Value = tenPB;
                if (!string.IsNullOrEmpty(maPBHienTai))
                    cmd.Parameters.Add("@MaPB", SqlDbType.VarChar, 10).Value = maPBHienTai;

                if (conn.State != ConnectionState.Open) conn.Open();
                int count = (int)cmd.ExecuteScalar();
                conn.Close();
                return count > 0;
            }
        }
        //Tạo mã phòng ban tự động tăng
        public string TaoMaPBTiepTheo()
        {
            const string sql = "SELECT TOP 1 MaPhongBan FROM PhongBan ORDER BY MaPhongBan DESC";
            using (SqlConnection connection = new SqlConnection(conn.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, connection))
            {
                if (conn.State != ConnectionState.Open)
                    connection.Open();

                object result = cmd.ExecuteScalar(); // Lấy mã PB lớn nhất

                if (result != null && result != DBNull.Value)
                {
                    string lastMa = result.ToString();   // Ví dụ: PB008
                    int number = int.Parse(lastMa.Substring(2)); // Lấy phần số -> 8
                    number++; // tăng lên 9
                    return "PB" + number.ToString("D2");  // PB009
                }
                else
                {
                    return "PB01"; // nếu chưa có phòng ban nào
                }
            }
        }


        public void Them(string ma, string ten, string truongPhong)
        {
            string sql = "INSERT INTO PhongBan (MaPhongBan, TenPhongBan, MaTruongPhong) VALUES (@Ma, @Ten, @Truong)";
            using (SqlConnection connection = new SqlConnection(conn.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@Ma", ma);
                cmd.Parameters.AddWithValue("@Ten", ten);
                cmd.Parameters.AddWithValue("@Truong", string.IsNullOrEmpty(truongPhong) ? DBNull.Value : (object)truongPhong);

                try
                {
                    if (conn.State != ConnectionState.Open)
                        connection.Open();

                    cmd.ExecuteNonQuery();
                }
                finally
                {
                    if (conn.State == ConnectionState.Open)
                        conn.Close();
                }
            }
        }

        public void Sua(string ma, string ten, string truongPhong)
        {
            string sql = "UPDATE PhongBan SET TenPhongBan=@Ten, MaTruongPhong=@Truong WHERE MaPhongBan=@Ma";
            using (SqlConnection connection = new SqlConnection(conn.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@Ma", ma);
                cmd.Parameters.AddWithValue("@Ten", ten);
                cmd.Parameters.AddWithValue("@Truong", string.IsNullOrEmpty(truongPhong) ? DBNull.Value : (object)truongPhong);

                try
                {
                    if (conn.State != ConnectionState.Open)
                        connection.Open();

                    cmd.ExecuteNonQuery();
                }
                finally
                {
                    if (conn.State == ConnectionState.Open)
                        conn.Close();
                }
            }
        }

        public void Xoa(string ma)
        {
            string sql = "DELETE FROM PhongBan WHERE MaPhongBan=@Ma";
            using (SqlConnection connection = new SqlConnection(conn.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@Ma", ma);

                try
                {
                    if (conn.State != ConnectionState.Open)
                        connection.Open();

                    cmd.ExecuteNonQuery();
                }
                finally
                {
                    if (conn.State == ConnectionState.Open)
                        conn.Close();
                }
            }
        }

    }
}

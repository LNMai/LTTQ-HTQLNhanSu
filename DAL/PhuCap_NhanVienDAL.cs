using QUANLYNHANSU.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace QUANLYNHANSU.DAL
{
    public class PhuCap_NhanVienDAL : DBConnection
    {
        public DataTable LayDanhSachPhuCapNhanVien()
        {
            string sql = @"
                        SELECT 
                            nv.MaNV, 
                            nv.HoTen, 
                            pc.MaPhuCap, 
                            pc.TenPhuCap
                        FROM PhuCap_NhanVien pcnv
                        INNER JOIN NhanVien nv ON pcnv.MaNV = nv.MaNV
                        INNER JOIN PhuCap pc ON pcnv.MaPhuCap = pc.MaPhuCap";

            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
        public DataTable LayNhanVienTheoMa(string mnv)
        {
            DataTable dt = new DataTable();
            if (string.IsNullOrEmpty(mnv))
                return dt;
            string sql = @"
                        SELECT
                            pcnv.MaNV, 
                            nv.HoTen, 
                            pcnv.MaPhuCap, 
                            pc.TenPhuCap, pc.TienPhuCap
                        FROM PhuCap_NhanVien pcnv
                        INNER JOIN NhanVien nv ON pcnv.MaNV = nv.MaNV
                        INNER JOIN PhuCap pc ON pcnv.MaPhuCap = pc.MaPhuCap
                        WHERE pcnv.MaNV = @mnv";
            
            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@mnv", SqlDbType.VarChar, 10).Value = mnv;
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        public string LayTenNV(string mnv)
        {
            string sql = "SELECT HoTen FROM NhanVien WHERE MaNV = @mnv";
            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@mnv", SqlDbType.VarChar, 10).Value = mnv;
                con.Open();
                object result = cmd.ExecuteScalar();
                return result?.ToString() ?? string.Empty;
            }
        }
        public void Them(string maPhuCap, string maNV)
        {
            string sql = "INSERT INTO PhuCap_NhanVien (MaPhuCap, MaNV) VALUES(@MaPhuCap, @MaNV)";
            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@MaPhuCap", SqlDbType.VarChar, 10).Value = maPhuCap;
                cmd.Parameters.Add("@MaNV", SqlDbType.VarChar, 10).Value = maNV;
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Xoa(string maPhuCap, string maNV)
        {
            string sql = "DELETE FROM PhuCap_NhanVien WHERE MaPhuCap=@MaPhuCap AND MaNV=@MaNV";
            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@MaPhuCap", SqlDbType.VarChar, 10).Value = maPhuCap;
                cmd.Parameters.Add("@MaNV", SqlDbType.VarChar, 10).Value = maNV;
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void Xoa(string maNV)
        {
            string sql = "DELETE FROM PhuCap_NhanVien WHERE MaNV=@MaNV";
            using (SqlConnection connection = new SqlConnection(conn.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@MaNV", maNV);

                connection.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}

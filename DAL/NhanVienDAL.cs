using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace QUANLYNHANSU.DAL
{
    public class NhanVienDAL : DBConnection
    {
        //-----Lấy NHÂN VIÊN-----
        public DataTable LayDanhSachNhanVien()
        {
            const string sql = "SELECT * FROM NhanVien";
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public DataTable LayNhanVienTheoMa(string maNV)
        {
            string sql = "SELECT * FROM NhanVien WHERE MaNV = @ma";

            using (SqlCommand cmd = new SqlCommand(sql, conn))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@ma", SqlDbType.VarChar, 10).Value = maNV;

                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
        public DataTable LayNhanVienTheoTenDangNhap(string tenDangNhap)
        {
            string sql = @"
                SELECT nv.*, td.TenTrinhDo, pb.TenPhongBan
                FROM NhanVien nv
                INNER JOIN TaiKhoan tk ON nv.MaNV = tk.MaNV
                LEFT JOIN TrinhDo td on td.MaTrinhDo = nv.MaTrinhDo
                LEFT JOIN PhongBan pb on pb.MaPhongBan = Nv.MaPhongBan
                WHERE tk.TenDangNhap = @TenDangNhap";

            using (SqlCommand cmd = new SqlCommand(sql, conn))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@TenDangNhap", SqlDbType.NVarChar, 50).Value = tenDangNhap;

                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
        public string LayMaNhanVienLonNhat()
        {
            string sql = "SELECT MAX(MaNV) FROM NhanVien";
            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                con.Open();
                var result = cmd.ExecuteScalar();
                return result == DBNull.Value ? null : result.ToString();
            }
        }

        //Kiẻmtra
        public bool KiemTraDuLieuLienQuan(string maNV)
        {
            string sql = @"
            SELECT 
                (SELECT COUNT(*) FROM TaiKhoan WHERE MaNV = @MaNV) +
                (SELECT COUNT(*) FROM BangLuong WHERE MaNV = @MaNV) +
                (SELECT COUNT(*) FROM LoaiCong_NhanVien WHERE MaNV = @MaNV) +
                (SELECT COUNT(*) FROM TangCa_NhanVien WHERE MaNV = @MaNV) +
                (SELECT COUNT(*) FROM PhuCap_NhanVien WHERE MaNV = @MaNV) +
                (SELECT COUNT(*) FROM Khen_NhanVien WHERE MaNV = @MaNV) +
                (SELECT COUNT(*) FROM KiLuat_NhanVien WHERE MaNV = @MaNV) 
            AS TotalCount;
            ";

            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@MaNV", maNV);
                con.Open();
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }
        public bool KiemTraTonTai(string column, string value)
        {
            string col = null;

            if (column == "SDT")
                col = "SDT";
            else if (column == "CCCD")
                col = "CCCD";
            else if (column == "Email")
                col = "Email";
            else if (column == "SoBaoHiemXaHoi")
                col = "SoBaoHiemXaHoi";
            else if (column == "MaNV")
                col = "MaNV";
            else
                throw new Exception("Tên cột không hợp lệ!");

            string sql = "SELECT COUNT(*) FROM NhanVien WHERE " + col + " = @Value";

            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@Value", value);
                con.Open();
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }

        public DataRow KiemTraDangNhap(string tenDangNhap, string matKhau)
        {
            string sql = "SELECT *" +
                " FROM NhanVien nv" +
                " INNER JOIN TaiKhoan tk on tk.MaNV = nv.MaNV" +
                " WHERE tk.TenDangNhap = @tenDangNhap AND tk.MatKhau = @matKhau";

            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@tenDangNhap", SqlDbType.NVarChar, 50).Value = tenDangNhap;
                cmd.Parameters.Add("@matKhau", SqlDbType.NVarChar, 50).Value = matKhau;

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt.Rows.Count > 0 ? dt.Rows[0] : null;
                }
            }
        }

        //-----THÊM, SỬA, XÓA-----
        public void Them(
            string ma, string ten, bool gioiTinh, DateTime ngaySinh, string sdt, string cccd,
            string diaChi, string email, string trangThai, string maPhong, string maTrinhDo,
            string chucVu, string soBH, decimal mucDong, string stk)
        {
            string sql = @"
                INSERT INTO NhanVien (MaNV, HoTen, GioiTinh, NgaySinh, SDT, CCCD, DiaChi, Email, TrangThai,
                                      MaPhongBan, MaTrinhDo, ChucVu, SoBaoHiemXaHoi, MucDong, SoTaiKhoan)
                VALUES (@Ma, @Ten, @GT, @NgaySinh, @SDT, @CCCD, @DiaChi, @Email, @TrangThai, 
                        @Phong, @TrinhDo, @ChucVu, @SoBH, @MucDong, @STK)";
            try
            {
                using (SqlConnection con = new SqlConnection(conn.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.Add("@Ma", SqlDbType.VarChar, 10).Value = ma.Trim();
                    cmd.Parameters.Add("@Ten", SqlDbType.NVarChar, 100).Value = ten;
                    cmd.Parameters.Add("@GT", SqlDbType.Bit).Value = gioiTinh;
                    cmd.Parameters.Add("@NgaySinh", SqlDbType.Date).Value = ngaySinh;
                    cmd.Parameters.Add("@SDT", SqlDbType.VarChar, 15).Value = sdt;
                    cmd.Parameters.Add("@CCCD", SqlDbType.VarChar, 12).Value = cccd;
                    cmd.Parameters.Add("@DiaChi", SqlDbType.NVarChar, 200).Value = diaChi;
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = email;
                    cmd.Parameters.Add("@TrangThai", SqlDbType.NVarChar, 50).Value = trangThai;
                    cmd.Parameters.Add("@Phong", SqlDbType.VarChar, 10).Value = maPhong;
                    cmd.Parameters.Add("@TrinhDo", SqlDbType.VarChar, 10).Value = maTrinhDo;
                    cmd.Parameters.Add("@ChucVu", SqlDbType.NVarChar, 50).Value = chucVu;
                    cmd.Parameters.Add("@SoBH", SqlDbType.VarChar, 20).Value = soBH;

                    var paramMucDong = cmd.Parameters.Add("@MucDong", SqlDbType.Decimal);
                    paramMucDong.Precision = 18;
                    paramMucDong.Scale = 2;
                    paramMucDong.Value = mucDong;

                    cmd.Parameters.Add("@STK", SqlDbType.VarChar, 20).Value = stk;

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("Lỗi SQL:");

                foreach (SqlError err in ex.Errors)
                {
                    sb.AppendLine($"- {err.Message}");
                }

                MessageBox.Show(sb.ToString(), "Lỗi chèn dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public void Sua(
            string ma, string ten, bool gioiTinh, DateTime ngaySinh, string sdt, string cccd,
            string diaChi, string email, string trangThai, string maPhong, string maTrinhDo,

            string chucVu, string soBH, decimal mucDong, string stk)

        {
            const string sql = @"
                UPDATE NhanVien SET 
                    HoTen=@Ten, GioiTinh=@GT, NgaySinh=@NgaySinh, SDT=@SDT, CCCD=@CCCD, 
                    DiaChi=@DiaChi, Email=@Email, TrangThai=@TrangThai, 
                    MaPhongBan=@Phong, MaTrinhDo=@TrinhDo, ChucVu=@ChucVu, 
                     SoBaoHiemXaHoi=@SoBH, MucDong=@MucDong, SoTaiKhoan=@STK

                WHERE MaNV=@Ma";
            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@Ma", SqlDbType.VarChar, 10).Value = ma.Trim();
                cmd.Parameters.Add("@Ten", SqlDbType.NVarChar, 100).Value = ten;
                cmd.Parameters.Add("@GT", SqlDbType.Bit).Value = gioiTinh;
                cmd.Parameters.Add("@NgaySinh", SqlDbType.Date).Value = ngaySinh;
                cmd.Parameters.Add("@SDT", SqlDbType.VarChar, 15).Value = sdt;
                cmd.Parameters.Add("@CCCD", SqlDbType.VarChar, 12).Value = cccd;
                cmd.Parameters.Add("@DiaChi", SqlDbType.NVarChar, 200).Value = diaChi;
                cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = email;
                cmd.Parameters.Add("@TrangThai", SqlDbType.NVarChar, 50).Value = trangThai;
                cmd.Parameters.Add("@Phong", SqlDbType.VarChar, 10).Value = maPhong;
                cmd.Parameters.Add("@TrinhDo", SqlDbType.VarChar, 10).Value = maTrinhDo;
                cmd.Parameters.Add("@ChucVu", SqlDbType.NVarChar, 50).Value = chucVu;
                cmd.Parameters.Add("@SoBH", SqlDbType.VarChar, 20).Value = soBH;
                var paramMucDong = cmd.Parameters.Add("@MucDong", SqlDbType.Decimal);
                paramMucDong.Precision = 18;
                paramMucDong.Scale = 2;
                paramMucDong.Value = mucDong;


                cmd.Parameters.Add("@STK", SqlDbType.VarChar, 20).Value = stk;

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void Xoa(string maNV)
        {

            string sql = "DELETE FROM NhanVien WHERE MaNV = @MaNV";

            using (SqlConnection connection = new SqlConnection(conn.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@MaNV", maNV);

                connection.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // -----Tim kiếm-----
        public DataTable TimKiem(string maNV, string hoTen)
        {
            string sql = "SELECT * FROM NhanVien WHERE 1=1";
            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = con;

                if (!string.IsNullOrWhiteSpace(maNV))
                {
                    sql += " AND MaNV LIKE '%' + @MaNV + '%'";
                    cmd.Parameters.Add("@MaNV", SqlDbType.VarChar, 10).Value = maNV.Trim();
                }

                if (!string.IsNullOrWhiteSpace(hoTen))
                {
                    sql += " AND HoTen LIKE N'%' + @HoTen + '%'";
                    cmd.Parameters.Add("@HoTen", SqlDbType.NVarChar, 100).Value = hoTen.Trim();
                }

                cmd.CommandText = sql;
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        //-----LỌC-----
        public DataTable LocTheoTrinhDo(string tenTrinhDo)
        {
            const string sql = @"
                SELECT nv.* 
                FROM NhanVien nv
                INNER JOIN TrinhDo td ON nv.MaTrinhDo = td.MaTrinhDo
                WHERE td.TenTrinhDo = @TenTrinhDo";
            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@TenTrinhDo", SqlDbType.NVarChar, 100).Value = tenTrinhDo;
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }
        public DataTable LocTheoGioiTinh(string gioiTinh)
        {
            int gt = gioiTinh == "Nam" ? 1 : 0;

            string sql = "SELECT * FROM NhanVien WHERE GioiTinh = @gioiTinh";
            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@GioiTinh", SqlDbType.Bit).Value = gt;
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }
        public DataTable LayDanhSachChucVu()
        {
            string sql = "SELECT DISTINCT ChucVu FROM NhanVien WHERE ChucVu IS NOT NULL AND LTRIM(RTRIM(ChucVu)) <> ''";
            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
        public DataTable LocTheoChucVu(string chucVu)
        {
            string sql = "SELECT * FROM NhanVien WHERE ChucVu LIKE '%' + @chucVu + '%'";
            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@ChucVu", SqlDbType.NVarChar, 50).Value = chucVu;
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        public DataTable LayNhanVienTheoPhongBan(string maPhong)
        {
            string sql = "SELECT * FROM NhanVien WHERE MaPhongBan = @MaPhongBan";
            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@MaPhongBan", SqlDbType.VarChar, 10).Value = maPhong;
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }
        public DataTable LocTheoTrangThai(string trangThai)
        {
            string sql = "SELECT * FROM NhanVien WHERE TrangThai = @trangThai";
            using (SqlConnection con = new SqlConnection(conn.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@TrangThai", SqlDbType.NVarChar, 50).Value = trangThai;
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

using QUANLYNHANSU.DAL;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QUANLYNHANSU.BLL
{
    public class HopDongBLL
    {
        private HopDongDAL dal = new HopDongDAL();

        public DataTable LayDanhSach() => dal.LayDanhSachHopDong();
        public DataTable LayHopDong(string tenDangNhap)
        {
            return dal.LayHopDongTheoTenDangNhap(tenDangNhap);
        }

        public string TaoMaHD(string maNV, DateTime ngayBatDau, DateTime ngayKetThuc)
        {
            string maNVPart = maNV.Length >= 4
             ? maNV.Substring(maNV.Length - 4)
             : maNV.PadLeft(4, '0');

            string namBD = ngayBatDau.Year % 100 + "";
            string namKT = ngayKetThuc.Year % 100 + "";

            string maHD = $"HD{maNVPart}{namBD}{namKT}";

            return maHD;
        }


        public bool KiemTraHopDongTonTai(string maNV, DateTime ngayBatDau, DateTime ngayKetThuc, string maHDHienTai = null)
        {
            return dal.KiemTraHopDongTonTai(maNV, ngayBatDau, ngayKetThuc, maHDHienTai);
        }
        public bool KiemTraNhanVienTonTai(string maNV)
        {
            return dal.KiemTraNhanVienTonTai(maNV);
        }


        public void Them(string maHD, string thoiHan, DateTime ngayBD, DateTime ngayKT, string noiDung, string lanKi, float heSoLuong, decimal luongCB, string maNV)
        {
            dal.Them(maHD, thoiHan, ngayBD, ngayKT, noiDung, lanKi, heSoLuong, luongCB, maNV);
        }
        public void CapNhat(string maHD, string thoiHan, DateTime ngayBD, DateTime ngayKT, string noiDung, string lanKi, float heSoLuong, decimal luongCB, string maNV)
        {
            dal.Sua(maHD, thoiHan, ngayBD, ngayKT, noiDung, lanKi, heSoLuong, luongCB, maNV);

        }
        public bool Xoa(string maHD)
        {
            return dal.Xoa(maHD);
        }



        public DataTable TimKiemHopDong(string maHopDong, string maNV)
        {
            return dal.TimKiemHopDong(maHopDong, maNV);
        }
        public DataTable LayHopDongSapHetHan(int soNgay)
        {
            return dal.LayHopDongSapHetHan(soNgay);
        }

    }
}

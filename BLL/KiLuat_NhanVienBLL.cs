using QUANLYNHANSU.DAL;
using System;
using System.Data;

namespace QUANLYNHANSU.BLL
{
    public class KiLuat_NhanVienBLL
    {
        private KiLuat_NhanVienDAL dal = new KiLuat_NhanVienDAL();

        public DataTable LayDanhSach()
        {
            return dal.LayDanhSach();
        }
        public DataTable LayKLTheoMaNhanVien(string maNV)
        {
            return dal.LayKiLuatTheoNV(maNV);
        }
        public void Them(string maKL, string maNV, DateTime ngayKL)
        {
            dal.ThemKLNV(maKL, maNV, ngayKL);
        }
        public DataTable GetKiLuatByMaNV_ThangNam(string maNV, int thang, int nam)
        {
            return dal.GetKiLuatByMaNV_ThangNam(maNV, thang, nam);
        }
        public void CapNhat(string maKL, string maNV, DateTime ngayMoi)
        {
            dal.SuaChiTiet(maKL, maNV, ngayMoi);
        }

        public void Xoa(string maKL, string maNV)
        {
            dal.Xoa(maKL, maNV);
        }
        public bool KiemTraTrung(string maKL, string maNV)
        {
            return dal.TonTaiKiLuatNhanVien(maKL, maNV);
        }

    }
}

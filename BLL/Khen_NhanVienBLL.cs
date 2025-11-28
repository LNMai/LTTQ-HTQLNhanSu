using QUANLYNHANSU.DAL;
using System;
using System.Data;

namespace QUANLYNHANSU.BLL
{
    public class Khen_NhanVienBLL
    {
        private KhenThuong_NhanVienDAL dal = new KhenThuong_NhanVienDAL();

        public DataTable LayDanhSach()
        {
            return dal.LayDanhSach();
        }
        public DataTable LayKTTheoMaNhanVien(string maNV)
        {
            return dal.LayKhenThuongTheoNV(maNV);
        }
        public DataTable layKhenThuongTheoMaNV_ThangNam(string maNV, int thang, int nam)
        {
            return dal.layKhenThuongTheoMaNV_ThangNam(maNV, thang, nam);
        }
        
        public void Them(string maKhenThuong, string maNV, DateTime ngayKhenThuong)
        {
            dal.Them(maKhenThuong, maNV, ngayKhenThuong);
        }

        public void Sua(string maKhenThuong, string maNV, DateTime ngayMoi)
        {
            dal.Sua(maKhenThuong, maNV, ngayMoi);
        }

        public void Xoa(string makt, string mnv)
        {
            dal.Xoa(makt, mnv);
        }
        public void XoaTheoNV(string maNV)
        {
            dal.XoaTheoNV(maNV);
        }
        public bool KiemTraTrung(string maKhenThuong, string maNV)
        {
            return dal.TonTaiKhenNhanVien(maKhenThuong, maNV);
        }

    }
}

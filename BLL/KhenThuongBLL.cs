using QUANLYNHANSU.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QUANLYNHANSU.BLL
{
    public class KhenThuongBLL
    {
        private KhenThuongDAL dal = new KhenThuongDAL();

        public DataTable LayDanhSach()
        {
            return dal.LayDanhSachKhenThuong();
        }

        public void Them(string maKhenThuong, string noiDung, decimal soTien)
        {
            dal.Them(maKhenThuong, noiDung, soTien);
        }

        public void Sua(string maKhenThuong, string noiDung, decimal tienKT)
        {
            dal.Sua(maKhenThuong, noiDung, tienKT);
        }

        public void Xoa(string maKhenThuong)
        {
            dal.Xoa(maKhenThuong);
        }
        public bool KiemTraTrungMa(string maKhenThuong)
        {
            return dal.TonTaiMaKhenThuong(maKhenThuong);
        }
        //public string SinhMaKhenThuongMoi()
        //{
        //    string maxMa = dal.LayMaKhenThuongLonNhat(); 

        //    if (maxMa == null)
        //        return "KT0001";

        //    int number = int.Parse(maxMa.Substring(2));
        //    number++;
        //    return "KT" + number.ToString("D4");
        //}

    }
}

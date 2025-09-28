using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2312800_VCVinh_Desktop_Lab3
{
    public class SinhVien
    {
        public string MSSV { get; set; }
        public string HoTenLot { get; set; }
        public string Ten { get; set; }
        public bool GioiTinh { get; set; }
        public DateTime NgaySinh { get; set; }
        public string Lop { get; set; }
        public string SoCMND { get; set; }
        public string SoDT { get; set; }
        public string DiaChi { get; set; }
        public List<string> MHDK { get; set; }
        public SinhVien()
        {
            MHDK = new List<string>();
        }
        public SinhVien(string mssv, string hoTenLot, string ten, bool gioiTinh, DateTime ngaySinh, string lop, string soCMND, string soDT, string diaChi, List<string> mhdk)
        {
            MSSV = mssv;
            HoTenLot = hoTenLot;
            Ten = ten;
            GioiTinh = gioiTinh;
            NgaySinh = ngaySinh;
            Lop = lop;
            SoCMND = soCMND;
            SoDT = soDT;
            DiaChi = diaChi;
            MHDK = mhdk;
        }
    }
}

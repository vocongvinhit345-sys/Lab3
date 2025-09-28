using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2312800_VCVinh_Desktop_Lab3
{
    public delegate int SoSanh(object sv1, object sv2);
    public class QuanLySinhVien
    {
        public List<SinhVien> dssv;
        public QuanLySinhVien()
        {
            dssv = new List<SinhVien>();
        }
        public SinhVien this[int index]
        {
            get { return dssv[index]; }
            set { dssv[index] = value; }
        }
        public void DocFile(string filename)
        {
            string t;
            string[] s;
            SinhVien sv;
            using (StreamReader sr = new StreamReader(new FileStream(filename, FileMode.Open)))
            {
                while ((t = sr.ReadLine()) != null)
                {
                    s = t.Split('\t');
                    sv = new SinhVien();
                    sv.MSSV = s[0];
                    sv.HoTenLot = s[1];
                    sv.Ten = s[2];
                    sv.NgaySinh = DateTime.ParseExact(s[3], "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    sv.Lop = s[4];
                    sv.GioiTinh = false;
                    if (s[5] == "Nam")
                        sv.GioiTinh = true;
                    sv.SoCMND = s[6];
                    sv.SoDT = s[7];
                    sv.DiaChi = s[8];
                    string[] mhdk = s[9].Split(',');
                    foreach (string mh in mhdk)
                        sv.MHDK.Add(mh);
                    Them(sv);
                }
            }
        }
        public void GhiFile(string filename)
        {
            using (StreamWriter sw = new StreamWriter(new FileStream(filename, FileMode.Create)))
            {
                foreach (SinhVien sv in dssv)
                {
                    string mhdk = string.Join(",", sv.MHDK);
                    string dong = string.Join("\t",
                        sv.MSSV,
                        sv.HoTenLot,
                        sv.Ten,
                        sv.NgaySinh.ToString("dd/MM/yyyy"),
                        sv.Lop,
                        sv.GioiTinh ? "Nam" : "Nữ",
                        sv.SoCMND,
                        sv.SoDT,
                        sv.DiaChi,
                        mhdk
                    );
                    sw.WriteLine(dong);
                }
            }
        }
        public void Tim(object obj, SoSanh ss)
        {
            SinhVien svresult = null;
            foreach (SinhVien sv in dssv)
                if (ss(obj, sv) == 0)
                {
                    svresult = sv;
                    break;
                }
        }
        public bool Them(SinhVien sv)
        {
            if (!KiemTraMSSV(sv.MSSV))
            {
                dssv.Add(sv);
                return true;
            }
            return false;
        }
        public bool CapNhat(SinhVien sv, object obj, SoSanh ss)
        {
            bool kq = false;
            for (int i = 0; i < dssv.Count; i++)
                if (ss(obj, this[i]) == 0)
                {
                    this[i] = sv;
                    kq = true;
                    break;
                }
            return kq;
        }
        public void Xoa(object obj, SoSanh ss)
        {
            for (int i = dssv.Count - 1; i >= 0; i--)
                if (ss(obj, this[i]) == 0)
                    dssv.RemoveAt(i);
        }
        public bool KiemTraMSSV(string mssv)
        {
            bool kq = false;
            foreach (SinhVien sv in dssv)
                if (sv.MSSV == mssv)
                {
                    kq = true;
                    break;
                }
            return kq;
        }
    }
}

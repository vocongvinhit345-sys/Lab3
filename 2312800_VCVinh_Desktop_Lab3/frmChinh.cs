using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace _2312800_VCVinh_Desktop_Lab3
{
    public partial class frmChinh : Form
    {
        public QuanLySinhVien qlsv;
        public frmChinh()
        {
            InitializeComponent();
        }
        private int SoSanhTheoMa(object sv1, object sv2)
        {
            SinhVien sv = sv2 as SinhVien;
            return sv.MSSV.CompareTo(sv1);
        }
        private int SoSanhTheoTen(object sv1, object sv2)
        {
            SinhVien sv = sv2 as SinhVien;
            return sv.Ten.CompareTo(sv1);
        }
        private int SoSanhTheoLop(object sv1, object sv2)
        {
            SinhVien sv = sv2 as SinhVien;
            return sv.Lop.CompareTo(sv1);
        }
        private void ThemSV(SinhVien sv)
        { 
            ListViewItem lvitem = new ListViewItem(sv.MSSV);
            lvitem.SubItems.Add(sv.HoTenLot);
            lvitem.SubItems.Add(sv.Ten);
            lvitem.SubItems.Add(sv.NgaySinh.ToShortDateString());
            lvitem.SubItems.Add(sv.Lop);
            lvitem.SubItems.Add(sv.GioiTinh ? "Nam" : "Nữ");
            lvitem.SubItems.Add(sv.SoCMND);
            lvitem.SubItems.Add(sv.SoDT);
            lvitem.SubItems.Add(sv.DiaChi);
            lvitem.SubItems.Add(string.Join(",", sv.MHDK));
            lvDSSV.Items.Add(lvitem);
        }
        private void LoadListView()
        {
            lvDSSV.Items.Clear();
            foreach (SinhVien sv in qlsv.dssv)
                ThemSV(sv);
        }
        private SinhVien GetSinhVien()
        {
            SinhVien sv = new SinhVien();
            bool gt = true;
            List<string> mhdk = new List<string>();
            sv.MSSV = mtxtMSSV.Text;
            sv.HoTenLot = txtHoTenLot.Text;
            sv.Ten = txtTen.Text;
            if (rdNu.Checked)
                gt = false;
            sv.GioiTinh = gt;
            sv.NgaySinh = dtpNgaySinh.Value;
            sv.Lop = cboLop.Text;
            sv.SoCMND = mtxtCMND.Text;
            sv.SoDT = mtxtSDT.Text;
            sv.DiaChi = txtDiaChi.Text;
            for (int i = 0; i < chklbMHDK.Items.Count; i++)
                if (chklbMHDK.GetItemChecked(i))
                    mhdk.Add(chklbMHDK.Items[i].ToString());
            sv.MHDK = mhdk;
            return sv;
        }
        private SinhVien GetSinhVienLV(ListViewItem lvitem)
        {
            SinhVien sv = new SinhVien();
            bool gt = true;
            sv.MSSV = lvitem.SubItems[0].Text;
            sv.HoTenLot = lvitem.SubItems[1].Text;
            sv.Ten = lvitem.SubItems[2].Text;
            sv.NgaySinh = DateTime.Parse(lvitem.SubItems[3].Text);
            sv.Lop = lvitem.SubItems[4].Text;
            if (lvitem.SubItems[5].Text == "Nam")
                gt = true;
            else
                gt = false;
            sv.GioiTinh = gt;
            sv.SoCMND = lvitem.SubItems[6].Text;
            sv.SoDT = lvitem.SubItems[7].Text;
            sv.DiaChi = lvitem.SubItems[8].Text;
            string[] mhdk = lvitem.SubItems[9].Text.Split(',');
            foreach (string mh in mhdk)
                sv.MHDK.Add(mh);
            return sv;
        }
        private void ThietLapThongTin(SinhVien sv)
        {
            mtxtMSSV.Text = sv.MSSV;
            txtHoTenLot.Text = sv.HoTenLot;
            txtTen.Text = sv.Ten;
            if (sv.GioiTinh)
                rdNam.Checked = true;
            else
                rdNu.Checked = true;
            dtpNgaySinh.Value = sv.NgaySinh;
            cboLop.Text = sv.Lop;
            mtxtCMND.Text = sv.SoCMND;
            mtxtSDT.Text = sv.SoDT;
            txtDiaChi.Text = sv.DiaChi;
            for (int i = 0; i < chklbMHDK.Items.Count; i++)
                chklbMHDK.SetItemChecked(i, false);
            foreach (string mh in sv.MHDK)
                for (int i = 0; i < chklbMHDK.Items.Count; i++)
                    if (mh.CompareTo(chklbMHDK.Items[i]) == 0)
                        chklbMHDK.SetItemChecked(i, true);
        }
        private bool KiemTraNhapDuLieu()
        {
            bool check = false;
            for (int i = 0; i < chklbMHDK.Items.Count; i++)
                if (chklbMHDK.GetItemChecked(i))
                {
                    check = true;
                    break;
                }
            return !(mtxtMSSV.Text == "" || txtHoTenLot.Text == ""
                || txtTen.Text == "" || (!rdNam.Checked && !rdNu.Checked)
                || cboLop.Text == "" || mtxtCMND.Text == ""
                || mtxtSDT.Text == "" || txtDiaChi.Text == ""
                || !check);
        }
        private void btnThemMoi_Click_1(object sender, EventArgs e)
        {
            SinhVien sv = GetSinhVien();
            if (!KiemTraNhapDuLieu())
            {
                frmThongBao frm = new frmThongBao();
                frm.Them_CapNhat();
                frm.ShowDialog();
                return;
            }
            if (!qlsv.Them(sv))
            {
                frmThongBao frm = new frmThongBao();
                frm.MSSV();
                frm.ShowDialog();
                return;
            }
            ThemSV(sv);
            qlsv.GhiFile("dssv.txt");
        }

        private void btnTimKiem_Click_1(object sender, EventArgs e)
        {
            frmTimKiem frm = new frmTimKiem();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                var TimKiem = frm.TimKiem;
                lvDSSV.Items.Clear();
                foreach (SinhVien sv in qlsv.dssv)
                {
                    string duLieu;
                    if (TimKiem.DieuKien == "MSSV")
                        duLieu = sv.MSSV;
                    else if (TimKiem.DieuKien == "Tên")
                        duLieu = sv.Ten;
                    else
                        duLieu = sv.Lop;
                    if (TimKiem.DuLieu == duLieu)
                        ThemSV(sv);
                }
            }
        }

        private void btnCapNhat_Click_1(object sender, EventArgs e)
        {
            SinhVien sv = GetSinhVien();
            if (!KiemTraNhapDuLieu())
            {
                frmThongBao frm = new frmThongBao();
                frm.Them_CapNhat();
                frm.ShowDialog();
                return;
            }
            bool kq = qlsv.CapNhat(sv, sv.MSSV, SoSanhTheoMa);
            if (kq)
            {
                LoadListView();
                qlsv.GhiFile("dssv.txt");
            }
        }

        private void btnThoat_Click_1(object sender, EventArgs e)
        {
            frmThoat frm = new frmThoat();
            if (frm.ShowDialog() == DialogResult.Cancel)
                return;
            Application.Exit();
        }

        private void lvDSSV_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            int count = lvDSSV.SelectedItems.Count;
            if (count > 0)
            {
                ListViewItem lvitem = lvDSSV.SelectedItems[0];
                SinhVien sv = GetSinhVienLV(lvitem);
                ThietLapThongTin(sv);
            }
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void toolStripMenuItemXoa_Click(object sender, EventArgs e)
        {
            foreach (ListViewItem item in lvDSSV.Items)
                if (item.Checked)
                    qlsv.Xoa(item.SubItems[0].Text, SoSanhTheoMa);
            LoadListView();
            qlsv.GhiFile("dssv.txt");
        }

        private void frmChinh_Load_1(object sender, EventArgs e)
        {
            qlsv = new QuanLySinhVien();
            qlsv.DocFile("dssv.txt");
            LoadListView();
        }
    }
}

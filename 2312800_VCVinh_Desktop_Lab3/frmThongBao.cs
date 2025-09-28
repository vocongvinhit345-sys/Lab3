using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2312800_VCVinh_Desktop_Lab3
{
    public partial class frmThongBao : Form
    {
        public frmThongBao()
        {
            InitializeComponent();
        }
        public void Them_CapNhat()
        {
            lblThongBao.Text = "Bạn chưa nhập đầy đủ thông tin!";
        }
        public void MSSV()
        {
            lblThongBao.Text = "MSSV đã tồn tại!";
        }

        private void frmThongBao_Load(object sender, EventArgs e)
        {

        }
    }
}

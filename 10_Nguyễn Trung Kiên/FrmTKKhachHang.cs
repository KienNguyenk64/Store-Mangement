using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _10_Nguyễn_Trung_Kiên
{
    public partial class FrmTKKhachHang : Form
    {
        public FrmTKKhachHang()
        {
            InitializeComponent();
        }
        KETNOI_CSDL kn = new KETNOI_CSDL();
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void FrmTKKhachHang_Load(object sender, EventArgs e)
        {

        }

        private void btnTK_Click(object sender, EventArgs e)
        {
            DataTable dta = new DataTable();
            string Sql_tk = "Select * From KHACHANG Where TENKHACH like '" + txttenKH.Text + "'";
            dta = kn.Lay_DulieuBang(Sql_tk);
            dattk.DataSource = dta;
        }

        private void btnTHoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

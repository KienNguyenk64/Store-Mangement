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
    public partial class FrmTKTTPhieuXuat : Form
    {
        public FrmTKTTPhieuXuat()
        {
            InitializeComponent();
        }
        public void BangHANGHOA()
        {
            kn.KetNoi_Dulieu();
            string sql = "SELECT * FROM HANGHOA";
            DataTable dt = kn.Lay_DulieuBang(sql);
            cbMH.DataSource = dt;
            cbMH.DisplayMember = "MAHANG";
            cbMH.ValueMember = "MAHANG";
        }

        KETNOI_CSDL kn = new KETNOI_CSDL();
        private void cbMH_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void FrmTKTTPhieuXuat_Load(object sender, EventArgs e)
        {
            BangHANGHOA();  

        }

        private void btnTK_Click(object sender, EventArgs e)
        {
            DataTable dta2 = new DataTable();
            string ngay = dateNX.Value.ToString("yyyy-MM-dd");

            string sql_tk = "SELECT * FROM PHIEUXUAT WHERE " +
                            "MAKHACH = '" + cbMH.SelectedValue + "' AND " +
                            "NGAYXUAT = '" + ngay + "'";
            dta2 = kn.Lay_DulieuBang(sql_tk);
            dattkpx.DataSource = dta2;
        }
    }
}

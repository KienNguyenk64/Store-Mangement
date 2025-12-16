using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _10_Nguyễn_Trung_Kiên
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }
        KETNOI_CSDL kn = new KETNOI_CSDL();
        private void btndn_Click(object sender, EventArgs e)
        {
            kn.KetNoi_Dulieu();
            string s1 = txttk.Text;
            string s2 = txtmk.Text;
            string sql_login;
            sql_login = "Select TENDN, MATKHAU From DANGNHAP Where TENDN = '" + s1 + "' and MATKHAU = '" + s2 + "'";

            SqlCommand cmd = new SqlCommand(sql_login, kn.cnn);
            SqlDataReader docdulieu = cmd.ExecuteReader();

            if (docdulieu.Read() == true)
            {
                MessageBox.Show("Bạn đã đăng nhập thành công!");
                FrmMAIN Ft = new FrmMAIN();
                Ft.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Hãy kiểm tra lại thông tin đăng nhập!", "Thông báo");
            }
        }

        private void btnthoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

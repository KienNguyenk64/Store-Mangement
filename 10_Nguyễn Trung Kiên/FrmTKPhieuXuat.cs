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
    public partial class FrmTKPhieuXuat : Form
    {
        public FrmTKPhieuXuat()
        {
            InitializeComponent();
        }

        KETNOI_CSDL kn = new KETNOI_CSDL();

        public void BangPhieuXuat()
        {
            kn.KetNoi_Dulieu();
            string sql = "SELECT * FROM PHIEUXUAT";
            DataTable dt = kn.Lay_DulieuBang(sql);
            dat1.DataSource = dt;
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

        public void BangKHACHHANG()
        {
            kn.KetNoi_Dulieu();
            string sql = "SELECT * FROM KHACHANG";
            DataTable dt = kn.Lay_DulieuBang(sql);
            cbMK.DataSource = dt;
            cbMK.DisplayMember = "MAKHACH";
            cbMK.ValueMember = "MAKHACH";
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void FrmTKPhieuXuat_Load(object sender, EventArgs e)
        {
            BangPhieuXuat();
            BangKHACHHANG();
            BangHANGHOA();
        }

        private void HienThi_DuLieu()
        {
            txtSP.DataBindings.Clear();
            txtSP.DataBindings.Add("Text", dat1.DataSource, "SOLUONGXUAT");
        }
        private void btnTaomoi_Click(object sender, EventArgs e)
        {
            txtSLX.Text = "";
            txtTX.Text = "";
            txtSP.Text = "";
            cbMH.SelectedIndex = -1;
            cbMK.SelectedIndex = -1;
            txtSP.Focus();
        }

        private void btnthem_Click(object sender, EventArgs e)
        {
            string sql_them = "INSERT INTO PHIEUXUAT (SOPHIEU_X, MAHANG, MAKHACH, SL_XUAT, NGAYXUAT, TIEN_XUAT) " +
                              "VALUES ('" + txtSP.Text + "', '" + cbMH.SelectedValue + "', '" + cbMK.SelectedValue +
                              "', '" + txtSLX.Text + "', '" + dateNgayXuat.Value.ToString("yyyy-MM-dd") + "', '" + txtTX.Text + "')";
            //string sql_them = "INSERT INTO PHIEUXUAT (SOLUONGXUAT, THOIGIANXUAT, MAHANG, MAKHACH ) VALUES ('" + txtSP.Text + "', '" + txtTX.Text + "', '" + cbMH.SelectedValue.ToString() + "', '" + cbMK.SelectedValue.ToString() + "')";
            kn.ThucThi(sql_them);
            BangPhieuXuat();
            HienThi_DuLieu();
        }

        private void btnxoa_Click(object sender, EventArgs e)
        {
            String sql_xoa = "DELETE FROM PHIEUXUAT WHERE SOLUONGXUAT = '" + txtSP.Text + "'";
            kn.ThucThi(sql_xoa);
            BangPhieuXuat();
            HienThi_DuLieu();

        }

        private void btnsua_Click(object sender, EventArgs e)
        {
            string sql_sua = "UPDATE PHIEUXUAT SET " +
                 "MAHANG = '" + cbMH.SelectedValue + "', " +
                 "MAKHACH = '" + cbMK.SelectedValue + "', " +
                 "SL_XUAT = '" + txtSLX.Text + "', " +
                 "NGAYXUAT = '" + dateNgayXuat.Value.ToString("yyyy-MM-dd") + "' " +
                 "WHERE SOPHIEU_X = '" + txtSP.Text + "'";
            //String sql_sua = "UPDATE PHIEUXUAT SET THOIGIANXUAT = '" + txtTX.Text + "', MAHANG = '" + cbMH.SelectedValue.ToString() + "', MAKHACH = '" + cbMK.SelectedValue.ToString() + "' WHERE SOLUONGXUAT = '" + txtSP.Text + "'";
            kn.ThucThi(sql_sua);
            BangPhieuXuat();
        }
    }
}

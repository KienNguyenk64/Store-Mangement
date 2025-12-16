using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _10_Nguyễn_Trung_Kiên
{
    internal class KETNOI_CSDL
    {
        public SqlConnection cnn;
        public SqlCommand cmd;
        public DataTable dta;
        public SqlDataAdapter ada;
        string strKetNoi = @"Data Source=LAPTOP-ID4C7J4U\SQLEXPRESS;Initial Catalog=NGUYENTRUNGKIEN_A03;Integrated Security=True;Encrypt=false;TrustServerCertificate=True";
        public void KetNoi_Dulieu() // Kết nối với CSDL mà bạn đang muốn làm việc
        {
            //string strKetNoi = @"Data Source = MINHNGOCNEU; Initial Catalog = DOT1_QLSV; Integrated Security = True";
            cnn = new SqlConnection(strKetNoi);
            cnn.Open();
        }

        public void HuyKetNoi()
        {
            if (cnn.State == ConnectionState.Open)
                cnn.Close();
        }

        public DataTable Lay_DulieuBang(string Sql)
        {
            KetNoi_Dulieu();
            ada = new SqlDataAdapter(Sql, cnn);
            dta = new DataTable();
            ada.Fill(dta);
            return dta;
        }

        public void ThucThi(string sql)
        {
            KetNoi_Dulieu();
            cmd = new SqlCommand(sql, cnn);
            cmd.ExecuteNonQuery();
            HuyKetNoi();
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace ChickenGo
{
    public partial class qldangnhap : Form
    {
        public qldangnhap()
        {
            InitializeComponent();
        }

        private void btndangnhap_Click(object sender, EventArgs e)
        {
            try
            {
                string con_str = "Data Source=21AK22-COM\\QUANGHUNG ; Initial Catalog=Chicken Go; User ID=sa; Password=mea23052001;";
                SqlConnection conn = new SqlConnection(con_str);
                conn.Open();

                string taikhoan = txtmanv.Text;
                string matkhau = txtmatkhau.Text;
                string query = "select Count(*) from dbo.quanly where taikhoan = @taikhoan and matkhau = @matkhau";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.Add(new SqlParameter("@taikhoan", taikhoan));
                cmd.Parameters.Add(new SqlParameter("@matkhau", matkhau));
                int soluong = (int)cmd.ExecuteScalar();
                conn.Close();

                if (soluong == 1)
                {
                    this.Hide();
                    Trangchu form2 = new Trangchu();
                    form2.ShowDialog();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Tài khoản hoặc mật khẩu không đúng!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnthoat_Click(object sender, EventArgs e)
        {
            this.Hide();
            Dangnhap form2 = new Dangnhap();
            form2.ShowDialog();
            this.Close();
        }

        private void qldangnhap_Load(object sender, EventArgs e)
        {

        }
    }
}

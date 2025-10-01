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
    public partial class Dangnhap : Form
    {
        public Dangnhap()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        public void clearText()
        {
            txtmanv.Enabled = true;
            txtmatkhau.Enabled = true;


            txtmanv.Text = "";
            txtmatkhau.Text = "";
        }

        private void btndangnhap_Click(object sender, EventArgs e)
        {
            try
            {
                string con_str = "Data Source=21AK22-COM\\QUANGHUNG ; Initial Catalog=Chicken Go; User ID=sa; Password=mea23052001;";
                SqlConnection conn = new SqlConnection(con_str);
                conn.Open();

                string mnv = txtmanv.Text;
                string mk = txtmatkhau.Text;
                string query = "select Count(*) from dbo.nguoidung where manv = @manv and matkhau = @mk";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.Add(new SqlParameter("@manv", mnv));
                cmd.Parameters.Add(new SqlParameter("@mk", mk));
                int soluong = (int)cmd.ExecuteScalar();
                conn.Close();

                if (soluong == 1)
                {
                    this.Hide();
                    trangchunv form2 = new trangchunv();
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
            this.Close();
        }

        private void txtmanv_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Dangnhap_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            qldangnhap form3 = new qldangnhap();
            form3.ShowDialog();
            this.Close();
        }
    }

}


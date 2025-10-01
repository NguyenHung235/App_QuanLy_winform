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
    public partial class xoanv : Form
    {
        public xoanv()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            List<Models.qlnv> lst = new List<Models.qlnv>();
            try
            {
                string con_str = "Data Source=21AK22-COM\\QUANGHUNG ; Initial Catalog=Chicken Go; User ID=sa; Password=mea23052001;";
                SqlConnection conn = new SqlConnection(con_str);
                conn.Open();
                string TK = txttk.Text;
                string query = "Select * from dbo.qlnhanvien where manhanvien Like '%' + @manhanvien + '%'  ";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.Add(new SqlParameter("@manhanvien", TK));
                SqlDataReader rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    Models.qlnv obj = new Models.qlnv(rd);
                    lst.Add(obj);
                }
                conn.Close();
                dgvxtt.DataSource = lst;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void xoanv_Load(object sender, EventArgs e)
        {
            getData();
        }

        public void getData()
        {
            List<Models.qlnv> lst = new List<Models.qlnv>();
            try
            {
                string con_str = "Data Source=21AK22-COM\\QUANGHUNG ; Initial Catalog=Chicken Go; User ID=sa; Password=mea23052001;";
                SqlConnection conn = new SqlConnection(con_str);
                conn.Open();
                string query = "Select * from dbo.qlnhanvien";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    Models.qlnv obj = new Models.qlnv(rd);
                    lst.Add(obj);
                }
                conn.Close();
                dgvxtt.DataSource = lst;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }


        public void clearText()
        {
            txttk.Enabled = true;

            txttk.Text = "";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                string con_str = "Data Source=21AK22-COM\\QUANGHUNG ; Initial Catalog=Chicken Go; User ID=sa; Password=mea23052001;";
                SqlConnection conn = new SqlConnection(con_str);
                conn.Open();
                string manhanvien = txttk.Text;
                string Query = "Delete from dbo.qlnhanvien where manhanvien = @manhanvien";
                SqlCommand cmd = new SqlCommand(Query, conn);
                cmd.Parameters.Add(new SqlParameter("@manhanvien", manhanvien));
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Xóa thành công!");
                clearText();
                getData();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            getData();
            clearText();
        }
    }
}

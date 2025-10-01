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
    public partial class themmn : Form
    {
        public themmn()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void themmn_Load(object sender, EventArgs e)
        {
            getData();
        }

        public void getData()
        {
            List<Models.qltd> lst = new List<Models.qltd>();
            try
            {
                string con_str = "Data Source=21AK22-COM\\QUANGHUNG ; Initial Catalog=Chicken Go; User ID=sa; Password=mea23052001;";
                SqlConnection conn = new SqlConnection(con_str);
                conn.Open();
                string query = "Select * from dbo.qlthucdon";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    Models.qltd obj = new Models.qltd(rd);
                    lst.Add(obj);
                }
                conn.Close();
                dgvthemmn.DataSource = lst;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnthem_Click(object sender, EventArgs e)
        {
            try
            {
                string con_str = "Data Source=21AK22-COM\\QUANGHUNG ; Initial Catalog=Chicken Go; User ID=sa; Password=mea23052001;";
                SqlConnection conn = new SqlConnection(con_str);
                conn.Open();
                string mamn = txtmamn.Text;
                string tenmn = txttenmn.Text;
                int giatien = int.Parse(txtgiatien.Text);
                string Query = "insert into dbo.qlthucdon (mamn, tenmn, giatien)VaLUES(@mamn, @tenmn, @giatien)";
                SqlCommand cmd = new SqlCommand(Query, conn);
                cmd.Parameters.Add(new SqlParameter("@mamn", mamn));
                cmd.Parameters.Add(new SqlParameter("@tenmn", tenmn));
                cmd.Parameters.Add(new SqlParameter("@giatien", giatien));
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Thêm mới thành công!");
                getData();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnlm_Click(object sender, EventArgs e)
        {
            clearText();
            getData();
        }

        public void clearText()
        {
            txtmamn.Enabled = true;
            txttenmn.Enabled = true;
            txtgiatien.Enabled = true;

            txtmamn.Text = "";
            txttenmn.Text = "";
            txtgiatien.Text = "";
        }
    }
}

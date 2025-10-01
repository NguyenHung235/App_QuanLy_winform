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
    public partial class xoakh : Form
    {
        public xoakh()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        public void getData()
        {
            List<Models.qlkh> lst = new List<Models.qlkh>();
            try
            {
                string con_str = "Data Source=21AK22-COM\\QUANGHUNG ; Initial Catalog=Chicken Go; User ID=sa; Password=mea23052001;";
                SqlConnection conn = new SqlConnection(con_str);
                conn.Open();
                string query = "Select * from dbo.qlkhachhang";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    Models.qlkh obj = new Models.qlkh(rd);
                    lst.Add(obj);
                }
                conn.Close();
                dgvxoakh.DataSource = lst;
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
                string makh = txttk.Text;
                string Query = "Delete from dbo.qlkhachhang where makh = @makh";
                SqlCommand cmd = new SqlCommand(Query, conn);
                cmd.Parameters.Add(new SqlParameter("@makh", makh));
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

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dgvxoakh_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           
        }

        private void txttk_TextChanged(object sender, EventArgs e)
        {

        }

        private void btntimkiem_Click(object sender, EventArgs e)
        {
            List<Models.qlkh> lst = new List<Models.qlkh>();
            try
            {
                string con_str = "Data Source=21AK22-COM\\QUANGHUNG ; Initial Catalog=Chicken Go; User ID=sa; Password=mea23052001;";
                SqlConnection conn = new SqlConnection(con_str);
                conn.Open();
                string TK = txttk.Text;
                string query = "Select * from dbo.qlkhachhang where makh Like '%' + @TK + '%' or tenkh Like '%' + @TK + '%' or diachi Like '%' + @TK + '%' ";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.Add(new SqlParameter("@TK", TK));
                SqlDataReader rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    Models.qlkh obj = new Models.qlkh(rd);
                    lst.Add(obj);
                }
                conn.Close();
                dgvxoakh.DataSource = lst;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void xoakh_Load(object sender, EventArgs e)
        {
            getData();
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            clearText();
            getData();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }


    }
}

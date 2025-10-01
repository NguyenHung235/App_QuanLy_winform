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
    public partial class suakh : Form
    {
        public suakh()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public void clearText()
        {
            txtmakh.Enabled = true;
            txttenkh.Enabled = true;
            txtdiachi.Enabled = true;
            btnsua.Enabled = false;

            txtmakh.Text = "";
            txttenkh.Text = "";
            txtdiachi.Text = "";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            clearText();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int idx = e.RowIndex;
            if (idx >= 0)
            {
                txtmakh.Enabled = false;
                btnsua.Enabled = true;
                txtmakh.Text = dgvstt.Rows[idx].Cells["makh"].Value.ToString();
                txttenkh.Text = dgvstt.Rows[idx].Cells["tenkh"].Value.ToString();
                txtdiachi.Text = dgvstt.Rows[idx].Cells["diachi"].Value.ToString();
            }
        }

        private void suakh_Load(object sender, EventArgs e)
        {
            getData();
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
                dgvstt.DataSource = lst;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }



        private void btnsua_Click(object sender, EventArgs e)
        {
            try
            {
                string con_str = "Data Source=21AK22-COM\\QUANGHUNG ; Initial Catalog=Chicken Go; User ID=sa; Password=mea23052001;";
                SqlConnection conn = new SqlConnection(con_str);
                // Bước 2: Mở kết nối
                conn.Open();
                string Query = "Update dbo.qlkhachhang set tenkh = @tenkh,diachi = @diachi Where makh = @makh";
                // Bước 4: Thực thi truy vấn
                SqlCommand cmd = new SqlCommand(Query, conn);
                cmd.Parameters.AddWithValue("makh", txtmakh.Text);
                cmd.Parameters.AddWithValue("tenkh", txttenkh.Text);
                cmd.Parameters.AddWithValue("diachi", txtdiachi.Text);
                cmd.ExecuteNonQuery();
                // Bước 5: Đóng kết nối
                conn.Close();

                MessageBox.Show("Sửa thành công!");
                getData();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
    }
}

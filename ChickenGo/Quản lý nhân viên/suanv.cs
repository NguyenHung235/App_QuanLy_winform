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
    public partial class suanv : Form
    {
        public suanv()
        {
            InitializeComponent();
        }

        private void suanv_Load(object sender, EventArgs e)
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
                dgvstt.DataSource = lst;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void dgvstt_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int idx = e.RowIndex;
            if (idx >= 0)
            {
                txtmanv.Enabled = false;
                btnsua.Enabled = true;
                txtmanv.Text = dgvstt.Rows[idx].Cells["manhanvien"].Value.ToString();
                txttennv.Text = dgvstt.Rows[idx].Cells["tennv"].Value.ToString();
                txtns.Text = dgvstt.Rows[idx].Cells["namsinh"].Value.ToString();
                txtsdt.Text = dgvstt.Rows[idx].Cells["sdt"].Value.ToString();
                txtcv.Text = dgvstt.Rows[idx].Cells["chucvu"].Value.ToString();
                txtdc.Text = dgvstt.Rows[idx].Cells["diachi"].Value.ToString();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            getData();
            clearText();
        }

        public void clearText()
        {
            txtmanv.Enabled = true;
            txttennv.Enabled = true;
            txtcv.Enabled = true;
            txtsdt.Enabled = true;
            txtns.Enabled = true;
            txtdc.Enabled = true;
            btnsua.Enabled = false;

            txtmanv.Text = "";
            txtns.Text = "";
            txtsdt.Text = "";
            txtcv.Text = "";
            txtdc.Text = "";
            txttennv.Text = "";
        }

        private void btnsua_Click(object sender, EventArgs e)
        {
            try
            {
                string con_str = "Data Source=21AK22-COM\\QUANGHUNG ; Initial Catalog=Chicken Go; User ID=sa; Password=mea23052001;";
                SqlConnection conn = new SqlConnection(con_str);
                // Bước 2: Mở kết nối
                conn.Open();
                string Query = "Update dbo.qlnhanvien set tennv = @tennv, sdt = @sdt, chucvu = @chucvu, namsinh = @namsinh,diachi = @diachi Where manhanvien = @manhanvien";
                // Bước 4: Thực thi truy vấn
                SqlCommand cmd = new SqlCommand(Query, conn);
                cmd.Parameters.AddWithValue("manhanvien", txtmanv.Text);
                cmd.Parameters.AddWithValue("tennv", txttennv.Text);
                cmd.Parameters.AddWithValue("diachi", txtdc.Text);
                cmd.Parameters.AddWithValue("chucvu", txtcv.Text);
                cmd.Parameters.AddWithValue("sdt", txtsdt.Text);
                cmd.Parameters.AddWithValue("namsinh", txtns.Text);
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

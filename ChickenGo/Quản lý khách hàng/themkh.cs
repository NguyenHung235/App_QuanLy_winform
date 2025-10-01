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
    public partial class themkh : Form
    {
        public themkh()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void themkh_Load(object sender, EventArgs e)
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
                dgvthemkh.DataSource = lst;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }


        public void clearText()
        {
            txtmkh.Enabled = true;
            txttenkh.Enabled = true;
            txtdiachi.Enabled = true;
            btnthem.Enabled = true;

            txtmkh.Text = "";
            txttenkh.Text = "";
            txtdiachi.Text = "";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            clearText();
            getData();
        }

        private void btnthem_Click(object sender, EventArgs e)
        {
            try
            {
                string con_str = "Data Source=21AK22-COM\\QUANGHUNG ; Initial Catalog=Chicken Go; User ID=sa; Password=mea23052001;";
                SqlConnection conn = new SqlConnection(con_str);
                // Bước 2: Mở kết nối
                conn.Open();
                // Bước 3: Tạo truy vấn
                string makh = txtmkh.Text;
                string tenkh = txttenkh.Text;
                string diachi = txtdiachi.Text;
                string Query = "insert into dbo.qlkhachhang (makh, tenkh, diachi)VaLUES(@makh, @tenkh, @diachi)";
                // Bước 4: Thực thi truy vấn
                SqlCommand cmd = new SqlCommand(Query, conn);
                cmd.Parameters.Add(new SqlParameter("@makh", makh));
                cmd.Parameters.Add(new SqlParameter("@tenkh", tenkh));
                cmd.Parameters.Add(new SqlParameter("@diachi", diachi));
                cmd.ExecuteNonQuery();
                // Bước 5: Đóng kết nối
                conn.Close();

                MessageBox.Show("Thêm mới thành công!");
                getData();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
    }
}

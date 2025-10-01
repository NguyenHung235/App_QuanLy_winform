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
    public partial class themnv : Form
    {
        public themnv()
        {
            InitializeComponent();
        }

        private void dgvthemnv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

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
                dgvthemnv.DataSource = lst;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void themnv_Load(object sender, EventArgs e)
        {
            getData();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string con_str = "Data Source=21AK22-COM\\QUANGHUNG ; Initial Catalog=Chicken Go; User ID=sa; Password=mea23052001;";
                SqlConnection conn = new SqlConnection(con_str);
                // Bước 2: Mở kết nối
                conn.Open();
                // Bước 3: Tạo truy vấn
                string manhanvien = txtmanv.Text;
                string tennv = txttennv.Text;
                string chucvu = txtcv.Text;
                string diachi = txtdc.Text;
                int sdt = int.Parse(txtsdt.Text);
                int namsinh = int.Parse(txtns.Text);
                string Query = "insert into dbo.qlnhanvien (manhanvien, tennv, chucvu, diachi, sdt, namsinh)VaLUES(@manhanvien, @tennv, @chucvu, @diachi, @sdt, @namsinh)";
                // Bước 4: Thực thi truy vấn
                SqlCommand cmd = new SqlCommand(Query, conn);
                cmd.Parameters.Add(new SqlParameter("@manhanvien", manhanvien));
                cmd.Parameters.Add(new SqlParameter("@tennv", tennv));
                cmd.Parameters.Add(new SqlParameter("@chucvu", chucvu));
                cmd.Parameters.Add(new SqlParameter("@namsinh", namsinh));
                cmd.Parameters.Add(new SqlParameter("@sdt", sdt));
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
            btnthem.Enabled = true;

            txtmanv.Text = "";
            txtns.Text = "";
            txtsdt.Text = "";
            txtcv.Text = "";
            txtdc.Text = "";
            txttennv.Text = "";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

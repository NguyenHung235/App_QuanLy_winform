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
    public partial class themhd : Form
    {
        public themhd()
        {
            InitializeComponent();
        }

        private void dgvthemhd_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }


        public void getData()
        {
            List<Models.qlhd> lst = new List<Models.qlhd>();
            try
            {
                string con_str = "Data Source=21AK22-COM\\QUANGHUNG ; Initial Catalog=Chicken Go; User ID=sa; Password=mea23052001;";
                SqlConnection conn = new SqlConnection(con_str);
                conn.Open();
                string query = "Select * from dbo.qlhoadon";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    Models.qlhd obj = new Models.qlhd(rd);
                    lst.Add(obj);
                }
                conn.Close();
                dgvthemhd.DataSource = lst;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void themhd_Load(object sender, EventArgs e)
        {
            getData();
            getcmbmamn();
        }

        private void cmbmamn_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        public void getcmbmamn()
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
                cmbmamn.DataSource = lst;
                comboBox1.DataSource = lst;
                comboBox2.DataSource = lst;

                cmbmamn.DisplayMember = "mamn";
                comboBox1.ValueMember = "giatien";
                comboBox2.ValueMember = "tenmn";

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }


        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbmanv_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
                int soThuNhat = Convert.ToInt32(txtsl.Text);
                int soThuHai = Convert.ToInt32(comboBox1.Text);
                int Kq = soThuNhat * soThuHai;
                txttt.Text = Kq.ToString();
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void txtsl_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            clearText();
            getData();
        }

        public void clearText()
        {
            txttt.Enabled = true;
            txtsl.Enabled = true;
            txtmahd.Enabled = true;

            txtsl.Text = "0";
            txttt.Text = "0";
            txtmahd.Text = "";
        }

        public void clearText2()
        {
            txttt.Enabled = true;
            txtsl.Enabled = true;
            txtmahd.Enabled = true;
            txtmakh.Enabled = true;
            txthd.Enabled = true;

            txthd.Text = "";
            txtmakh.Text = "";
            txtsl.Text = "0";
            txttt.Text = "0";
            txtmahd.Text = "";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            inhd frm = new inhd();
            frm.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                string con_str = "Data Source=21AK22-COM\\QUANGHUNG ; Initial Catalog=Chicken Go; User ID=sa; Password=mea23052001;";
                SqlConnection conn = new SqlConnection(con_str);
                conn.Open();
                string hoadon = txthd.Text;
                string mahd = txtmahd.Text;
                string ngaylap = txtngaylap.Text;
                string makh = txtmakh.Text;
                string manv = txtmanv.Text;
                int tongtien = int.Parse(txttt.Text);
                int soluong = int.Parse(txtsl.Text);
                string mamn = cmbmamn.Text;

                string Query = "insert into dbo.qlhoadon (hoadon, mahd, ngaylap, makh, tongtien, soluong, manhanvien, mamn)VaLUES(@hoadon, @mahd, @ngaylap, @makh, @tongtien, @soluong, @manhanvien, @mamn)";
                SqlCommand cmd = new SqlCommand(Query, conn);
                cmd.Parameters.Add(new SqlParameter("@hoadon", hoadon));
                cmd.Parameters.Add(new SqlParameter("@mahd", mahd));
                cmd.Parameters.Add(new SqlParameter("@ngaylap", ngaylap));
                cmd.Parameters.Add(new SqlParameter("@makh", makh));
                cmd.Parameters.Add(new SqlParameter("@tongtien", tongtien));
                cmd.Parameters.Add(new SqlParameter("@soluong", soluong));
                cmd.Parameters.Add(new SqlParameter("@manhanvien", manv));
                cmd.Parameters.Add(new SqlParameter("@mamn", mamn));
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

        private void txtmnv_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            clearText2();
            getData();
        }
    }
}

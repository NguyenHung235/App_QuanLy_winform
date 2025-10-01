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
    public partial class xoahd : Form
    {
        public xoahd()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void xoahd_Load(object sender, EventArgs e)
        {
            getData();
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
                dgvxoahd.DataSource = lst;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            clearText();
            getData();
        }

        public void clearText()
        {
            txttk.Enabled = true;

            txttk.Text = "";
        }

        private void btntimkiem_Click(object sender, EventArgs e)
        {
            List<Models.qlhd> lst = new List<Models.qlhd>();
            try
            {
                string con_str = "Data Source=21AK22-COM\\QUANGHUNG ; Initial Catalog=Chicken Go; User ID=sa; Password=mea23052001;";
                SqlConnection conn = new SqlConnection(con_str);
                conn.Open();
                string TK = txttk.Text;
                string query = "Select * from dbo.qlhoadon where mahd Like '%' + @TK + '%' ";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.Add(new SqlParameter("@TK", TK));
                SqlDataReader rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    Models.qlhd obj = new Models.qlhd(rd);
                    lst.Add(obj);
                }
                conn.Close();
                dgvxoahd.DataSource = lst;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                string con_str = "Data Source=21AK22-COM\\QUANGHUNG ; Initial Catalog=Chicken Go; User ID=sa; Password=mea23052001;";
                SqlConnection conn = new SqlConnection(con_str);
                conn.Open();
                string mahd = txttk.Text;
                string Query = "Delete from dbo.qlhoadon where mahd = @mahd";
                SqlCommand cmd = new SqlCommand(Query, conn);
                cmd.Parameters.Add(new SqlParameter("@mahd", mahd));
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

        private void dgvxoahd_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}

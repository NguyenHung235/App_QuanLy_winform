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
    public partial class xoamn : Form
    {
        public xoamn()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void xoamn_Load(object sender, EventArgs e)
        {
            getData();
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
                dgvxtt.DataSource = lst;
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
                string mamn = txttk.Text;
                string Query = "Delete from dbo.qlthucdon where mamn = @mamn";
                SqlCommand cmd = new SqlCommand(Query, conn);
                cmd.Parameters.Add(new SqlParameter("@mamn", mamn));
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

        private void btntk_Click(object sender, EventArgs e)
        {
            List<Models.qltd> lst = new List<Models.qltd>();
            try
            {
                string con_str = "Data Source=21AK22-COM\\QUANGHUNG ; Initial Catalog=Chicken Go; User ID=sa; Password=mea23052001;";
                SqlConnection conn = new SqlConnection(con_str);
                conn.Open();
                string TK = txttk.Text;
                string query = "Select * from dbo.qlthucdon where mamn Like '%' + @mamn + '%'  ";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.Add(new SqlParameter("@mamn", TK));
                SqlDataReader rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    Models.qltd obj = new Models.qltd(rd);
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
    }
}

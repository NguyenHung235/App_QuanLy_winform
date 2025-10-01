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
    public partial class suamn : Form
    {
        public suamn()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void suamn_Load(object sender, EventArgs e)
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
                dgvstt.DataSource = lst;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string con_str = "Data Source=21AK22-COM\\QUANGHUNG ; Initial Catalog=Chicken Go; User ID=sa; Password=mea23052001;";
                SqlConnection conn = new SqlConnection(con_str);
                conn.Open();
                string Query = "Update dbo.qlthucdon set tenmn = @tenmn, giatien = @giatien Where mamn = @mamn";
                SqlCommand cmd = new SqlCommand(Query, conn);
                cmd.Parameters.AddWithValue("mamn", txtmamn.Text);
                cmd.Parameters.AddWithValue("tenmn", txttenmn.Text);
                cmd.Parameters.AddWithValue("giatien", txtgiatien.Text);
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Sửa thành công!");
                getData();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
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

        private void dgvstt_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int idx = e.RowIndex;
            if (idx >= 0)
            {
                txtmamn.Enabled = false;
                btnsua.Enabled = true;
                txtmamn.Text = dgvstt.Rows[idx].Cells["mamn"].Value.ToString();
                txttenmn.Text = dgvstt.Rows[idx].Cells["tenmn"].Value.ToString();
                txtgiatien.Text = dgvstt.Rows[idx].Cells["giatien"].Value.ToString();
            }
        }
    }
}

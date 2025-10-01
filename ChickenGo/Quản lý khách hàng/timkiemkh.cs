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
    public partial class timkiemkh : Form
    {
        public timkiemkh()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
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
                dgvtkkh.DataSource = lst;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void dgvtkkh_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void timkiemkh_Load(object sender, EventArgs e)
        {

        }
    }
}

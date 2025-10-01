using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ChickenGo
{
    public partial class trangchunv : Form
    {
        public trangchunv()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Dangnhap form2 = new Dangnhap();
            form2.ShowDialog();
            this.Close();
        }

        private void thêmHóaĐơnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            themhd frm = new themhd();
            frm.Show();
        }

        private void inHóaĐơnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            inhd frm = new inhd();
            frm.Show();
        }

        private void tìmKiếmHóaĐơnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            tkhd frm = new tkhd();
            frm.Show();
        }

        private void thêmKháchHàngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            themkh frm = new themkh();
            frm.Show();
        }

        private void xóaThôngTinToolStripMenuItem_Click(object sender, EventArgs e)
        {
            xoakh frm = new xoakh();
            frm.Show();
        }

        private void sửaThôngTinToolStripMenuItem_Click(object sender, EventArgs e)
        {
            suakh frm = new suakh();
            frm.Show();
        }

        private void tìmKiếmThôngTinToolStripMenuItem_Click(object sender, EventArgs e)
        {
            timkiemkh frm = new timkiemkh();
            frm.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            tkhd frm = new tkhd();
            frm.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            themhd frm = new themhd();
            frm.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            themkh frm = new themkh();
            frm.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            timkiemkh frm = new timkiemkh();
            frm.Show();
        }
    }
}

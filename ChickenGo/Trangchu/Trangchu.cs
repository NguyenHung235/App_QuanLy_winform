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
    public partial class Trangchu : Form
    {
        public Trangchu()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void thêmNhânViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            themnv frm = new themnv();
            frm.Show();
        }

        private void quảnLýKháchHàngToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void thêmMónĂnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            themmn frm = new themmn();
            frm.Show();
        }

        private void xóaMónĂnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            xoamn frm = new xoamn();
            frm.Show();
        }

        private void tìmKiếmMónĂnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            timkiemn frm = new timkiemn();
            frm.Show();
        }

        private void sửaMónĂnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            suamn frm = new suamn();
            frm.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            qldangnhap form2 = new qldangnhap();
            form2.ShowDialog();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Đã gửi thông báo lỗi");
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

        private void xóaNhânViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            xoanv frm = new xoanv();
            frm.Show();
        }

        private void sửaNhânViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            suanv frm = new suanv();
            frm.Show();
        }

        private void quảnLýNhânViênToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void xóaHóaĐơnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            xoahd frm = new xoahd();
            frm.Show();
        }

        private void Trangchu_Load(object sender, EventArgs e)
        {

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

        private void quảnLýHóaĐơnToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void quảnLýThựcĐơnToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}

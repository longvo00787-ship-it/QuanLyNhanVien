using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 frm = new Form2();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                ListViewItem item = new ListViewItem(frm.GiaTriMSNV);
                item.SubItems.Add(frm.GiaTriTenNV);
                item.SubItems.Add(frm.GiaTriLuongCB);
                listView1.Items.Add(item);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui long chon nhan vien can xoa!");
                return;
            }

            DialogResult rs = MessageBox.Show("Ban co chac chan muon xoa?", "Xac nhan", MessageBoxButtons.YesNo);
            if (rs == DialogResult.Yes)
            {
                listView1.Items.Remove(listView1.SelectedItems[0]);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui long chon nhan vien can sua!");
                return;
            }

            ListViewItem item = listView1.SelectedItems[0];
            string msnv = item.SubItems[0].Text;
            string ten = item.SubItems[1].Text;
            string luong = item.SubItems[2].Text;

            Form2 frm = new Form2(msnv, ten, luong, true);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                item.SubItems[0].Text = frm.GiaTriMSNV;
                item.SubItems[1].Text = frm.GiaTriTenNV;
                item.SubItems[2].Text = frm.GiaTriLuongCB;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {

            this.Close();
        }
    }
}

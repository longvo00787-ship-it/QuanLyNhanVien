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
    public partial class Form2 : Form
    {
        public string GiaTriMSNV
        {
            get { return MSNV.Text; }
            set { MSNV.Text = value; }
        }

        public string GiaTriTenNV
        {
            get { return TenNV.Text; }
            set { TenNV.Text = value; }
        }

        public string GiaTriLuongCB
        {
            get { return LuongCB.Text; }
            set { LuongCB.Text = value; }
        }

        public Form2()
        {
            InitializeComponent();
        }

        public Form2(string msnv, string ten, string luong, bool v)
        {
            InitializeComponent();
            MSNV.Text = msnv;
            TenNV.Text = ten;
            LuongCB.Text = luong;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void LuongCB_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(MSNV.Text) || string.IsNullOrWhiteSpace(TenNV.Text))
            {
                MessageBox.Show("Vui long nhap day du thong tin!");
                return;
            }
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}

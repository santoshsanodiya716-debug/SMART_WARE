using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SMART_WARE
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {

            foreach (Form child in this.MdiChildren)
            {
                child.Close();
            }
            Form1 t = new Form1();
            t.MdiParent = this;
            t.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            foreach (Form child in this.MdiChildren)
            {
                child.Close();
            }
            StockTransactions t = new StockTransactions();
            t.MdiParent = this;
            t.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            foreach (Form child in this.MdiChildren)
            {
                child.Close();
            }
            Suppliers s = new Suppliers();
            s.MdiParent = this;
            s.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            foreach (Form child in this.MdiChildren)
            {
                child.Close();
            }
            Product_Module Product = new Product_Module();
            Product.MdiParent = this;
            Product.Show();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

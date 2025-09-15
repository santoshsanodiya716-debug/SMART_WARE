using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace SMART_WARE
{
    public partial class Form1 : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\PROJECT_M7\SMART_WARE\SMARTDB.mdf;Integrated Security=True");
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "select * from Product_Table";
            cmd.ExecuteNonQuery();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            con.Close();

        }

        //private void button2_Click(object sender, EventArgs e)
        //{
        //    if (radioButton1.Checked)
        //    {
        //        SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Product_Table WHERE Quantity < 5", con);
        //        DataTable dt = new DataTable();
        //        da.Fill(dt);
        //        dataGridView1.DataSource = dt;
        //    }
        //    else if (radioButton2.Checked)
        //    {
        //        SqlDataAdapter da1 = new SqlDataAdapter("SELECT * FROM Product_Table WHERE Quantity > 5", con);
        //        DataTable dt1 = new DataTable();
        //        da1.Fill(dt1);
        //        dataGridView1.DataSource = dt1;
        //    }

        //}

        private void button3_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "select * from StockTransactions_Table";
            cmd.ExecuteNonQuery();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            con.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            string selectedFilter = comboBox1.Text;
            string query = "";

            if (selectedFilter == "Less than 5")
                query = "SELECT * FROM Product_Table WHERE Quanity < 5";
            else if (selectedFilter == "Less than 10")
                query = "SELECT * FROM Product_Table WHERE Quanity < 10";
            else if (selectedFilter == "Less than 20")
                query = "SELECT * FROM Product_Table WHERE Quanity < 20";
            else if (selectedFilter == "Greater than 25")
                query = "SELECT * FROM Product_Table WHERE Quanity > 25";
            else if (selectedFilter == "Greater than 30")
                query = "SELECT * FROM Product_Table WHERE Quanity > 30";
            else if (selectedFilter == "Greater than 40")
                query = "SELECT * FROM Product_Table WHERE Quanity > 40";
            else
            {
                MessageBox.Show("Please select a valid filter.");
                return;
            }

            SqlDataAdapter da = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }
    }
}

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
    public partial class Product_Module : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\PROJECT_M7\SMART_WARE\SMARTDB.mdf;Integrated Security=True");
        public Product_Module()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                textBox2.Text = row.Cells[0].Value.ToString();
                textBox1.Text = row.Cells[1].Value.ToString();
                comboBox2.Text = row.Cells[2].Value.ToString();

                textBox3.Text = row.Cells[3].Value.ToString();
                textBox4.Text = row.Cells[4].Value.ToString();
            }
            textBox1.Enabled = false;
        }

        private void Product_Module_Load(object sender, EventArgs e)
        {
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "insert into Product_Table values ('" + textBox2.Text + "','" + textBox1.Text + "', '" + comboBox2.Text + "', '" + textBox3.Text + "', '" + textBox4.Text + "')";
            cmd.ExecuteNonQuery();
            con.Close();
            //display_data();
            MessageBox.Show("Record Insert Successfully....!");
            display();
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox2.Focus();
            comboBox2.Text = "";

        }

        private void button2_Click(object sender, EventArgs e)
        {
            //Update
            //con.Open();
            //SqlCommand cmd = con.CreateCommand();
            //cmd.CommandType = CommandType.Text;
            //cmd.CommandText = "UPDATE Product_Table SET Price = '" + textBox3.Text + "', Quantity = '" + textBox4.Text + "', Category = '" + comboBox2.Text + "', [ProductName] = '" + textBox1.Text + "' WHERE [ProductId] = '" + textBox2.Text + "'";

            //con.Close();

            //MessageBox.Show("Record updated successfully!");
            //textBox1.Text = "";
            //textBox2.Text = "";
            //textBox3.Text = "";
            //textBox4.Text = "";
            //textBox2.Focus();
            //comboBox2.Text = "";




            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "UPDATE Product_Table SET Quanity = '" + textBox4.Text + "', Price = '" + textBox3.Text + "', Categrory = '" + comboBox2.Text + "', [ProductID] = '" + textBox2.Text + "' WHERE [ProductName] = '" + textBox1.Text + "'";
            cmd.ExecuteNonQuery();
            con.Close();
            display();
            MessageBox.Show("Record updated successfully!");


        }
        private void display()
        {
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "select * from Product_Table";
            cmd.ExecuteNonQuery();
            DataTable dt1 = new DataTable();
            SqlDataAdapter da1 = new SqlDataAdapter(cmd);
            da1.Fill(dt1);
            dataGridView1.DataSource = dt1;
            con.Close();
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox2.Focus();
            comboBox2.Text = "";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "delete from Product_Table where [ProductID] = '" + textBox2.Text + "'";
            cmd.ExecuteNonQuery();
            con.Close();
            //dispaly_data();
            MessageBox.Show("Record delete Successfully !!!");
           


        }

        private void button4_Click(object sender, EventArgs e)
        {
            display();
        }
    }

}
    

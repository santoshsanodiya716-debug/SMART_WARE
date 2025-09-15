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

namespace SMART_WARE
{
    public partial class StockTransactions : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\PROJECT_M7\SMART_WARE\SMARTDB.mdf;Integrated Security=True");
        public StockTransactions()
        {
            InitializeComponent();
        }

        private void StockTransactions_Load(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand CMD = con.CreateCommand();
            CMD.CommandType = CommandType.Text;
            CMD.CommandText = "Select ProductName from Product_Table";
            SqlDataReader reader = CMD.ExecuteReader();

            while (reader.Read())
            {
                comboBox1.Items.Add(reader["ProductName"].ToString());
            }

            con.Close();

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand CMD = con.CreateCommand();
            CMD.CommandType = CommandType.Text;
            CMD.CommandText = "Select Quanity from Product_Table where ProductName='" + comboBox1.SelectedItem.ToString() + "'";
            SqlDataReader reader = CMD.ExecuteReader();

            while (reader.Read())
            {
                //comboBox2.Items.Add(reader["ProductName"].ToString());
                textBox1.Text = reader["Quanity"].ToString();
            }

            con.Close();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string ProductName = comboBox1.Text;
            int CurrentStock = int.Parse(textBox1.Text);
            int InOutqnty = int.Parse(textBox2.Text);
            string TransactionType = comboBox2.Text;
            DateTime TransactionDate = dateTimePicker1.Value;

            int newStock = CurrentStock;

            if (TransactionType == "IN")
            {
                newStock = CurrentStock + InOutqnty;
            }
            else if (TransactionType == "OUT")
            {
                if (CurrentStock >= InOutqnty)
                {
                    newStock = CurrentStock - InOutqnty;
                }
                else
                {
                    MessageBox.Show("Not enough stock available!");
                }
            }

            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandText = "UPDATE Product_Table SET Quanity = '" + newStock + "' WHERE ProductName = '" + ProductName + "'";
            cmd.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Quantity Updated successfully!");


            con.Open();
            SqlCommand cmd1 = con.CreateCommand();
            cmd1.CommandType = CommandType.Text;
            cmd1.CommandText = "insert StockTransactions_Table Values('" + ProductName + "','" + newStock + "','" + InOutqnty + "','" + TransactionType + "','" + TransactionDate + "')";
            cmd1.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Record Saved in Trasanction");
            display();
        }

        private void display()
        {
            con.Open();
            SqlCommand CMD = con.CreateCommand();
            CMD.CommandType = CommandType.Text;
            CMD.CommandText = "SELECT * FROM StockTransactions_Table";
            SqlDataAdapter da = new SqlDataAdapter(CMD);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            con.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            comboBox1.Text = "";
            textBox1.Text = "";
            textBox2.Text = "";
            comboBox2.Text = "";
            dateTimePicker1.Text = "";
            comboBox1.Focus();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}


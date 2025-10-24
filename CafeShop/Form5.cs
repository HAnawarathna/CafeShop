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

namespace CafeShop
{
    public partial class Form5 : Form
    {
        private readonly string ConnStr =
            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\sanda\OneDrive\Documents\cafe.mdf;Integrated Security=True;Connect Timeout=30";

        public Form5()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form frm = new Form1();
            frm.Show();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form frm = new Form6();
            frm.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form frm = new Form7();
            frm.Show();
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            comboBox2.Items.Clear();
            comboBox2.Items.AddRange(new object[] { "Male", "Female", "Other" });
            comboBox2.SelectedIndex = 0;
            LoadCustomersData();
        }




        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // This is just a placeholder to fix designer error.
            // You can leave it empty or use it later if needed.
        }





        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form frm = new Form4();
            frm.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form frm = new Form3();
            frm.Show();
        }

        private void LoadCustomersData()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(
                    @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\sanda\OneDrive\Documents\cafe.mdf;Integrated Security=True;Connect Timeout=30"))
                {
                    con.Open();
                    string q = @"SELECT username AS [Username],
                                phone_no AS [Phone No],
                                nic AS [NIC],
                                gender AS [Gender],
                                date_reg AS [Date Registered]
                         FROM customers
                         ORDER BY date_reg DESC";

                    using (SqlDataAdapter da = new SqlDataAdapter(q, con))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dataGridView1.DataSource = dt;
                    }
                }

                // UI tweaks 
                dataGridView1.ReadOnly = true;
                dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
                dataGridView1.EnableHeadersVisualStyles = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load error: " + ex.Message);
            }
        }


        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {
            // Username = textBox1, Phone = textBox4, NIC = textBox2, Gender = comboBox2

            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox4.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(comboBox2.Text))
            {
                MessageBox.Show("Please fill Username, Phone, NIC, and Gender.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(
                    @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\sanda\OneDrive\Documents\cafe.mdf;Integrated Security=True;Connect Timeout=30"))
                {
                    con.Open();

                    string query = @"INSERT INTO customers (username, phone_no, nic, gender, date_reg)
                             VALUES (@u, @p, @n, @g, @d)";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@u", textBox1.Text.Trim());
                        cmd.Parameters.AddWithValue("@p", textBox4.Text.Trim());
                        cmd.Parameters.AddWithValue("@n", textBox2.Text.Trim());
                        cmd.Parameters.AddWithValue("@g", comboBox2.Text);
                        cmd.Parameters.AddWithValue("@d", DateTime.Today);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Customer Added Successfully!");
                LoadCustomersData();  // refresh the table
                button8_Click(null, null); // clear fields
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // CLEAR  (button8)
        private void button8_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";   // Username
            textBox4.Text = "";   // Phone No
            textBox2.Text = "";   // NIC
            if (comboBox2.Items.Count > 0) comboBox2.SelectedIndex = 0; // Gender/Status default
            textBox1.Focus();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            // Check if username or NIC is entered
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Please enter NIC to delete the customer.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(
                    @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\sanda\OneDrive\Documents\cafe.mdf;Integrated Security=True;Connect Timeout=30"))
                {
                    con.Open();

                    string query = "DELETE FROM customers WHERE nic = @n";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@n", textBox2.Text.Trim());
                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                            MessageBox.Show("Customer Deleted Successfully!");
                        else
                            MessageBox.Show("No customer found with this NIC.");
                    }
                }

                LoadCustomersData();   // refresh DataGridView
                button8_Click(null, null); // clear fields
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Please enter NIC to update the customer.");
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox4.Text) ||
                string.IsNullOrWhiteSpace(comboBox2.Text))
            {
                MessageBox.Show("Please fill Username, Phone, and Gender fields.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(
                    @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\sanda\OneDrive\Documents\cafe.mdf;Integrated Security=True;Connect Timeout=30"))
                {
                    con.Open();

                    string query = @"UPDATE customers 
                             SET username=@u, phone_no=@p, gender=@g 
                             WHERE nic=@n";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@u", textBox1.Text.Trim());
                        cmd.Parameters.AddWithValue("@p", textBox4.Text.Trim());
                        cmd.Parameters.AddWithValue("@g", comboBox2.Text);
                        cmd.Parameters.AddWithValue("@n", textBox2.Text.Trim());

                        int rows = cmd.ExecuteNonQuery();
                        if (rows > 0)
                            MessageBox.Show("Customer Updated Successfully!");
                        else
                            MessageBox.Show("Customer not found.");
                    }
                }

                LoadCustomersData();  // refresh table
                button8_Click(null, null); // clear fields
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // header row avoid
            var row = dataGridView1.Rows[e.RowIndex];

           
            textBox1.Text = row.Cells["Username"].Value?.ToString() ?? "";
            textBox4.Text = row.Cells["Phone No"].Value?.ToString() ?? "";
            textBox2.Text = row.Cells["NIC"].Value?.ToString() ?? "";
            comboBox2.Text = row.Cells["Gender"].Value?.ToString() ?? "";
        }

    }
}

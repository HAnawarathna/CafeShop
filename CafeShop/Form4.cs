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
    public partial class Form4 : Form
    {
        private string ConnStr =
            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\sanda\OneDrive\Documents\cafe.mdf;Integrated Security=True;Connect Timeout=30";

        private void LoadUsersData()
        {
            using (SqlConnection con = new SqlConnection(ConnStr))
            {
                con.Open();
                string q = "SELECT username AS [Username], role AS [Role], status AS [Status], date_reg AS [Date Registered] FROM users";
                using (SqlDataAdapter da = new SqlDataAdapter(q, con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        public Form4()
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

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form frm = new Form3();
            frm.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form frm = new Form5();
            frm.Show();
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

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }


        private void Form4_Load(object sender, EventArgs e)
        {

            comboBox1.Items.Clear();
            comboBox1.Items.AddRange(new object[] { "Admin", "Cashier" });

            comboBox2.Items.Clear();
            comboBox2.Items.AddRange(new object[] { "Active", "Inactive" });

            if (comboBox1.Items.Count > 0) comboBox1.SelectedIndex = 1;
            if (comboBox2.Items.Count > 0) comboBox2.SelectedIndex = 0;



            LoadUsersData(); 

            
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.RowTemplate.Height = 28;
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.LightCyan;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.LightSkyBlue;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.ReadOnly = true;

            textBox4.UseSystemPasswordChar = true;




        }




        private void pictureBox1_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            Form frm = new Form1();
            frm.Show();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(ConnStr))
            {
                con.Open();

                string query = "INSERT INTO users (username, password, role, status, date_reg) VALUES (@u, @p, @r, @s, @d)";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@u", textBox1.Text.Trim());
                    cmd.Parameters.AddWithValue("@p", textBox4.Text.Trim());
                    cmd.Parameters.AddWithValue("@r", comboBox1.Text);
                    cmd.Parameters.AddWithValue("@s", comboBox2.Text);
                    cmd.Parameters.AddWithValue("@d", DateTime.Today);
                    cmd.ExecuteNonQuery();
                }
            }
            MessageBox.Show("User Added Successfully!");
            LoadUsersData();


        }

        private void button8_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";   // Username
            textBox4.Text = "";   // Password
            comboBox1.Text = "";  // Role
            comboBox2.Text = "";  // Status
            textBox1.Focus();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Enter Username to delete.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(ConnStr))
                {
                    con.Open();
                    string query = "DELETE FROM users WHERE username=@u";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@u", textBox1.Text.Trim());
                        int rows = cmd.ExecuteNonQuery();
                        MessageBox.Show(rows > 0 ? "User Deleted Successfully!" : "User not found.");
                    }
                }
                LoadUsersData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


        private void button7_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox4.Text) ||
                string.IsNullOrWhiteSpace(comboBox1.Text) ||
                string.IsNullOrWhiteSpace(comboBox2.Text))
            {
                MessageBox.Show("Fill Username, Password, Role and Status.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(ConnStr))
                {
                    con.Open();
                    string query = "UPDATE users SET password=@p, role=@r, status=@s WHERE username=@u";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@u", textBox1.Text.Trim());   // key
                        cmd.Parameters.AddWithValue("@p", textBox4.Text.Trim());
                        cmd.Parameters.AddWithValue("@r", comboBox1.Text);
                        cmd.Parameters.AddWithValue("@s", comboBox2.Text);

                        int rows = cmd.ExecuteNonQuery();
                        MessageBox.Show(rows > 0 ? "User Updated Successfully!" : "User not found.");
                    }
                }
                LoadUsersData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dataGridView1.Rows[e.RowIndex];

            textBox1.Text = row.Cells["Username"].Value?.ToString();
            comboBox1.Text = row.Cells["Role"].Value?.ToString();
            comboBox2.Text = row.Cells["Status"].Value?.ToString();

            using (SqlConnection con = new SqlConnection(ConnStr))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT password FROM users WHERE username=@u", con))
                {
                    cmd.Parameters.AddWithValue("@u", textBox1.Text.Trim());
                    textBox4.Text = cmd.ExecuteScalar()?.ToString() ?? "";
                }
            }
        }

        
        
    }
}

using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CafeShop
{
    public partial class Form1 : Form
    {
        private const string ConnStr =
            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\sanda\OneDrive\Documents\cafe.mdf;Integrated Security=True;Connect Timeout=30";

        public Form1()
        {
            InitializeComponent();
            tb_password.PasswordChar = '#'; // mask by default
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            tb_password.PasswordChar = checkBox1.Checked ? '\0' : '#';
        }

        // Go to Register
        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            new Form2().Show();
        }

        // Login
        private void button2_Click(object sender, EventArgs e)
        {
            string username = tb_username.Text.Trim();
            string password = tb_password.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Enter username and password.", "Login",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 1) Hard-coded admin (always allowed)
            if (username.Equals("piyumi", StringComparison.OrdinalIgnoreCase) && password == "1234")
            {
                new Form3().Show();
                this.Hide();
                return;
            }

            // 2) DB check (very simple: username + exact password)
            try
            {
                using (var con = new SqlConnection(ConnStr))
                using (var cmd = new SqlCommand(
                    "SELECT COUNT(1) FROM users WHERE LOWER(username)=LOWER(@u) AND password=@p", con))
                {
                    cmd.Parameters.AddWithValue("@u", username);
                    cmd.Parameters.AddWithValue("@p", password);

                    con.Open();
                    int ok = Convert.ToInt32(cmd.ExecuteScalar());

                    if (ok == 1)
                    {
                        new Form3().Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Incorrect Username or Password.", "Login",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Login failed: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

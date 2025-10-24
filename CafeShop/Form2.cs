using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CafeShop
{
    public partial class Form2 : Form
    {
        private const string ConnStr =
            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\sanda\OneDrive\Documents\cafe.mdf;Integrated Security=True;Connect Timeout=30";

        public Form2()
        {
            InitializeComponent();
            textBox2.PasswordChar = '#';  // Password
            textBox9.PasswordChar = '#';  // Confirm Password
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            textBox2.PasswordChar = checkBox1.Checked ? '\0' : '#';
            textBox9.PasswordChar = checkBox1.Checked ? '\0' : '#';
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Hide();
            new Form1().Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string user = textBox1.Text.Trim();
            string pass = textBox2.Text;
            string pass2 = textBox9.Text;

            // Basic validation
            if (string.IsNullOrWhiteSpace(user) ||
                string.IsNullOrWhiteSpace(pass) ||
                string.IsNullOrWhiteSpace(pass2))
            {
                MessageBox.Show("All fields are required.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!string.Equals(pass, pass2))
            {
                MessageBox.Show("Password does not match.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // allow "1234"
            if (pass.Length < 4)
            {
                MessageBox.Show("Password must be at least 4 characters.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (var con = new SqlConnection(ConnStr))
                {
                    con.Open();

                    // username unique (case-insensitive)
                    using (var check = new SqlCommand(
                        "SELECT 1 FROM users WHERE LOWER(username)=LOWER(@u)", con))
                    {
                        check.Parameters.AddWithValue("@u", user);
                        var exists = check.ExecuteScalar() != null;
                        if (exists)
                        {
                            MessageBox.Show("Username is already taken.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    // Insert — everyone gets role=admin and status=admin (as you requested)
                    using (var cmd = new SqlCommand(@"
                        INSERT INTO users (username, password, profile_image, role, status, date_reg)
                        VALUES (@u, @p, @img, @role, @status, @date)", con))
                    {
                        cmd.Parameters.AddWithValue("@u", user);
                        cmd.Parameters.AddWithValue("@p", pass);     // plain for now
                        cmd.Parameters.AddWithValue("@img", "");      // no image
                        cmd.Parameters.AddWithValue("@role", "admin");
                        cmd.Parameters.AddWithValue("@status", "admin");
                        cmd.Parameters.AddWithValue("@date", DateTime.Today);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Registered successfully!", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                textBox1.Clear();
                textBox2.Clear();
                textBox9.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Connection failed: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

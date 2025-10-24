using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;






namespace CafeShop
{
    


    public partial class Form6 : Form
    {

        private readonly string ConnStr =
            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\sanda\OneDrive\Documents\cafe.mdf;Integrated Security=True;Connect Timeout=30";

        public Form6()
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

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form frm = new Form7();
            frm.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form frm = new Form5();
            frm.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form frm = new Form4();
            frm.Show();
        }




        private void Form6_Load(object sender, EventArgs e)
        {
            // Types & Status default options
            comboBox1.Items.Clear();                     // Type
            comboBox1.Items.AddRange(new object[] { "Beverage", "Snack", "Meal", "Dessert" });

            comboBox2.Items.Clear();                     // Status
            comboBox2.Items.AddRange(new object[] { "Available", "Unavailable" });

            if (comboBox1.Items.Count > 0) comboBox1.SelectedIndex = 0;
            if (comboBox2.Items.Count > 0) comboBox2.SelectedIndex = 0;

            LoadProductsData();

            // DGV nice look
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
            dataGridView1.EnableHeadersVisualStyles = false;
        }








        private void LoadProductsData()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(
                    @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\sanda\OneDrive\Documents\cafe.mdf;Integrated Security=True;Connect Timeout=30"))
                {
                    con.Open();
                    string q = @"
                SELECT  pid        AS [Product ID],
                        pname      AS [Product Name],
                        stock      AS [Stock],
                        price      AS [Price (Rs)],
                        status     AS [Status],
                        ptype      AS [Type],
                        date_reg   AS [Date Registered]
                FROM products
                ORDER BY date_reg DESC, pid ASC";

                    using (SqlDataAdapter da = new SqlDataAdapter(q, con))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dataGridView1.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load error: " + ex.Message);
            }
        }







        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dataGridView1.Rows[e.RowIndex];

            textBox1.Text = row.Cells["Product ID"]?.Value?.ToString() ?? "";
            textBox4.Text = row.Cells["Product Name"]?.Value?.ToString() ?? "";
            textBox3.Text = row.Cells["Stock"]?.Value?.ToString() ?? "";
            textBox2.Text = row.Cells["Price (Rs)"]?.Value?.ToString() ?? "";
            comboBox2.Text = row.Cells["Status"]?.Value?.ToString() ?? "";
            comboBox1.Text = row.Cells["Type"]?.Value?.ToString() ?? "";
        }




        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form frm = new Form3();
            frm.Show();
        }


        


        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {
            // Required
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox4.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Please fill Product ID, Name, Stock and Price fields.");
                return;
            }

            // Parse safely (culture-invariant)
            if (!int.TryParse(textBox3.Text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int stock))
            {
                MessageBox.Show("Stock must be a whole number.");
                return;
            }
            if (!decimal.TryParse(textBox2.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal price))
            {
                MessageBox.Show("Price must be a valid number.");
                return;
            }

            try
            {
                using (var con = new SqlConnection(ConnStr))
                using (var cmd = new SqlCommand(
                    @"INSERT INTO products (pid, pname, stock, price, status, ptype, date_reg)
              VALUES (@id, @name, @stock, @price, @status, @type, @date)", con))
                {
                    cmd.Parameters.Add("@id", SqlDbType.NVarChar, 20).Value = textBox1.Text.Trim();
                    cmd.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = textBox4.Text.Trim();
                    cmd.Parameters.Add("@stock", SqlDbType.Int).Value = stock;

                    var pPrice = cmd.Parameters.Add("@price", SqlDbType.Decimal);
                    pPrice.Precision = 10; pPrice.Scale = 2; pPrice.Value = price;

                    cmd.Parameters.Add("@status", SqlDbType.NVarChar, 20).Value = comboBox2.Text;
                    cmd.Parameters.Add("@type", SqlDbType.NVarChar, 30).Value = comboBox1.Text;
                    cmd.Parameters.Add("@date", SqlDbType.Date).Value = DateTime.Today;

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Product added successfully!", "Success");
                LoadProductsData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Database Error");
            }
        }


        private void button8_Click(object sender, EventArgs e)
        {
            ClearFields();
        }


        private void ClearFields()
        {
            textBox1.Text = "";   // Product ID
            textBox4.Text = "";   // Name
            textBox3.Text = "";   // Stock
            textBox2.Text = "";  // Price
            comboBox1.SelectedIndex = -1; // Type
            comboBox2.SelectedIndex = -1; // Status
            textBox1.Focus();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            // Check if Product ID is entered
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Please enter the Product ID to delete.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(
                    @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\sanda\OneDrive\Documents\cafe.mdf;Integrated Security=True;Connect Timeout=30"))
                {
                    con.Open();

                    string query = "DELETE FROM products WHERE pid = @id";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@id", textBox1.Text.Trim());
                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                            MessageBox.Show("Product deleted successfully!", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        else
                            MessageBox.Show("No product found with this ID.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }

                LoadProductsData(); // refresh table
                ClearFields();      // clear textboxes
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Please enter Product ID to update.");
                return;
            }
            if (string.IsNullOrWhiteSpace(textBox4.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(comboBox1.Text) ||
                string.IsNullOrWhiteSpace(comboBox2.Text))
            {
                MessageBox.Show("Please fill all product details before updating.");
                return;
            }

            if (!int.TryParse(textBox3.Text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int stock))
            {
                MessageBox.Show("Stock must be a whole number.");
                return;
            }
            if (!decimal.TryParse(textBox2.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal price))
            {
                MessageBox.Show("Price must be a valid number.");
                return;
            }

            try
            {
                using (var con = new SqlConnection(ConnStr))
                using (var cmd = new SqlCommand(
                    @"UPDATE products 
              SET pname=@name, stock=@stock, price=@price, status=@status, ptype=@type
              WHERE pid=@id", con))
                {
                    cmd.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = textBox4.Text.Trim();
                    cmd.Parameters.Add("@stock", SqlDbType.Int).Value = stock;


                    var pPrice = cmd.Parameters.Add("@price", SqlDbType.Decimal);
                    pPrice.Precision = 10; pPrice.Scale = 2; pPrice.Value = price;

                    cmd.Parameters.Add("@status", SqlDbType.NVarChar, 20).Value = comboBox2.Text;
                    cmd.Parameters.Add("@type", SqlDbType.NVarChar, 30).Value = comboBox1.Text;
                    cmd.Parameters.Add("@id", SqlDbType.NVarChar, 20).Value = textBox1.Text.Trim();

                    con.Open();
                    int rows = cmd.ExecuteNonQuery();
                    MessageBox.Show(rows > 0 ? "Product updated successfully!" : "No product found.");
                }

                LoadProductsData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Database Error");
            }
        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}

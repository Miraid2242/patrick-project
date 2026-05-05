using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Windows.Forms.DataVisualization.Charting; // Required for Charts

namespace WindowsFormsApp1
{
    public partial class Form3 : Form
    {
        string connString = "server=localhost;database=system;uid=root;pwd=;";
        private int currentUserId;

        public Form3(int userId)
        {
            InitializeComponent();
            this.currentUserId = userId;

            // Set Grids to fill space
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Buttons removed from here
        }

        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            LoadInventory();
            LoadSales();
            LoadComboBox();
            UpdateDashboard(); // Initialize Dashboard
        }

        private void UpdateDashboard()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();

                    // 1. Label6: Total Revenue from Sales
                    string totalSalesQuery = "SELECT SUM(totalcost) FROM sales WHERE user_id = @uid";
                    using (MySqlCommand cmd = new MySqlCommand(totalSalesQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", currentUserId);
                        object result = cmd.ExecuteScalar();
                        decimal totalRevenue = (result != DBNull.Value) ? Convert.ToDecimal(result) : 0;
                        label6.Text = "₱" + totalRevenue.ToString("N2");
                    }

                    // 2. Label7: Total Number of Unique Products
                    string totalProdsQuery = "SELECT COUNT(prodname) FROM inventory WHERE user_id = @uid";
                    using (MySqlCommand cmd = new MySqlCommand(totalProdsQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", currentUserId);
                        label7.Text = cmd.ExecuteScalar().ToString();
                    }

                    // 3. Label9: Total Stock Count
                    string totalStockQuery = "SELECT SUM(stocks) FROM inventory WHERE user_id = @uid";
                    using (MySqlCommand cmd = new MySqlCommand(totalStockQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", currentUserId);
                        object result = cmd.ExecuteScalar();
                        label9.Text = (result != DBNull.Value) ? result.ToString() : "0";
                    }

                    // 4. Charts: Ranking Products by Total Sales Amount
                    string chartQuery = "SELECT prodname, SUM(totalcost) as total FROM sales WHERE user_id = @uid GROUP BY prodname ORDER BY total DESC";
                    using (MySqlCommand cmd = new MySqlCommand(chartQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", currentUserId);
                        MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        // Configure Chart 1 (Column/Bar Chart)
                        chart1.Series.Clear();
                        Series series1 = chart1.Series.Add("Sales by Product");
                        series1.ChartType = SeriesChartType.Column;
                        chart1.DataSource = dt;
                        series1.XValueMember = "prodname";
                        series1.YValueMembers = "total";

                        // Configure Chart 2 (Pie Chart)
                        chart2.Series.Clear();
                        Series series2 = chart2.Series.Add("Sales Distribution");
                        series2.ChartType = SeriesChartType.Pie;
                        chart2.DataSource = dt;
                        series2.XValueMember = "prodname";
                        series2.YValueMembers = "total";
                        chart2.DataBind();
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Dashboard Error: " + ex.Message); }
        }

        private void LoadInventory()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();
                    string query = "SELECT id, prodname, stocks, cost FROM inventory WHERE user_id = @uid";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", currentUserId);
                        MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dataGridView1.DataSource = dt;

                        if (dataGridView1.Columns.Contains("id"))
                            dataGridView1.Columns["id"].Visible = false;

                        dataGridView1.ReadOnly = true;
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Error Loading Inventory: " + ex.Message); }
        }

        private void LoadSales()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();
                    string query = "SELECT datetime, prodname, quantity, totalcost FROM sales WHERE user_id = @uid ORDER BY datetime DESC";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", currentUserId);
                        MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dataGridView2.DataSource = dt;
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Error Loading Sales: " + ex.Message); }
        }

        private void LoadComboBox()
        {
            try
            {
                comboBox1.Items.Clear();
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();
                    string query = "SELECT prodname FROM inventory WHERE user_id = @uid";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", currentUserId);
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                comboBox1.Items.Add(reader["prodname"].ToString());
                            }
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Error Loading ComboBox: " + ex.Message); }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null || string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Please select a product and enter quantity.");
                return;
            }

            string selectedProduct = comboBox1.SelectedItem.ToString();
            if (!int.TryParse(textBox1.Text, out int qtyToSubtract))
            {
                MessageBox.Show("Please enter a valid number for quantity.");
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();

                    string checkQuery = "SELECT cost, stocks FROM inventory WHERE prodname = @pname AND user_id = @uid";
                    decimal unitPrice = 0;
                    int currentStock = 0;

                    using (MySqlCommand cmd = new MySqlCommand(checkQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@pname", selectedProduct);
                        cmd.Parameters.AddWithValue("@uid", currentUserId);
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                unitPrice = Convert.ToDecimal(reader["cost"]);
                                currentStock = Convert.ToInt32(reader["stocks"]);
                            }
                        }
                    }

                    if (currentStock < qtyToSubtract)
                    {
                        MessageBox.Show($"Not enough stock! Current stock: {currentStock}");
                        return;
                    }

                    decimal totalCost = unitPrice * qtyToSubtract;
                    DialogResult dialog = MessageBox.Show($"Total Cost: {totalCost}\n\nProceed with sale?", "Confirm", MessageBoxButtons.YesNo);

                    if (dialog == DialogResult.Yes)
                    {
                        string insertSale = "INSERT INTO sales (user_id, datetime, prodname, quantity, totalcost) VALUES (@uid, @dt, @pname, @qty, @total)";
                        using (MySqlCommand insCmd = new MySqlCommand(insertSale, conn))
                        {
                            insCmd.Parameters.AddWithValue("@uid", currentUserId);
                            insCmd.Parameters.AddWithValue("@dt", DateTime.Now);
                            insCmd.Parameters.AddWithValue("@pname", selectedProduct);
                            insCmd.Parameters.AddWithValue("@qty", qtyToSubtract);
                            insCmd.Parameters.AddWithValue("@total", totalCost);
                            insCmd.ExecuteNonQuery();
                        }

                        string updateStock = "UPDATE inventory SET stocks = stocks - @qty WHERE prodname = @pname AND user_id = @uid";
                        using (MySqlCommand updCmd = new MySqlCommand(updateStock, conn))
                        {
                            updCmd.Parameters.AddWithValue("@qty", qtyToSubtract);
                            updCmd.Parameters.AddWithValue("@pname", selectedProduct);
                            updCmd.Parameters.AddWithValue("@uid", currentUserId);
                            updCmd.ExecuteNonQuery();
                        }

                        MessageBox.Show("Sale successful!");
                        LoadSales();
                        LoadInventory();
                        UpdateDashboard(); // Refresh Charts and Labels
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Empty since buttons are removed
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // Empty since buttons are removed
        }
    }
}
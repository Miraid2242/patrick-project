using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Windows.Forms.DataVisualization.Charting;
using System.Globalization;

namespace WindowsFormsApp1
{
    public partial class Form2 : Form
    {
        string connString = "server=localhost;database=system;uid=root;pwd=;";

        public Form2()
        {
            InitializeComponent();

            // Grid 1: User Management
            dataGridView1.ReadOnly = false;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);

            // Grid 2: User List (Sidebar)
            dataGridView2.ReadOnly = true;
            dataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView2.MultiSelect = false;
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView2.SelectionChanged += DataGridView2_SelectionChanged;

            // Grid 3: Inventory Management
            dataGridView3.ReadOnly = false;
            dataGridView3.AllowUserToAddRows = false;
            dataGridView3.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView3.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView3_CellContentClick);

            // Grid 4: Sales History
            dataGridView4.ReadOnly = true;
            dataGridView4.AllowUserToAddRows = false;
            dataGridView4.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            AddActionButtonsToUsers();
            AddActionButtonsToInventory();
            LoadUsers(); // This now loads total sales too
            LoadUserListOnly();
            LoadAllSales();
        }

        // --- UPDATED LOADUSERS TO SHOW TOTAL SALES ---
        public void LoadUsers()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();
                    // Join users with sales to get the sum of totalcost
                    string query = @"SELECT u.user_id, u.username, u.password, u.status, 
                                     IFNULL(SUM(s.totalcost), 0) AS 'Total Sales'
                                     FROM users u
                                     LEFT JOIN sales s ON u.user_id = s.user_id
                                     WHERE u.username NOT IN ('Admin', 'admin')
                                     GROUP BY u.user_id";

                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;

                    // Formatting the column
                    if (dataGridView1.Columns.Contains("user_id")) dataGridView1.Columns["user_id"].Visible = false;

                    if (dataGridView1.Columns.Contains("Total Sales"))
                    {
                        // Setting the format to Peso Currency
                        dataGridView1.Columns["Total Sales"].DefaultCellStyle.Format = "C2";
                        dataGridView1.Columns["Total Sales"].DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("en-PH");
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Load Users Error: " + ex.Message); }
        }

        private void LoadAllSales()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();
                    string query = @"SELECT u.username, s.datetime, s.prodname, s.quantity, s.totalcost 
                                   FROM sales s 
                                   INNER JOIN users u ON s.user_id = u.user_id 
                                   ORDER BY s.datetime DESC";

                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView4.DataSource = dt;

                    // Also format totalcost in the sales history grid
                    if (dataGridView4.Columns.Contains("totalcost"))
                    {
                        dataGridView4.Columns["totalcost"].DefaultCellStyle.Format = "C2";
                        dataGridView4.Columns["totalcost"].DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("en-PH");
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Error Loading Sales: " + ex.Message); }
        }

        private void AddActionButtonsToInventory()
        {
            if (!dataGridView3.Columns.Contains("btnEditInv"))
            {
                dataGridView3.Columns.Add(new DataGridViewButtonColumn
                {
                    HeaderText = "Edit",
                    Name = "btnEditInv",
                    Text = "Update",
                    UseColumnTextForButtonValue = true
                });
            }
            if (!dataGridView3.Columns.Contains("btnDeleteInv"))
            {
                dataGridView3.Columns.Add(new DataGridViewButtonColumn
                {
                    HeaderText = "Delete",
                    Name = "btnDeleteInv",
                    Text = "Delete",
                    UseColumnTextForButtonValue = true
                });
            }
        }

        private void dataGridView3_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            string colName = dataGridView3.Columns[e.ColumnIndex].Name;

            string invId = dataGridView3.Rows[e.RowIndex].Cells["id"].Value.ToString();
            string prodName = dataGridView3.Rows[e.RowIndex].Cells["prodname"].Value.ToString();
            string stocks = dataGridView3.Rows[e.RowIndex].Cells["stocks"].Value.ToString();
            string cost = dataGridView3.Rows[e.RowIndex].Cells["cost"].Value.ToString();

            if (colName == "btnEditInv")
            {
                try
                {
                    using (MySqlConnection conn = new MySqlConnection(connString))
                    {
                        conn.Open();
                        string query = "UPDATE inventory SET prodname=@p, stocks=@s, cost=@c WHERE id=@id";
                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@p", prodName);
                            cmd.Parameters.AddWithValue("@s", stocks);
                            cmd.Parameters.AddWithValue("@c", cost);
                            cmd.Parameters.AddWithValue("@id", invId);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show("Inventory updated!");
                    RefreshCurrentSelection();
                }
                catch (Exception ex) { MessageBox.Show("Update Error: " + ex.Message); }
            }
            else if (colName == "btnDeleteInv")
            {
                if (MessageBox.Show($"Delete {prodName}?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    try
                    {
                        using (MySqlConnection conn = new MySqlConnection(connString))
                        {
                            conn.Open();
                            string query = "DELETE FROM inventory WHERE id=@id";
                            using (MySqlCommand cmd = new MySqlCommand(query, conn))
                            {
                                cmd.Parameters.AddWithValue("@id", invId);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        RefreshCurrentSelection();
                    }
                    catch (Exception ex) { MessageBox.Show("Delete Error: " + ex.Message); }
                }
            }
        }

        private void RefreshCurrentSelection()
        {
            if (dataGridView2.SelectedRows.Count > 0)
            {
                var idValue = dataGridView2.SelectedRows[0].Cells["user_id"].Value;
                var nameValue = dataGridView2.SelectedRows[0].Cells["username"].Value;
                UpdateInventoryAndChart(idValue.ToString(), nameValue.ToString());
            }
        }

        private void LoadUserListOnly()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();
                    string query = "SELECT user_id, username FROM users WHERE username != 'Admin' AND username != 'admin'";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView2.DataSource = dt;
                    if (dataGridView2.Columns.Contains("user_id")) dataGridView2.Columns["user_id"].Visible = false;
                }
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void DataGridView2_SelectionChanged(object sender, EventArgs e)
        {
            RefreshCurrentSelection();
        }

        private void UpdateInventoryAndChart(string userId, string username)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();
                    string query = "SELECT id, prodname, stocks, cost FROM inventory WHERE user_id = @uid";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", userId);
                        MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dataGridView3.DataSource = dt;

                        if (dataGridView3.Columns.Contains("id"))
                            dataGridView3.Columns["id"].Visible = false;

                        chart1.Series.Clear();
                        chart1.Titles.Clear();

                        Series series = new Series("Stocks")
                        {
                            ChartType = SeriesChartType.Pie,
                            IsValueShownAsLabel = true
                        };

                        foreach (DataRow row in dt.Rows)
                        {
                            int pointIndex = series.Points.AddXY(row["prodname"].ToString(), Convert.ToInt32(row["stocks"]));
                            series.Points[pointIndex].Label = "#VALX: #VALY";
                        }

                        chart1.Series.Add(series);
                        chart1.Titles.Add($"Stock Distribution: {username}");
                    }
                }
            }
            catch { }
        }

        private void AddActionButtonsToUsers()
        {
            if (!dataGridView1.Columns.Contains("btnStatus"))
                dataGridView1.Columns.Add(new DataGridViewButtonColumn { HeaderText = "Status", Name = "btnStatus", Text = "Toggle", UseColumnTextForButtonValue = true });
            if (!dataGridView1.Columns.Contains("btnDelete"))
                dataGridView1.Columns.Add(new DataGridViewButtonColumn { HeaderText = "Remove", Name = "btnDelete", Text = "Delete", UseColumnTextForButtonValue = true });
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            string colName = dataGridView1.Columns[e.ColumnIndex].Name;

            // Check if the cell has a value before calling ToString()
            var cellValue = dataGridView1.Rows[e.RowIndex].Cells["user_id"].Value;
            if (cellValue == null) return;
            string id = cellValue.ToString();

            if (colName == "btnStatus")
            {
                string current = dataGridView1.Rows[e.RowIndex].Cells["status"].Value?.ToString().ToLower();
                string next = (current == "enabled") ? "disabled" : "enabled";
                ExecuteUserUpdate($"UPDATE users SET status = '{next}' WHERE user_id = '{id}'");
            }
            else if (colName == "btnDelete")
            {
                if (MessageBox.Show("Delete user?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    ExecuteUserUpdate($"DELETE FROM users WHERE user_id = '{id}'");
            }
        }

        private void ExecuteUserUpdate(string sql)
        {
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();
                new MySqlCommand(sql, conn).ExecuteNonQuery();
            }
            LoadUsers();
            LoadUserListOnly();
        }

        private void tabPage2_Click(object sender, EventArgs e) { }
    }
}
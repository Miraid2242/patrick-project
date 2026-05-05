using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        // Database connection string
        string connString = "server=localhost;database=system;uid=root;pwd=;";

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Basic validation to ensure fields aren't empty
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Please enter both username and password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();

                    // SQL Query to verify credentials - selecting all columns to check 'status'
                    string query = "SELECT * FROM users WHERE username = @user AND password = @pass";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        // Using parameters to prevent SQL Injection
                        cmd.Parameters.AddWithValue("@user", textBox1.Text.Trim());
                        cmd.Parameters.AddWithValue("@pass", textBox2.Text.Trim());

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // 1. Check Account Status FIRST
                                // We use the column name "status" from your table
                                string accountStatus = reader["status"]?.ToString().Trim().ToLower() ?? "enabled";

                                if (accountStatus == "disabled")
                                {
                                    MessageBox.Show("Your account has been disabled. Please contact the administrator.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                                    return; // Stop here, do not proceed to other forms
                                }

                                // 2. Credentials are correct AND account is enabled
                                // Get the ID for Form3 (index 0 is user_id)
                                int loggedInUserId = Convert.ToInt32(reader["user_id"]);
                                string username = textBox1.Text.Trim();

                                this.Hide();

                                // REDIRECTION LOGIC
                                if (username.ToLower() == "admin")
                                {
                                    // Open Admin Dashboard (Form2)
                                    Form2 adminForm = new Form2();
                                    adminForm.Show();
                                }
                                else
                                {
                                    // Open User Dashboard (Form3)
                                    Form3 userForm = new Form3(loggedInUserId);
                                    userForm.Show();
                                }
                            }
                            else
                            {
                                // If no record is found in the database
                                MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Connection Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
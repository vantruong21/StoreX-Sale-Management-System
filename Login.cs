using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DemoStoreSaleManagement
{
    public partial class Login : Form
    {
        SqlConnection connection;
        public Login()
        {
            InitializeComponent();
            connection = new SqlConnection("Server=DESKTOP-2I2MU8Q;Database=StoreSaleX;Integrated Security=true");
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUserName.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter the both Username and Password!");
                return;
            }

            try
            {
                string query = "SELECT EmployeeID, AuthorityLevel FROM employee WHERE Username = @username AND Password = @password";

                using (SqlConnection connection = new SqlConnection("Server=DESKTOP-2I2MU8Q;Database=StoreSaleX;Integrated Security=true"))
                {
                    connection.Open();
                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@username", SqlDbType.VarChar);
                        cmd.Parameters["@username"].Value = username;
                        cmd.Parameters.AddWithValue("@password", SqlDbType.VarChar);
                        cmd.Parameters["@password"].Value = password;
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int authorityLevel = Convert.ToInt32(reader["AuthorityLevel"]);
                                int employeeID = Convert.ToInt32(reader["EmployeeID"]);
                                string user_name = txtUserName.Text;
                                this.Hide();
                                Main main = new Main( authorityLevel, user_name);
                                main.ShowDialog();
                                this.Close();
                            }
                            else
                            {
                                MessageBox.Show("UserName or Password is incorrect!");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void txtUserName_TextChanged(object sender, EventArgs e)
        {

        }

        private void Login_Load(object sender, EventArgs e)
        {

        }
    }
}

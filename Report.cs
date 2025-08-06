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
using System.Windows.Forms.DataVisualization.Charting;

namespace DemoStoreSaleManagement
{
    public partial class Report : Form
    {
        SqlConnection connection;
        public Report()
        {
            InitializeComponent();
            connection = new SqlConnection("Server=DESKTOP-2I2MU8Q;Database=StoreSaleX;Integrated Security=true");
        }

        private void Report_Load(object sender, EventArgs e)
        {
            LoadRevenueChart();
            LoadStockQuantityChart();
        }
        private void LoadRevenueChart()
        {
            try
            {
                string query = "SELECT FORMAT(OrderDate, 'yyyy-MM') AS Month, SUM(TotalAmount) AS TotalRevenue FROM Orders GROUP BY FORMAT(OrderDate, 'yyyy-MM') ORDER BY Month";
                using (SqlConnection connection = new SqlConnection("Server=DESKTOP-2I2MU8Q;Database=StoreSaleX;Integrated Security=true"))
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand(query, connection);
                    SqlDataReader reader = cmd.ExecuteReader();
                    revenueChart.Series[0].Points.Clear();
                    revenueChart.Titles.Clear();
                    revenueChart.Titles.Add("Monthly Revenue Chart");
                    while (reader.Read())
                    {
                        string month = reader["Month"].ToString();
                        decimal totalRevenue = Convert.ToDecimal(reader["TotalRevenue"]);
                        revenueChart.Series[0].Points.AddXY(month, totalRevenue);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void LoadStockQuantityChart()
        {
           try
           {
                string query = "SELECT ProductName, StockQuantity FROM Product";
                using (SqlConnection connection = new SqlConnection("Server=DESKTOP-2I2MU8Q;Database=StoreSaleX;Integrated Security=true"))
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand(query, connection);
                    SqlDataReader reader = cmd.ExecuteReader();
                    ChartStockQuantity.Series[0].Points.Clear();
                    ChartStockQuantity.Series[0].ChartType = SeriesChartType.Column; // Set the chart type to Column
                    ChartStockQuantity.Titles.Clear();
                    ChartStockQuantity.Titles.Add("Product Stock Quantity Chart");
                    while (reader.Read())
                    {
                        string productName = reader["ProductName"].ToString();
                        int stockQuantity = Convert.ToInt32(reader["StockQuantity"]);
                        ChartStockQuantity.Series[0].Points.AddXY(productName, stockQuantity);
                    }
                    
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);    
            }

        }


        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadRevenueChart();
            LoadStockQuantityChart();
            MessageBox.Show("Chart has been refreshed successfully!");
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}

using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Group5_POSToyShop
{
    public partial class Dashboard_Form : Form
    {
        private string connectionString = DatabaseConfig.ConnectionString;

        public Dashboard_Form()
        {
            InitializeComponent();
            LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            if (cmbTimePeriod.SelectedItem == null)
            {
                //MessageBox.Show("Please select a time period.");
                return;
            }

            string selectedPeriod = cmbTimePeriod.SelectedItem.ToString();
            DateTime startDate, endDate;

            // Determine the start and end date based on the selected period
            if (selectedPeriod == "Today")
            {
                labelST.Visible = false;
                labelEN.Visible = false;
                dateTimePicker.Visible = false;
                dateTimePickerEnd.Visible = false;
                startDate = DateTime.Today;
                endDate = DateTime.Today.AddDays(1);
            }
            else if (selectedPeriod == "This Week")
            {
                labelST.Visible = false;
                labelEN.Visible = false;
                dateTimePicker.Visible = false;
                dateTimePickerEnd.Visible = false;
                startDate = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek);  // Start of the week (Sunday)
                endDate = startDate.AddDays(6);  // End of the week (Saturday)
            }
            else if (selectedPeriod == "This Month")
            {
                labelST.Visible = false;
                labelEN.Visible = false;
                dateTimePicker.Visible = false;
                dateTimePickerEnd.Visible = false;
                startDate = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                endDate = startDate.AddMonths(1).AddDays(-1);  // Last day of the current month
            }
            else if (selectedPeriod == "This Year")
            {
                labelST.Visible = false;
                labelEN.Visible = false;
                dateTimePicker.Visible = false;
                dateTimePickerEnd.Visible = false;
                startDate = new DateTime(DateTime.Today.Year, 1, 1);
                endDate = new DateTime(DateTime.Today.Year, 12, 31);  // Last day of the current year
            }
            else // Custom Range
            {
                labelST.Visible = true;
                labelEN.Visible = true;
                dateTimePicker.Visible = true;
                dateTimePickerEnd.Visible = true;
                startDate = dateTimePicker.Value.Date;  // Start date selected by user
                endDate = dateTimePickerEnd.Value.Date;  // End date selected by user
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Modify the queries to reflect the dynamic date range
                string totalOrdersQuery = @"
            SELECT COUNT(*) 
            FROM dbo.[Order] 
            WHERE OrderDate BETWEEN @StartDate AND @EndDate";
                using (SqlCommand cmd = new SqlCommand(totalOrdersQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@StartDate", startDate);
                    cmd.Parameters.AddWithValue("@EndDate", endDate);
                    labelTotalOrders.Text = cmd.ExecuteScalar().ToString();
                }

                // Total Sales Query
                string totalSalesQuery = @"
            SELECT SUM(O.Quantity * P.ProductPrice) 
            FROM dbo.OrderDetail O
            JOIN dbo.Product P ON O.ProductID = P.ProductID
            JOIN dbo.[Order] Ord ON O.OrderID = Ord.OrderID
            WHERE Ord.OrderDate BETWEEN @StartDate AND @EndDate";
                using (SqlCommand cmd = new SqlCommand(totalSalesQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@StartDate", startDate);
                    cmd.Parameters.AddWithValue("@EndDate", endDate);
                    object result = cmd.ExecuteScalar();
                    labelTotalSales.Text = (result != DBNull.Value ? Convert.ToDouble(result).ToString("##,0.00") + " THB" : "0.00 THB");
                }

                // Total Profit Query
                string totalProfitQuery = @"
            SELECT SUM(O.Quantity * (P.ProductPrice - P.ProductCost)) 
            FROM dbo.OrderDetail O
            JOIN dbo.Product P ON O.ProductID = P.ProductID
            JOIN dbo.[Order] Ord ON O.OrderID = Ord.OrderID
            WHERE Ord.OrderDate BETWEEN @StartDate AND @EndDate";
                using (SqlCommand cmd = new SqlCommand(totalProfitQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@StartDate", startDate);
                    cmd.Parameters.AddWithValue("@EndDate", endDate);
                    object result = cmd.ExecuteScalar();
                    labelTotalProfit.Text = (result != DBNull.Value ? Convert.ToDouble(result).ToString("##,0.00") + " THB" : "0.00 THB");
                }

                // Best Seller Query (same logic as before)
                string bestSellerQuery = @"
            SELECT TOP 1 P.ProductName, P.ProductImage, SUM(O.Quantity) AS TotalSold
            FROM dbo.OrderDetail O
            JOIN dbo.Product P ON O.ProductID = P.ProductID
            JOIN dbo.[Order] Ord ON O.OrderID = Ord.OrderID
            WHERE Ord.OrderDate BETWEEN @StartDate AND @EndDate
            GROUP BY P.ProductName, P.ProductImage
            ORDER BY TotalSold DESC";
                using (SqlCommand cmd = new SqlCommand(bestSellerQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@StartDate", startDate);
                    cmd.Parameters.AddWithValue("@EndDate", endDate);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            labelBestSeller.Text = reader["ProductName"] + " (" + reader["TotalSold"] + " sold)";
                            if (reader["ProductImage"] != DBNull.Value)
                            {
                                byte[] imageData = (byte[])reader["ProductImage"];
                                using (var ms = new System.IO.MemoryStream(imageData))
                                {
                                    pictureBoxBestSeller.Image = Image.FromStream(ms);
                                }
                            }
                            else
                            {
                                pictureBoxBestSeller.Image = null;
                            }
                        }
                        else
                        {
                            labelBestSeller.Text = "Best Seller: None";
                            pictureBoxBestSeller.Image = null;
                        }
                    }
                }

                // Load Payment Method Pie Chart (same as before)
                LoadPaymentMethodChart(conn, startDate, endDate);
            }
        }


        private void LoadPaymentMethodChart(SqlConnection conn, DateTime startDate, DateTime endDate)
        {
            string paymentQuery = @"
        SELECT PaymentID, COUNT(*) AS Count
        FROM dbo.OrderDetail
        JOIN dbo.[Order] ON OrderDetail.OrderID = [Order].OrderID
        WHERE OrderDate BETWEEN @StartDate AND @EndDate
        GROUP BY PaymentID";

            chartPayments.Series.Clear();  // Clear existing data

            // Create and configure new series
            Series series = new Series("Payments")
            {
                ChartType = SeriesChartType.Pie
            };
            series["PieLabelStyle"] = "Disabled";    // Disable labels
            series["PieDrawingStyle"] = "SoftEdge";  // Apply soft edge effect

            chartPayments.Series.Add(series);

            using (SqlCommand cmd = new SqlCommand(paymentQuery, conn))
            {
                cmd.Parameters.AddWithValue("@StartDate", startDate);
                cmd.Parameters.AddWithValue("@EndDate", endDate);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string paymentType = reader["PaymentID"].ToString();
                        int count = Convert.ToInt32(reader["Count"]);

                        string paymentName;
                        switch (paymentType)
                        {
                            case "1":
                                paymentName = "Cash";
                                break;
                            case "2":
                                paymentName = "QR Code";
                                break;
                            case "3":
                                paymentName = "Credit Card";
                                break;
                            default:
                                paymentName = "Other";
                                break;
                        }
                        series.Points.AddXY(paymentName, count);
                    }
                }
            }
        }


        private void Dashboard_Form_Load(object sender, EventArgs e)
        {
            // Initialize ComboBox
            if (cmbTimePeriod.Items.Count == 0)
            {
                cmbTimePeriod.Items.AddRange(new string[] { "Today", "This Week", "This Month", "This Year", "Custom Range" });
                cmbTimePeriod.SelectedIndex = 0;  // Set default to "Today"
            }

            // Ensure DateTimePicker is set to a valid date
            if (dateTimePicker.Value == null)
            {
                dateTimePicker.Format = DateTimePickerFormat.Short;
                dateTimePicker.Value = DateTime.Today;  // Set to today's date if it's null
            }

            if (dateTimePickerEnd.Value == null)
            {
                dateTimePickerEnd.Format = DateTimePickerFormat.Short;
                dateTimePickerEnd.Value = DateTime.Today.AddDays(1);  // Set to today's date if it's null
            }

            // Load Dashboard Data
            LoadDashboardData();
        }


        private void cmbTimePeriod_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDashboardData();
        }

        private void dateTimePicker_ValueChanged(object sender, EventArgs e)
        {
            LoadDashboardData();
        }

        private void dateTimePickerEnd_ValueChanged(object sender, EventArgs e)
        {
            LoadDashboardData();
        }
    }
}

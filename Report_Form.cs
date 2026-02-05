using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;

namespace Group5_POSToyShop
{
    public partial class Report_Form : Form
    {
        private bool isFormLoaded = false; // Flag to prevent initial loading
        public Report_Form()
        {
            InitializeComponent();
        }

        private void Report_Form_Load(object sender, EventArgs e)
        {
            this.reportViewer1.RefreshReport();
            //LoadReport("TotalSales", "ThisYear"); // Change to "Profit" for the profit report
            //LoadReport("Profit", "ThisYear"); // Change to "Profit" for the profit report

            if (cmbTimePeriod.Items.Count == 0)
            {
                cmbTimePeriod.Items.AddRange(new string[] { "Today", "This Week", "This Month", "This Year"});
                cmbTimePeriod.SelectedIndex = 0;  // Set default to "Today"
            }
            isFormLoaded = true; // Now allow LoadReport to run
            if (ReportType.Items.Count == 0)
            {
                ReportType.Items.AddRange(new string[] { "TotalSales", "Profit"});
                ReportType.SelectedIndex = 0;  // Set default to "Today"
            }        
        }

        private DataTable GetReportData(string reportType, string filter)
        {
            DataTable dt = new DataTable();
            string query = "";

            if (reportType == "TotalSales")
            {
                query = @"SELECT p.ProductName, 
                          p.ProductPrice, 
                          od.Quantity, 
                          (p.ProductPrice * od.Quantity) AS TotalPrice, 
                          c.CategoryName 
                   FROM dbo.OrderDetail od 
                   JOIN dbo.[Order] o ON od.OrderID = o.OrderID 
                   JOIN dbo.Product p ON od.ProductID = p.ProductID 
                   JOIN dbo.Category c ON p.CategoryID = c.CategoryID ";
            }
            else if (reportType == "Profit")
            {
                query = @"SELECT p.ProductName, 
                          p.ProductCost, 
                          p.ProductPrice, 
                          od.Quantity, 
                          (p.ProductPrice - p.ProductCost) AS ProfitPerUnit, 
                          ((p.ProductPrice - p.ProductCost) * od.Quantity) AS TotalProfit, 
                          c.CategoryName 
                   FROM dbo.OrderDetail od 
                   JOIN dbo.[Order] o ON od.OrderID = o.OrderID 
                   JOIN dbo.Product p ON od.ProductID = p.ProductID 
                   JOIN dbo.Category c ON p.CategoryID = c.CategoryID ";
            }

            // Apply filters based on the report type (Today, ThisWeek, ThisMonth, ThisYear)
            switch (filter)
            {
                case "Today":
                    query += @"WHERE CAST(o.OrderDate AS DATE) = CAST(GETDATE() AS DATE)";
                    break;
                case "This Week":
                    query += @"WHERE DATEPART(WEEK, o.OrderDate) = DATEPART(WEEK, GETDATE()) 
                       AND YEAR(o.OrderDate) = YEAR(GETDATE())";
                    break;
                case "This Month":
                    query += @"WHERE MONTH(o.OrderDate) = MONTH(GETDATE()) 
                       AND YEAR(o.OrderDate) = YEAR(GETDATE())";
                    break;
                case "This Year":
                    query += @"WHERE YEAR(o.OrderDate) = YEAR(GETDATE())";
                    break;
                default:
                    throw new ArgumentException("Invalid filter parameter");
            }

            // Execute the query using SQL Server connection
            using (SqlConnection conn = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                conn.Open();
                da.Fill(dt);
            }

            return dt;
        }

        private void LoadReport(string reportType, string filter)
        {
            DataTable dt = GetReportData(reportType, filter);
            ReportDataSource rds = new ReportDataSource("POSDataSet", dt);
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(rds);

            // Dynamically set the report path based on the selected report type
            if (reportType == "TotalSales")
            {
                reportViewer1.LocalReport.ReportPath = @"..\..\TotalSales.rdlc";
            }
            else if (reportType == "Profit")
            {
                reportViewer1.LocalReport.ReportPath = @"..\..\Profit.rdlc";
            }

            reportViewer1.RefreshReport();
        }

        private void cmbTimePeriod_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isFormLoaded)
                LoadReport(ReportType.SelectedItem.ToString(), cmbTimePeriod.SelectedItem.ToString());
        }

        private void ReportType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isFormLoaded)
                LoadReport(ReportType.SelectedItem.ToString(), cmbTimePeriod.SelectedItem.ToString());
        }
    }
}

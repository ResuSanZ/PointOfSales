using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;

namespace Group5_POSToyShop
{
    public partial class Receipt : Form
    {
        private string connectionString = DatabaseConfig.ConnectionString;
        private int orderID;

        public Receipt(int orderID)
        {
            InitializeComponent();
            this.orderID = orderID;
        }

        private void Receipt_Load(object sender, EventArgs e)
        {
            LoadReportData();
            this.reportViewer1.RefreshReport();
        }

        private void LoadReportData()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Retrieve order details
                string query = @"SELECT B.ProductName, 
                                        FORMAT(B.ProductPrice, 'N2') AS ProductPrice, 
                                        OD.Quantity,
                                        FORMAT((B.ProductPrice * OD.Quantity), 'N2') AS TotalPrice
                                 FROM dbo.OrderDetail OD
                                 JOIN dbo.Product B ON OD.ProductID = B.ProductID
                                 WHERE OD.OrderID = @OrderID";

                DataTable dt = new DataTable();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@OrderID", orderID);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }

                // Retrieve customer and employee details
                string paramQuery = @"SELECT M.MemberFname + ' ' + M.MemberLname AS CustomerName,
                                              SUM(B.ProductPrice * OD.Quantity) AS SumTotal
                                       FROM dbo.[Order] O
                                       LEFT JOIN dbo.Member M ON O.MemberID = M.MemberID
                                       JOIN dbo.OrderDetail OD ON O.OrderID = OD.OrderID
                                       JOIN dbo.Product B ON OD.ProductID = B.ProductID
                                       WHERE O.OrderID = @OrderID
                                       GROUP BY M.MemberFname, M.MemberLname";

                string customerName = "";
                decimal sumTotal = 0;

                using (SqlCommand cmd = new SqlCommand(paramQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@OrderID", orderID);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        customerName = reader["CustomerName"].ToString().ToString().Trim();
                        sumTotal = Convert.ToDecimal(reader["SumTotal"]);
                    }
                    reader.Close();
                }

                // Ensure customerName is not empty
                if (string.IsNullOrWhiteSpace(customerName))
                {
                    customerName = " -";
                }

                // Configure report
                ReportDataSource rds = new ReportDataSource("POSDataSet", dt);
                reportViewer1.LocalReport.ReportPath = @"..\..\Receipt.rdlc";
                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(rds);
                reportViewer1.LocalReport.SetParameters(new ReportParameter[]
                {
                    new ReportParameter("pCustomerName", customerName),
                    new ReportParameter("pSumTotal", sumTotal.ToString("F2"))
                });

                reportViewer1.RefreshReport();
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Group5_POSToyShop
{
    public partial class Payment : Form
    {
        private string connectionString = DatabaseConfig.ConnectionString;
        public int paymentMethod = 1;
        public List<OrderItem> order = new List<OrderItem>();
        private POS_Form posForm;  // Reference to POS_Form

        public Payment(string orderDetails, string totalAmount, List<OrderItem> order1, POS_Form parentForm)
        {
            InitializeComponent();
            pictureCash.BackColor = Color.SlateBlue;
            textOrder.Text = orderDetails;
            labelTotal.Text = totalAmount;
            order = order1;
            posForm = parentForm;  // Store reference
        }

        private void pictureCash_Click(object sender, EventArgs e)
        {
            paymentMethod = 1;
            pictureCash.BackColor = Color.SlateBlue;
            pictureQR.BackColor = Color.White;
            pictureCredit.BackColor = Color.White;
        }

        private void pictureQR_Click(object sender, EventArgs e)
        {
            paymentMethod = 2;
            pictureCash.BackColor = Color.White;
            pictureQR.BackColor = Color.SlateBlue;
            pictureCredit.BackColor = Color.White;
        }

        private void pictureCredit_Click(object sender, EventArgs e)
        {
            paymentMethod = 3;
            pictureCash.BackColor = Color.White;
            pictureQR.BackColor = Color.White;
            pictureCredit.BackColor = Color.SlateBlue;
        }

        private void buttonConfirm_Click(object sender, EventArgs e)
        {
            if (order.Count == 0)
            {
                MessageBox.Show("No items in the order.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // First check member status if member ID is provided
            if (!string.IsNullOrWhiteSpace(textMember.Text))
            {
                string checkMemberQuery = "SELECT Member_Status FROM dbo.Member WHERE MemberID = @MemberID";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(checkMemberQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@MemberID", textMember.Text);
                        object status = cmd.ExecuteScalar();

                        if (status != null && status != DBNull.Value && !Convert.ToBoolean(status))
                        {
                            MessageBox.Show("Member is deactivated", "Payment Cancelled",
                                         MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                }
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // Step 1: Insert into Order table
                    string insertOrderQuery = "INSERT INTO dbo.[Order] (MemberID, OrderDate) VALUES (@MemberID, @OrderDate); SELECT SCOPE_IDENTITY();";
                    int newOrderID;

                    using (SqlCommand cmd = new SqlCommand(insertOrderQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@MemberID", textMember.Text);
                        cmd.Parameters.AddWithValue("@OrderDate", DateTime.Now);
                        newOrderID = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    // Step 2: Insert into OrderDetail table
                    Dictionary<int, int> productQuantities = new Dictionary<int, int>();

                    foreach (var item in order)
                    {
                        if (productQuantities.ContainsKey(item.ProductID))
                            productQuantities[item.ProductID] += item.Quantity;
                        else
                            productQuantities[item.ProductID] = item.Quantity;
                    }

                    foreach (var entry in productQuantities)
                    {
                        int productID = entry.Key;
                        int quantity = entry.Value;

                        // Insert into OrderDetail
                        string insertDetailQuery = @"
                            INSERT INTO dbo.OrderDetail (OrderID, ProductID, Quantity, PaymentID)
                            VALUES (@OrderID, @ProductID, @Quantity, @PaymentID);";

                        using (SqlCommand cmd = new SqlCommand(insertDetailQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@OrderID", newOrderID);
                            cmd.Parameters.AddWithValue("@ProductID", productID);
                            cmd.Parameters.AddWithValue("@Quantity", quantity);
                            cmd.Parameters.AddWithValue("@PaymentID", paymentMethod);
                            cmd.ExecuteNonQuery();
                        }

                        // Step 3: Update Product Stock
                        string updateStockQuery = "UPDATE dbo.Product SET ProductStock = ProductStock - @Quantity WHERE ProductID = @ProductID";

                        using (SqlCommand cmd = new SqlCommand(updateStockQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@Quantity", quantity);
                            cmd.Parameters.AddWithValue("@ProductID", productID);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                    MessageBox.Show("Payment successful. Order has been processed!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    posForm.buttonClear_Click(null, null);
                    Receipt receiptForm = new Receipt(newOrderID);
                    receiptForm.Show();
                    this.Close();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Error processing payment: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            this.Close();
            posForm.buttonClear_Click(null, null);
        }
    }
}

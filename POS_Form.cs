using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Group5_POSToyShop
{
    public partial class POS_Form : Form
    {
        private string connectionString = DatabaseConfig.ConnectionString;
        public List<OrderItem> order = new List<OrderItem>();
        public List<Product> productList = new List<Product>();
        public double total = 0;
        private System.Threading.Timer searchTimer;

        public POS_Form()
        {
            InitializeComponent();
            LoadCategories();
        }

        private void LoadCategories()
        {
            categorySelector.Items.Clear();
            categorySelector.Items.Add("All");

            string query = "SELECT CategoryID, CategoryName FROM dbo.Category";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        categorySelector.Items.Add(reader["CategoryName"].ToString());
                    }
                }
            }

            categorySelector.SelectedIndex = 0;
        }

        private void LoadProducts(string category = "All", string searchTerm = "")
        {
            productPanel.Controls.Clear();
            productList.Clear();

            if (searchTerm == "Search here")
            {
                searchTerm = string.Empty;
            }

            string query = @"
                        SELECT ProductID, ProductName, ProductPrice, ProductStock, ProductImage 
                        FROM dbo.Product
                        WHERE ProductStatus = 1
                        AND (@category = 'All' OR CategoryID = (SELECT CategoryID FROM dbo.Category WHERE CategoryName = @category))
                        AND (@searchTerm = '' OR ProductName LIKE '%' + @searchTerm + '%')
                        ";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@category", category);
                cmd.Parameters.AddWithValue("@searchTerm", searchTerm);

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var product = new Product(
                            Convert.ToInt32(reader["ProductID"]),
                            reader["ProductName"].ToString(),
                            Convert.ToDouble(reader["ProductPrice"]),
                            Convert.ToInt32(reader["ProductStock"]),
                            reader["ProductImage"] as byte[]
                        );
                        productList.Add(product);
                        DisplayProduct(product);
                    }
                }
            }
        }

        private void DisplayProduct(Product product)
        {
            Panel panel = new Panel() { Width = 350, Height = 140, BorderStyle = BorderStyle.None };
            PictureBox pictureBox = new PictureBox() { Width = 140, Height = 110, SizeMode = PictureBoxSizeMode.Zoom, BorderStyle = BorderStyle.None };

            if (product.ImageData != null)
                pictureBox.Image = product.GetImage(); // Set image

            Label nameLabel = new Label() { Text = product.Name, AutoSize = false, Height = 50, Width = 175 };
            Label priceLabel = new Label() { Text = $"{product.Price:##,#.00} THB", AutoSize = true };
            Button addButton = new Button() { Width = 120, Height = 30, Text = "Add to Order" };

            addButton.Click += (sender, e) => AddOrderItem(product);

            panel.Controls.Add(pictureBox);
            panel.Controls.Add(nameLabel);
            panel.Controls.Add(priceLabel);
            panel.Controls.Add(addButton);

            pictureBox.Location = new Point(10, 10);
            nameLabel.Location = new Point(155, 5);
            priceLabel.Location = new Point(155, 55);
            addButton.Location = new Point(155, 80);
            productPanel.Controls.Add(panel);
        }

        private void AddOrderItem(Product product)
        {
            string quantityInput = textQuantity.Text;
            if (!int.TryParse(quantityInput, out int quantity) || quantity <= 0)
            {
                MessageBox.Show("Invalid quantity.");
                return;
            }

            if (product == null || quantity > product.Stock)
            {
                MessageBox.Show("Not enough stock available.");
                return;
            }

            // Reduce stock locally (no database update yet)
            product.Stock -= quantity;
            order.Add(new OrderItem(product.ProductID, product.Name, product.Price, quantity));
            UpdateOrder();
        }

        private void UpdateOrder()
        {
            orderBox.Text = "Order :\r\n";
            total = 0;

            foreach (var item in order)
            {
                orderBox.Text += $"{item.Name} x{item.Quantity} - {item.GetTotal():##,#.00} THB\r\n";
                total += item.GetTotal();
            }

            totalLabel.Text = $"Total: {total:##,0.00} THB";
        }

        public void buttonClear_Click(object sender, EventArgs e)
        {
            // Restore stock in memory (not database yet)
            foreach (var item in order)
            {
                Product product = productList.FirstOrDefault(p => p.Name == item.Name);
                if (product != null)
                {
                    product.Stock += item.Quantity;
                }
            }

            order.Clear();
            orderBox.Text = "";
            total = 0;
            totalLabel.Text = "Total: 0.00 THB";

            LoadProducts(categorySelector.SelectedItem.ToString(), SearchProduct.Text);
        }

        private void categorySelector_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadProducts(categorySelector.SelectedItem.ToString(), SearchProduct.Text);
        }

        private void buttonProceed_Click(object sender, EventArgs e)
        {
            Payment paymentForm = new Payment(orderBox.Text, totalLabel.Text, order, this);
            paymentForm.ShowDialog();
        }

        private bool EmptyEnter = false; // Track if we're just entering empty 
        private void SearchProduct_TextChanged(object sender, EventArgs e)
        {
            // Dispose previous timer if exists
            searchTimer?.Dispose();

            // Skip if this was triggered by entering empty field
            if (EmptyEnter)
            {
                EmptyEnter = false;
                return;
            }

            // Start new timer with 200ms delay
            searchTimer = new System.Threading.Timer(_ =>
            {
                this.Invoke((MethodInvoker)delegate
                {
                    string searchTerm = string.IsNullOrWhiteSpace(SearchProduct.Text)
                        ? ""
                        : SearchProduct.Text;
                    LoadProducts(categorySelector.SelectedItem?.ToString(), searchTerm);
                });
            }, null, 200, System.Threading.Timeout.Infinite);
        }

        private void SearchProduct_Enter(object sender, EventArgs e)
        {
            if (SearchProduct.Text == "Search here") // Default text
            {
                EmptyEnter = true; // Set flag before changing text
                SearchProduct.Text = "";
                SearchProduct.ForeColor = Color.Black;
            }
        }

        private void SearchProduct_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SearchProduct.Text))
            {
                EmptyEnter = true; // Set flag before changing text
                SearchProduct.Text = "Search here";
                SearchProduct.ForeColor = Color.Gray;
            }
        }
    }
}

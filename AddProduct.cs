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
using System.IO;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Group5_POSToyShop
{
    public partial class AddProduct : Form
    {
        private string connectionString = DatabaseConfig.ConnectionString;
        private string imagePath = string.Empty;
        public AddProduct()
        {
            InitializeComponent();
            LoadCategories();
        }

        private void AddProduct_Load(object sender, EventArgs e)
        {

        }

        private void SelectImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                imagePath = openFileDialog.FileName;

                // Display the selected image in the picture box
                try
                {
                    ProductImage.Image = Image.FromFile(imagePath);
                    MessageBox.Show("Image uploaded successfully!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading image: " + ex.Message);
                }
            }
        }

        private void LoadCategories()
        {
            categorySelector.Items.Clear();
            categorySelector.Items.Add("not selected");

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

        private void AddButton_Click(object sender, EventArgs e)
        {
            // Validate inputs
            if (string.IsNullOrWhiteSpace(ProductName.Text) ||
                string.IsNullOrWhiteSpace(ProductCost.Text) ||
                string.IsNullOrWhiteSpace(ProductPrice.Text) ||
                string.IsNullOrWhiteSpace(ProductStock.Text) ||
                string.IsNullOrEmpty(imagePath) ||
                categorySelector.SelectedIndex == 0)
            {
                MessageBox.Show("Please fill all fields and select an image!");
                return;
            }

            try
            {
                // Get values from textboxes
                string productName = ProductName.Text;
                int CategoryID = categorySelector.SelectedIndex;
                bool productStatus = ProductStatus.Checked;
                decimal price = Convert.ToDecimal(ProductPrice.Text);
                decimal cost = Convert.ToDecimal(ProductCost.Text);
                int stock = Convert.ToInt32(ProductStock.Text);

                // Insert into database
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"INSERT INTO dbo.Product 
                        (ProductName, ProductCost, ProductPrice, ProductStock, CategoryID, ProductImage, ProductStatus) 
                        VALUES 
                        (@ProductName, @Cost, @Price, @Stock, @Category, @Image, @Status)";

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@ProductName", productName);
                    command.Parameters.Add("@Cost", SqlDbType.Money).Value = cost;
                    command.Parameters.Add("@Price", SqlDbType.Money).Value = price;
                    command.Parameters.AddWithValue("@Stock", stock);
                    command.Parameters.AddWithValue("@Category", CategoryID);

                    byte[] imageBytes = File.ReadAllBytes(imagePath);
                    command.Parameters.AddWithValue("@image", imageBytes);
                    command.Parameters.AddWithValue("@Status", productStatus);

                    connection.Open();
                    int result = command.ExecuteNonQuery();

                    if (result > 0)
                    {
                        MessageBox.Show("Product added successfully!");
                        ProductName.Clear();
                        ProductCost.Clear();
                        ProductPrice.Clear();
                        ProductStock.Clear();
                        ProductImage.Image = null;
                        imagePath = string.Empty;
                    }
                    else
                    {
                        MessageBox.Show("Failed to add product!");
                    }
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numeric values for ID, Price, and Stock!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}

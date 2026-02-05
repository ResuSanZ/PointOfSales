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
    public partial class EditProduct : Form
    {
        private string connectionString = DatabaseConfig.ConnectionString;
        private string imagePath = string.Empty;
        private string productId;
        public EditProduct(string productId)
        {
            InitializeComponent();
            this.productId = productId;
            LoadCategories();
            LoadProductData();
        }

        private void LoadProductData()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT ProductName, ProductCost, ProductPrice, ProductStock, 
                                    CategoryID, ProductImage, ProductStatus 
                             FROM dbo.Product WHERE ProductID = @ProductID";

                    SqlCommand cmd = new SqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@ProductID", productId);

                    connection.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        ProductName.Text = reader["ProductName"].ToString();
                        ProductCost.Text = Convert.ToDecimal(reader["ProductCost"]).ToString("0.00");
                        ProductPrice.Text = Convert.ToDecimal(reader["ProductPrice"]).ToString("0.00");
                        ProductStock.Text = reader["ProductStock"].ToString();
                        ProductStatus.Checked = Convert.ToBoolean(reader["ProductStatus"]);

                        int categoryID = Convert.ToInt32(reader["CategoryID"]);
                        categorySelector.SelectedIndex = categoryID; // Assuming category index matches ID

                        // Load and display the image
                        if (reader["ProductImage"] != DBNull.Value)
                        {
                            byte[] imageBytes = (byte[])reader["ProductImage"];
                            using (MemoryStream ms = new MemoryStream(imageBytes))
                            {
                                ProductImage.Image = Image.FromStream(ms);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading product data: " + ex.Message);
            }
        }

        private void EditProduct_Load(object sender, EventArgs e)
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

        private void EditButton_Click(object sender, EventArgs e)
        {
            try
            {
                string productName = ProductName.Text;
                decimal cost = Convert.ToDecimal(ProductCost.Text);
                decimal price = Convert.ToDecimal(ProductPrice.Text);
                int stock = Convert.ToInt32(ProductStock.Text);
                int categoryID = categorySelector.SelectedIndex;
                bool productStatus = ProductStatus.Checked;

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    // Start building the query
                    string query = @"UPDATE dbo.Product 
                             SET ProductName = @ProductName, 
                                 ProductCost = @Cost, 
                                 ProductPrice = @Price, 
                                 ProductStock = @Stock, 
                                 CategoryID = @Category, 
                                 ProductStatus = @Status";

                    bool updateImage = !string.IsNullOrEmpty(imagePath);
                    if (updateImage)
                    {
                        query += ", ProductImage = @Image";
                    }

                    query += " WHERE ProductID = @ProductID"; // Make sure correct product is updated

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@ProductID", productId);
                    command.Parameters.AddWithValue("@ProductName", productName);
                    command.Parameters.Add("@Cost", SqlDbType.Money).Value = cost;
                    command.Parameters.Add("@Price", SqlDbType.Money).Value = price;
                    command.Parameters.AddWithValue("@Stock", stock);
                    command.Parameters.AddWithValue("@Category", categoryID);
                    command.Parameters.AddWithValue("@Status", productStatus);

                    if (updateImage) // If a new image was selected
                    {
                        byte[] imageBytes = File.ReadAllBytes(imagePath);
                        command.Parameters.AddWithValue("@Image", imageBytes);
                    }

                    connection.Open();
                    int result = command.ExecuteNonQuery();

                    if (result > 0)
                    {
                        MessageBox.Show("Product updated successfully!");
                        this.DialogResult = DialogResult.OK; // Close form and refresh
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Failed to update product!");
                    }
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numeric values for Cost, Price, and Stock!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}

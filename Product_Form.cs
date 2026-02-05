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

namespace Group5_POSToyShop
{
    public partial class Product_Form : Form
    {
        private string connectionString = DatabaseConfig.ConnectionString;
        public Product_Form()
        {
            InitializeComponent();
            LoadProducts();
        }
        private void Product_Form_Load(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void LoadProducts(string search = "")
        {
            try
            {
                // Clear existing data but keep column definitions
                dataGridView1.Rows.Clear();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT ProductID, ProductName, ProductCost, ProductPrice, 
                            ProductStock, CategoryID, ProductImage, ProductStatus 
                            FROM dbo.Product
                            WHERE ProductName LIKE @Search";

                    SqlCommand cmd = new SqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@Search", "%" + search + "%");

                    connection.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        // Add a new row with the correct column mapping
                        int rowIndex = dataGridView1.Rows.Add();
                        DataGridViewRow row = dataGridView1.Rows[rowIndex];

                        row.Cells["ProductID"].Value = reader["ProductID"];
                        row.Cells["ProductName"].Value = reader["ProductName"];
                        row.Cells["ProductCost"].Value = string.Format("{0:0.00}", reader["ProductCost"]);
                        row.Cells["ProductPrice"].Value = string.Format("{0:0.00}", reader["ProductPrice"]);
                        row.Cells["ProductStock"].Value = reader["ProductStock"];
                        row.Cells["CategoryID"].Value = reader["CategoryID"];
                        row.Cells["ProductStatus"].Value = reader["ProductStatus"];
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading products: {ex.Message}", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ProductDataTable_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string productId = dataGridView1.Rows[e.RowIndex].Cells["ProductID"].Value.ToString();

                if (dataGridView1.Columns[e.ColumnIndex].Name == "Delete")
                {
                    DeleteProduct(productId);
                }
                else if (dataGridView1.Columns[e.ColumnIndex].Name == "Edit")
                {
                    EditProductImage(productId);
                }
            }
        }

        private void DeleteProduct(string productId)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to delete this product?",
                                                  "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        string query = "DELETE FROM dbo.Product WHERE ProductID = @ProductID";

                        SqlCommand cmd = new SqlCommand(query, connection);
                        cmd.Parameters.AddWithValue("@ProductID", productId);

                        connection.Open();
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Product deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadProducts(); // Refresh data grid
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting product: {ex.Message}", "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void EditProductImage(string productId)
        {
            // Create an instance of the AddProduct form
            EditProduct EditForm = new EditProduct(productId);

            // Show the form as a modal dialog
            DialogResult result = EditForm.ShowDialog();

            // Optional: Check if the form was closed with OK (after saving)
            if (result == DialogResult.OK)
            {
                // Refresh your product list if needed
                LoadProducts();
            }
        }

        private void Reload_Click(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void add_button_Click(object sender, EventArgs e)
        {
            // Create an instance of the AddProduct form
            AddProduct addForm = new AddProduct();

            // Show the form as a modal dialog
            DialogResult result = addForm.ShowDialog();

            // Optional: Check if the form was closed with OK (after saving)
            if (result == DialogResult.OK)
            {
                // Refresh your product list if needed
                LoadProducts();
            }
        }
        private void SearchProduct_TextChanged(object sender, EventArgs e)
        {
            LoadProducts(SearchMember.Text);
        }

        private void SearchProduct_Enter(object sender, EventArgs e)
        {
            if (SearchMember.Text == "Search here") // Default text
            {
                SearchMember.Text = "";
                SearchMember.ForeColor = Color.Black; // Change text color when active
            }
        }

        private void SearchProduct_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SearchMember.Text))
            {
                SearchMember.Text = "Search here";
                SearchMember.ForeColor = Color.Gray; // Show placeholder text
                LoadProducts();
            }
        }

        private void EditCategory_Click(object sender, EventArgs e)
        {
            EditCategory EditCategory_Form = new EditCategory();
            DialogResult result = EditCategory_Form.ShowDialog();
        }
    }
}

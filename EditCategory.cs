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

namespace Group5_POSToyShop
{
    public partial class EditCategory : Form
    {
        private string connectionString = DatabaseConfig.ConnectionString;

        public EditCategory()
        {
            InitializeComponent();
            LoadCategories();
        }

        private void LoadCategories()
        {
            try
            {
                dataGridView1.Rows.Clear();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT CategoryID, CategoryName FROM dbo.Category";

                    SqlCommand cmd = new SqlCommand(query, connection);

                    connection.Open();
                    SqlDataReader reader = cmd.ExecuteReader();


                    while (reader.Read())
                    {
                        // Add a new row with the correct column mapping
                        int rowIndex = dataGridView1.Rows.Add();
                        DataGridViewRow row = dataGridView1.Rows[rowIndex];

                        row.Cells["CategoryID"].Value = reader["CategoryID"];
                        row.Cells["CategoryName"].Value = reader["CategoryName"];
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading categories: {ex.Message}", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddCategory_Click(object sender, EventArgs e)
        {
            string newCategoryName = Microsoft.VisualBasic.Interaction.InputBox("Input your new Category Name", "New Category", "-- something --");

            // Check if the user entered a valid category name (not empty or the default)
            if (string.IsNullOrWhiteSpace(newCategoryName) || newCategoryName == "-- something --")
            {
                MessageBox.Show("Invalid category name. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    // Prepare the insert query
                    string insertQuery = @"INSERT INTO dbo.Category (CategoryName) VALUES (@CategoryName)";

                    SqlCommand cmd = new SqlCommand(insertQuery, connection);
                    cmd.Parameters.AddWithValue("@CategoryName", newCategoryName);

                    connection.Open();
                    cmd.ExecuteNonQuery();  // Execute the insert command

                    MessageBox.Show("Category added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Refresh the categories in the DataGridView
                    LoadCategories();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding category: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string CategoryID = dataGridView1.Rows[e.RowIndex].Cells["CategoryID"].Value.ToString();

                if (dataGridView1.Columns[e.ColumnIndex].Name == "Delete")
                {
                    DeleteCategory(CategoryID);
                }
                else if (dataGridView1.Columns[e.ColumnIndex].Name == "Edit")
                {
                    EditCategoryName(CategoryID);

                }
            }
        }
        private void EditCategoryName(string CategoryID)
        {
            // Show the InputBox to get the new category name
            string newCategoryName = Microsoft.VisualBasic.Interaction.InputBox(
                "Input your new Category Name",    // Message
                "Edit Category",                   // Title
                "-- something --");                // Default text

            // Check if the user entered a valid category name (not empty or the default)
            if (string.IsNullOrWhiteSpace(newCategoryName) || newCategoryName == "-- something --")
            {
                MessageBox.Show("Invalid category name. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Update the category name in the database
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    // SQL Update query to update the category name
                    string query = @"UPDATE dbo.Category
                             SET CategoryName = @CategoryName
                             WHERE CategoryID = @CategoryID";

                    // Create and configure the SqlCommand
                    SqlCommand cmd = new SqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@CategoryName", newCategoryName);
                    cmd.Parameters.AddWithValue("@CategoryID", CategoryID);

                    // Open the connection, execute the query, and close the connection
                    connection.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Category name updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Category update failed. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    LoadCategories();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating category: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteCategory(string CategoryID)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to delete this product?",
                                                  "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        string query = "DELETE FROM dbo.Category WHERE CategoryID = @CategoryID";

                        SqlCommand cmd = new SqlCommand(query, connection);
                        cmd.Parameters.AddWithValue("@CategoryID", CategoryID);

                        connection.Open();
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Product deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadCategories(); // Refresh data grid
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting product: {ex.Message}", "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

    }
}

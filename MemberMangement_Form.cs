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
    public partial class MemberMangement_Form : Form
    {
        private string connectionString = DatabaseConfig.ConnectionString;

        public MemberMangement_Form()
        {
            InitializeComponent();
            LoadMembers();
        }
        private void Product_Form_Load(object sender, EventArgs e)
        {
            LoadMembers();
        }

        private void LoadMembers(string searchQuery = "")
        {
            try
            {
                dataGridView1.Rows.Clear();  // Clear existing rows while keeping column definitions

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string member_address = "";
                    string member_tax_address = "";

                    // Modify the query to support filtering
                    string query = @"SELECT *
                              FROM dbo.Member 
                              WHERE ([MemberFname] LIKE @Search OR 
                                     [MemberLname] LIKE @Search OR 
                                     [MemberEmail] LIKE @Search OR 
                                     [Member_Phone] LIKE @Search)";

                    SqlCommand cmd = new SqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@Search", $"%{searchQuery}%");

                    connection.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        // Construct full addresses
                        member_address = $"{reader["Member_House_ID"]} {reader["Member_Soi"]} {reader["Member_Road"]} {reader["Member_Subdis"]} {reader["Member_Dis"]} {reader["Member_Prov"]} {reader["Member_Postnum"]}";
                        member_tax_address = $"{reader["Member_Tax_House_ID"]} {reader["Member_Tax_Soi"]} {reader["Member_Tax_Road"]} {reader["Member_Tax_Subdis"]} {reader["Member_Tax_Dis"]} {reader["Member_Tax_Prov"]} {reader["Member_Tax_Postnum"]}";

                        int rowIndex = dataGridView1.Rows.Add();
                        DataGridViewRow row = dataGridView1.Rows[rowIndex];

                        row.Cells["MemberID"].Value = reader["MemberID"];
                        row.Cells["MemberName"].Value = reader["MemberFname"];
                        row.Cells["MemberLname"].Value = reader["MemberLname"];
                        row.Cells["MemberEmail"].Value = reader["MemberEmail"];
                        row.Cells["MemberPhone"].Value = reader["Member_Phone"];
                        row.Cells["MemberAddress"].Value = member_address;
                        row.Cells["MemberTaxAddress"].Value = member_tax_address;
                        row.Cells["TaxPhone"].Value = reader["Member_Tax_Phone"];
                        row.Cells["ProductStatus"].Value = reader["Member_Status"];
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading members: {ex.Message}", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ProductDataTable_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string memberId = dataGridView1.Rows[e.RowIndex].Cells["MemberID"].Value.ToString();  // Assuming you're using "MemberID" column for members

                if (dataGridView1.Columns[e.ColumnIndex].Name == "Delete")
                {
                    DeleteMember(memberId);
                }
                else if (dataGridView1.Columns[e.ColumnIndex].Name == "Edit")
                {
                    EditMember(memberId);
                }
            }
        }
        private void DeleteMember(string memberId)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to delete this member?",
                                                  "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        string query = "DELETE FROM dbo.Member WHERE MemberID = @MemberID"; // Assuming dbo.Members table

                        SqlCommand cmd = new SqlCommand(query, connection);
                        cmd.Parameters.AddWithValue("@MemberID", memberId);

                        connection.Open();
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Member deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadMembers(); // Refresh data grid
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting member: {ex.Message}", "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void EditMember(string memberId)
        {
            // Create an instance of the EditMemberForm (assuming the form name is EditMemberForm)
            EditMember editForm = new EditMember(memberId);

            // Show the form as a modal dialog
            DialogResult result = editForm.ShowDialog();
            LoadMembers();
        }


        private void Reload_Click(object sender, EventArgs e)
        {
            LoadMembers();  // Assuming LoadMembers() is your method to load data from the database into the grid
        }

        private void add_button_Click(object sender, EventArgs e)
        {
            // Create an instance of the AddProduct form
            AddMember AddForm = new AddMember();

            // Show the form as a modal dialog
            DialogResult result = AddForm.ShowDialog();
            LoadMembers();
        }

        private void SearchMember_TextChanged(object sender, EventArgs e)
        {
            LoadMembers(SearchMember.Text);
        }

        private void SearchMember_Enter(object sender, EventArgs e)
        {
            if (SearchMember.Text == "Search here") // Default text
            {
                SearchMember.Text = "";
                SearchMember.ForeColor = Color.Black; // Change text color when active
            }
        }

        private void SearchMember_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SearchMember.Text))
            {
                SearchMember.Text = "Search here";
                SearchMember.ForeColor = Color.Gray; // Show placeholder text
                LoadMembers("");
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
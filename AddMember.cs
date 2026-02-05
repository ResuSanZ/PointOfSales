using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Group5_POSToyShop
{
    public partial class AddMember : Form
    {
        private string connectionString = DatabaseConfig.ConnectionString;

        public AddMember()
        {
            InitializeComponent();
        }

        // Insert new member into the database
        private void add_button_Click(object sender, EventArgs e)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO dbo.Member (
                                    MemberFname, MemberLname, MemberEmail, Member_Phone,
                                    Member_House_ID, Member_Soi, Member_Road, Member_Subdis, Member_Dis, Member_Prov, Member_Postnum,
                                    Member_Tax_House_ID, Member_Tax_Soi, Member_Tax_Road, Member_Tax_Subdis, Member_Tax_Dis, Member_Tax_Prov, Member_Tax_Postnum,
                                    Member_Tax_Phone, Member_Status)
                                VALUES (
                                    @Fname, @Lname, @Email, @Phone,
                                    @House, @Soi, @Road, @Subdis, @Dis, @Prov, @Post,
                                    @TaxHouse, @TaxSoi, @TaxRoad, @TaxSubdis, @TaxDis, @TaxProv, @TaxPost,
                                    @TaxPhone, @Status)";
                SqlCommand cmd = new SqlCommand(query, connection);

                // Bind values from form fields
                cmd.Parameters.AddWithValue("@Fname", MemberFirstname.Text);
                cmd.Parameters.AddWithValue("@Lname", MemberLastname.Text);
                cmd.Parameters.AddWithValue("@Email", MemberEmail.Text);
                cmd.Parameters.AddWithValue("@Phone", MemberPhone.Text);
                cmd.Parameters.AddWithValue("@House", MemberHouseID.Text);
                cmd.Parameters.AddWithValue("@Soi", MemberSoi.Text);
                cmd.Parameters.AddWithValue("@Road", MemberRoad.Text);
                cmd.Parameters.AddWithValue("@Subdis", MemberSubdis.Text);
                cmd.Parameters.AddWithValue("@Dis", MemberDis.Text);
                cmd.Parameters.AddWithValue("@Prov", MemberProv.Text);
                cmd.Parameters.AddWithValue("@Post", MemberPostnum.Text);

                cmd.Parameters.AddWithValue("@TaxHouse", Member_Tax_HouseID.Text);
                cmd.Parameters.AddWithValue("@TaxSoi", Member_Tax_Soi.Text);
                cmd.Parameters.AddWithValue("@TaxRoad", Member_Tax_Road.Text);
                cmd.Parameters.AddWithValue("@TaxSubdis", Member_Tax_Subdis.Text);
                cmd.Parameters.AddWithValue("@TaxDis", Member_Tax_Dis.Text);
                cmd.Parameters.AddWithValue("@TaxProv", Member_Tax_Prov.Text);
                cmd.Parameters.AddWithValue("@TaxPost", Member_Tax_Postnum.Text);
                cmd.Parameters.AddWithValue("@TaxPhone", Member_Tax_Phone.Text);

                cmd.Parameters.AddWithValue("@Status", MemberStatus.Checked);

                try
                {
                    connection.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Member added successfully!");
                        this.Close(); // Close form after adding
                    }
                    else
                    {
                        MessageBox.Show("Failed to add member.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error adding member: " + ex.Message);
                }
            }
        }

        private void SameAddress_CheckedChanged(object sender, EventArgs e)
        {
            bool isChecked = SameAddress.Checked;
            Member_Tax_Soi.Enabled = !isChecked;
            Member_Tax_Road.Enabled = !isChecked;
            Member_Tax_Subdis.Enabled = !isChecked;
            Member_Tax_Dis.Enabled = !isChecked;
            Member_Tax_Prov.Enabled = !isChecked;
            Member_Tax_Postnum.Enabled = !isChecked;
            Member_Tax_HouseID.Enabled = !isChecked;
            Member_Tax_Phone.Enabled = !isChecked;

            if (isChecked)
            {
                Member_Tax_HouseID.Text = MemberHouseID.Text;
                Member_Tax_Soi.Text = MemberSoi.Text;
                Member_Tax_Road.Text = MemberRoad.Text;
                Member_Tax_Subdis.Text = MemberSubdis.Text;
                Member_Tax_Dis.Text = MemberDis.Text;
                Member_Tax_Prov.Text = MemberProv.Text;
                Member_Tax_Postnum.Text = MemberPostnum.Text;
                Member_Tax_Phone.Text = MemberPhone.Text;
            }
        }
    }
}
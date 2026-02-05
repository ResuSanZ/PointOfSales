using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Group5_POSToyShop
{
    public partial class EditMember : Form
    {
        private string connectionString = DatabaseConfig.ConnectionString;
        private string memberId;

        public EditMember(string memberId)
        {
            InitializeComponent();
            this.memberId = memberId;
            LoadMemberData();
        }

        private void LoadMemberData()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"SELECT MemberFname, MemberLname, MemberEmail, 
                                        Member_House_ID, Member_Soi, Member_Road, Member_Subdis, Member_Dis, Member_Prov, Member_Postnum, Member_Phone,
                                        Member_Tax_House_ID, Member_Tax_Soi, Member_Tax_Road, Member_Tax_Subdis, Member_Tax_Dis, Member_Tax_Prov, Member_Tax_Postnum,
                                        Member_Tax_Phone, Member_Status
                                 FROM dbo.Member WHERE MemberID = @MemberID";
                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@MemberID", memberId);

                try
                {
                    connection.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        MemberStatus.Checked = Convert.ToBoolean(reader["Member_Status"]);
                        MemberFirstname.Text = reader["MemberFname"].ToString();
                        MemberLastname.Text = reader["MemberLname"].ToString();
                        MemberEmail.Text = reader["MemberEmail"].ToString();

                        MemberHouseID.Text = reader["Member_House_ID"].ToString();
                        MemberSoi.Text = reader["Member_Soi"].ToString();
                        MemberRoad.Text = reader["Member_Road"].ToString();
                        MemberSubdis.Text = reader["Member_Subdis"].ToString();
                        MemberDis.Text = reader["Member_Dis"].ToString();
                        MemberProv.Text = reader["Member_Prov"].ToString();
                        MemberPostnum.Text = reader["Member_Postnum"].ToString();
                        MemberPhone.Text = reader["Member_Phone"].ToString();

                        Member_Tax_HouseID.Text = reader["Member_Tax_House_ID"].ToString();
                        Member_Tax_Soi.Text = reader["Member_Tax_Soi"].ToString();
                        Member_Tax_Road.Text = reader["Member_Tax_Road"].ToString();
                        Member_Tax_Subdis.Text = reader["Member_Tax_Subdis"].ToString();
                        Member_Tax_Dis.Text = reader["Member_Tax_Dis"].ToString();
                        Member_Tax_Prov.Text = reader["Member_Tax_Prov"].ToString();
                        Member_Tax_Postnum.Text = reader["Member_Tax_Postnum"].ToString();
                        Member_Tax_Phone.Text = reader["Member_Tax_Phone"].ToString();
                    }
                    reader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading member data: " + ex.Message);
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

        private void update_button_Click(object sender, EventArgs e)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"UPDATE dbo.Member SET 
                                    MemberFname = @Fname, MemberLname = @Lname, MemberEmail = @Email,
                                    Member_House_ID = @House, Member_Soi = @Soi, Member_Road = @Road, 
                                    Member_Subdis = @Subdis, Member_Dis = @Dis, Member_Prov = @Prov, Member_Postnum = @Post, Member_Phone = @Phone,
                                    Member_Tax_House_ID = @TaxHouse, Member_Tax_Soi = @TaxSoi, Member_Tax_Road = @TaxRoad, 
                                    Member_Tax_Subdis = @TaxSubdis, Member_Tax_Dis = @TaxDis, Member_Tax_Prov = @TaxProv, Member_Tax_Postnum = @TaxPost,
                                    Member_Tax_Phone = @TaxPhone, Member_Status = @Status
                                 WHERE MemberID = @MemberID";
                SqlCommand cmd = new SqlCommand(query, connection);

                cmd.Parameters.AddWithValue("@MemberID", memberId);
                cmd.Parameters.AddWithValue("@Fname", MemberFirstname.Text);
                cmd.Parameters.AddWithValue("@Lname", MemberLastname.Text);
                cmd.Parameters.AddWithValue("@Email", MemberEmail.Text);
                cmd.Parameters.AddWithValue("@House", MemberHouseID.Text);
                cmd.Parameters.AddWithValue("@Soi", MemberSoi.Text);
                cmd.Parameters.AddWithValue("@Road", MemberRoad.Text);
                cmd.Parameters.AddWithValue("@Subdis", MemberSubdis.Text);
                cmd.Parameters.AddWithValue("@Dis", MemberDis.Text);
                cmd.Parameters.AddWithValue("@Prov", MemberProv.Text);
                cmd.Parameters.AddWithValue("@Post", MemberPostnum.Text);
                cmd.Parameters.AddWithValue("@Phone", MemberPhone.Text);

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
                        MessageBox.Show("Member updated successfully!");
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("No changes were made.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating member: " + ex.Message);
                }
            }
        }
    }
}

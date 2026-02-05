using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Group5_POSToyShop
{
    public partial class Login : Form
    {
        private readonly (string username, string password)[] users =
        {
            ("admin", "1234"),
            ("user", "password"),
            ("test", "test123")
        };
        public Login()
        {
            InitializeComponent();
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            foreach (var user in users)
            {
                if (user.username == username && user.password == password)
                {
                    MessageBox.Show("Login Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Hide();
                    Main mainForm = new Main(); // Assuming you have a main form
                    mainForm.Show();
                    return;
                }
            }

            MessageBox.Show("Invalid Username or Password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
    
}

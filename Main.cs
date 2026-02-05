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
    public partial class Main : Form
    {
        public int current = 0;
        private bool isMenuCollapsed = false;
        public Main()
        {
            InitializeComponent();
            loadform(new POS_Form());
            if (current == 0)
            {
                pictureHome.BackColor = Color.MediumPurple;
            }
        }

        public void loadform(object Form)
        {
            if (this.mainpanel.Controls.Count > 0)
                this.mainpanel.Controls.RemoveAt(0);
            Form f = Form as Form;
            f.TopLevel = false;
            f.Dock = DockStyle.Fill;
            this.mainpanel.Controls.Add(f);
            this.mainpanel.Tag = f;
            f.Show();
        }


        #region UI Action
        private void pictureMenu_Click(object sender, EventArgs e)
        {
            timerUI.Start();
        }

        private void timerUI_Tick(object sender, EventArgs e)
        {
            if (isMenuCollapsed)
            {
                panelSidemenu.Width += 18; // Expand
                if (panelSidemenu.Width >= 171)
                {
                    panelSidemenu.Width = 171;
                    timerUI.Stop();
                    isMenuCollapsed = false;
                }
            }
            else
            {
                panelSidemenu.Width -= 18; // Collapse
                if (panelSidemenu.Width <= 48)
                {
                    panelSidemenu.Width = 48;
                    timerUI.Stop();
                    isMenuCollapsed = true;
                }
            }
        }

        private void pictureMember_MouseHover(object sender, EventArgs e)
        {
            if (current != 1)
                pictureMember.BackColor = Color.LightPink;
        }

        private void pictureProduct_MouseHover(object sender, EventArgs e)
        {
            if (current != 2)
                pictureProduct.BackColor = Color.LightPink;
        }

        private void pictureDashboard_MouseHover(object sender, EventArgs e)
        {
            if (current != 3)
                pictureDashboard.BackColor = Color.LightPink;
        }

        private void pictureHome_MouseMove(object sender, MouseEventArgs e)
        {
            if (current != 0)
                pictureHome.BackColor = Color.LightPink;
        }
        private void pictureReport_MouseHover(object sender, EventArgs e)
        {
            if (current != 4)
                pictureReport.BackColor = Color.LightPink;
        }

        private void pictureReport_MouseLeave(object sender, EventArgs e)
        {
            if (current != 4)
                pictureReport.BackColor = Color.Transparent;
        }

        private void pictureMember_MouseLeave(object sender, EventArgs e)
        {
            if (current != 1)
                pictureMember.BackColor = Color.Transparent;
        }

        private void pictureProduct_MouseLeave(object sender, EventArgs e)
        {
            if (current != 2)
                pictureProduct.BackColor = Color.Transparent;
        }

        private void pictureDashboard_MouseLeave(object sender, EventArgs e)
        {
            if (current != 3)
                pictureDashboard.BackColor = Color.Transparent;
        }

        private void pictureHome_MouseLeave(object sender, EventArgs e)
        {
            if (current != 0)
                pictureHome.BackColor = Color.Transparent;
        }

        private void pictureMember_Click(object sender, EventArgs e)
        {
            if (current != 1)
            {
                loadform(new MemberMangement_Form());
                pictureMember.BackColor = Color.MediumPurple;
                current = 1;
                pictureHome.BackColor = Color.Transparent;
                pictureProduct.BackColor = Color.Transparent;
                pictureDashboard.BackColor = Color.Transparent;
                pictureReport.BackColor = Color.Transparent;
            }
        }

        private void pictureHome_Click(object sender, EventArgs e)
        {
            if (current != 0)
            {
                loadform(new POS_Form());
                pictureHome.BackColor = Color.MediumPurple;
                current = 0;
                pictureMember.BackColor = Color.Transparent;
                pictureProduct.BackColor = Color.Transparent;
                pictureDashboard.BackColor = Color.Transparent;
                pictureReport.BackColor = Color.Transparent;
            }
        }

        private void pictureProduct_Click(object sender, EventArgs e)
        {
            if (current != 2)
            {
                loadform(new Product_Form());
                pictureProduct.BackColor = Color.MediumPurple;
                current = 2;
                pictureHome.BackColor = Color.Transparent;
                pictureMember.BackColor = Color.Transparent;
                pictureDashboard.BackColor = Color.Transparent;
                pictureReport.BackColor = Color.Transparent;
            }
        }

        private void pictureDashboard_Click(object sender, EventArgs e)
        {
            if (current != 3)
            {
                loadform(new Dashboard_Form());
                pictureDashboard.BackColor = Color.MediumPurple;
                current = 3;
                pictureHome.BackColor = Color.Transparent;
                pictureMember.BackColor = Color.Transparent;
                pictureProduct.BackColor = Color.Transparent;
                pictureReport.BackColor = Color.Transparent;
            }
        }

        private void pictureReport_Click(object sender, EventArgs e)
        {
            if (current != 4)
            {
                loadform(new Report_Form());
                pictureReport.BackColor = Color.MediumPurple;
                current = 4;
                pictureHome.BackColor = Color.Transparent;
                pictureMember.BackColor = Color.Transparent;
                pictureProduct.BackColor = Color.Transparent;
                pictureDashboard.BackColor = Color.Transparent;
            }
        }
        #endregion

        private void Main_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        
    }
}
namespace Group5_POSToyShop
{
    partial class Main
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.panelSidemenu = new System.Windows.Forms.Panel();
            this.mainpanel = new System.Windows.Forms.Panel();
            this.timerUI = new System.Windows.Forms.Timer(this.components);
            this.pictureReport = new System.Windows.Forms.PictureBox();
            this.pictureDashboard = new System.Windows.Forms.PictureBox();
            this.pictureProduct = new System.Windows.Forms.PictureBox();
            this.pictureMember = new System.Windows.Forms.PictureBox();
            this.pictureHome = new System.Windows.Forms.PictureBox();
            this.pictureMenu = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            this.panelSidemenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureReport)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureDashboard)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureProduct)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureMember)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureHome)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureMenu)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.SlateBlue;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.pictureMenu);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1263, 48);
            this.panel1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Nirmala UI", 24F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(529, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(223, 45);
            this.label1.TabIndex = 2;
            this.label1.Text = "POS ToyStore";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // panelSidemenu
            // 
            this.panelSidemenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panelSidemenu.Controls.Add(this.pictureReport);
            this.panelSidemenu.Controls.Add(this.pictureDashboard);
            this.panelSidemenu.Controls.Add(this.pictureProduct);
            this.panelSidemenu.Controls.Add(this.pictureMember);
            this.panelSidemenu.Controls.Add(this.pictureHome);
            this.panelSidemenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSidemenu.Location = new System.Drawing.Point(0, 48);
            this.panelSidemenu.Name = "panelSidemenu";
            this.panelSidemenu.Size = new System.Drawing.Size(171, 571);
            this.panelSidemenu.TabIndex = 1;
            // 
            // mainpanel
            // 
            this.mainpanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.mainpanel.BackColor = System.Drawing.Color.White;
            this.mainpanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainpanel.Location = new System.Drawing.Point(171, 48);
            this.mainpanel.Name = "mainpanel";
            this.mainpanel.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.mainpanel.Size = new System.Drawing.Size(1092, 571);
            this.mainpanel.TabIndex = 2;
            // 
            // timerUI
            // 
            this.timerUI.Interval = 15;
            this.timerUI.Tick += new System.EventHandler(this.timerUI_Tick);
            // 
            // pictureReport
            // 
            this.pictureReport.BackColor = System.Drawing.Color.Transparent;
            this.pictureReport.Image = global::Group5_POSToyShop.Properties.Resources.Report_removebg_preview;
            this.pictureReport.Location = new System.Drawing.Point(4, 189);
            this.pictureReport.Name = "pictureReport";
            this.pictureReport.Size = new System.Drawing.Size(164, 39);
            this.pictureReport.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureReport.TabIndex = 5;
            this.pictureReport.TabStop = false;
            this.pictureReport.Click += new System.EventHandler(this.pictureReport_Click);
            this.pictureReport.MouseLeave += new System.EventHandler(this.pictureReport_MouseLeave);
            this.pictureReport.MouseHover += new System.EventHandler(this.pictureReport_MouseHover);
            // 
            // pictureDashboard
            // 
            this.pictureDashboard.BackColor = System.Drawing.Color.Transparent;
            this.pictureDashboard.Image = global::Group5_POSToyShop.Properties.Resources._41;
            this.pictureDashboard.Location = new System.Drawing.Point(4, 144);
            this.pictureDashboard.Name = "pictureDashboard";
            this.pictureDashboard.Size = new System.Drawing.Size(162, 39);
            this.pictureDashboard.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureDashboard.TabIndex = 4;
            this.pictureDashboard.TabStop = false;
            this.pictureDashboard.Click += new System.EventHandler(this.pictureDashboard_Click);
            this.pictureDashboard.MouseLeave += new System.EventHandler(this.pictureDashboard_MouseLeave);
            this.pictureDashboard.MouseHover += new System.EventHandler(this.pictureDashboard_MouseHover);
            // 
            // pictureProduct
            // 
            this.pictureProduct.BackColor = System.Drawing.Color.Transparent;
            this.pictureProduct.Image = global::Group5_POSToyShop.Properties.Resources._31;
            this.pictureProduct.Location = new System.Drawing.Point(4, 99);
            this.pictureProduct.Name = "pictureProduct";
            this.pictureProduct.Size = new System.Drawing.Size(162, 39);
            this.pictureProduct.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureProduct.TabIndex = 3;
            this.pictureProduct.TabStop = false;
            this.pictureProduct.Click += new System.EventHandler(this.pictureProduct_Click);
            this.pictureProduct.MouseLeave += new System.EventHandler(this.pictureProduct_MouseLeave);
            this.pictureProduct.MouseHover += new System.EventHandler(this.pictureProduct_MouseHover);
            // 
            // pictureMember
            // 
            this.pictureMember.BackColor = System.Drawing.Color.Transparent;
            this.pictureMember.Image = global::Group5_POSToyShop.Properties.Resources._21;
            this.pictureMember.Location = new System.Drawing.Point(4, 54);
            this.pictureMember.Name = "pictureMember";
            this.pictureMember.Size = new System.Drawing.Size(162, 39);
            this.pictureMember.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureMember.TabIndex = 2;
            this.pictureMember.TabStop = false;
            this.pictureMember.Click += new System.EventHandler(this.pictureMember_Click);
            this.pictureMember.MouseLeave += new System.EventHandler(this.pictureMember_MouseLeave);
            this.pictureMember.MouseHover += new System.EventHandler(this.pictureMember_MouseHover);
            // 
            // pictureHome
            // 
            this.pictureHome.BackColor = System.Drawing.Color.Transparent;
            this.pictureHome.Image = global::Group5_POSToyShop.Properties.Resources._11;
            this.pictureHome.Location = new System.Drawing.Point(4, 9);
            this.pictureHome.Name = "pictureHome";
            this.pictureHome.Size = new System.Drawing.Size(162, 39);
            this.pictureHome.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureHome.TabIndex = 1;
            this.pictureHome.TabStop = false;
            this.pictureHome.Click += new System.EventHandler(this.pictureHome_Click);
            this.pictureHome.MouseLeave += new System.EventHandler(this.pictureHome_MouseLeave);
            this.pictureHome.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pictureHome_MouseMove);
            // 
            // pictureMenu
            // 
            this.pictureMenu.BackColor = System.Drawing.Color.Transparent;
            this.pictureMenu.Image = global::Group5_POSToyShop.Properties.Resources._5;
            this.pictureMenu.Location = new System.Drawing.Point(3, 0);
            this.pictureMenu.Name = "pictureMenu";
            this.pictureMenu.Size = new System.Drawing.Size(44, 44);
            this.pictureMenu.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureMenu.TabIndex = 0;
            this.pictureMenu.TabStop = false;
            this.pictureMenu.Click += new System.EventHandler(this.pictureMenu_Click);
            // 
            // Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1263, 619);
            this.Controls.Add(this.mainpanel);
            this.Controls.Add(this.panelSidemenu);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Nirmala UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Main";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ToyShop";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Main_FormClosing);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panelSidemenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureReport)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureDashboard)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureProduct)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureMember)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureHome)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureMenu)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureMenu;
        private System.Windows.Forms.Panel panelSidemenu;
        private System.Windows.Forms.PictureBox pictureProduct;
        private System.Windows.Forms.PictureBox pictureMember;
        private System.Windows.Forms.PictureBox pictureHome;
        private System.Windows.Forms.PictureBox pictureDashboard;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel mainpanel;
        private System.Windows.Forms.Timer timerUI;
        private System.Windows.Forms.PictureBox pictureReport;
    }
}


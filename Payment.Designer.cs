namespace Group5_POSToyShop
{
    partial class Payment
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
            this.textOrder = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.textMember = new System.Windows.Forms.TextBox();
            this.pictureCredit = new System.Windows.Forms.PictureBox();
            this.pictureQR = new System.Windows.Forms.PictureBox();
            this.pictureCash = new System.Windows.Forms.PictureBox();
            this.labelTotal = new System.Windows.Forms.Label();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.buttonConfirm = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureCredit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureQR)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureCash)).BeginInit();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // textOrder
            // 
            this.textOrder.BackColor = System.Drawing.Color.White;
            this.textOrder.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textOrder.Dock = System.Windows.Forms.DockStyle.Left;
            this.textOrder.Font = new System.Drawing.Font("Nirmala UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textOrder.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.textOrder.Location = new System.Drawing.Point(0, 45);
            this.textOrder.Multiline = true;
            this.textOrder.Name = "textOrder";
            this.textOrder.ReadOnly = true;
            this.textOrder.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textOrder.Size = new System.Drawing.Size(195, 373);
            this.textOrder.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(729, 45);
            this.panel1.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Nirmala UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(274, 3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(202, 37);
            this.label1.TabIndex = 0;
            this.label1.Text = "Confirm Order";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(259, 238);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(91, 21);
            this.label2.TabIndex = 5;
            this.label2.Text = "MemberID :";
            // 
            // textMember
            // 
            this.textMember.Location = new System.Drawing.Point(356, 237);
            this.textMember.Name = "textMember";
            this.textMember.Size = new System.Drawing.Size(159, 29);
            this.textMember.TabIndex = 6;
            // 
            // pictureCredit
            // 
            this.pictureCredit.BackColor = System.Drawing.Color.White;
            this.pictureCredit.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pictureCredit.Image = global::Group5_POSToyShop.Properties.Resources.CreditCard_removebg_preview;
            this.pictureCredit.Location = new System.Drawing.Point(368, 14);
            this.pictureCredit.Name = "pictureCredit";
            this.pictureCredit.Size = new System.Drawing.Size(146, 132);
            this.pictureCredit.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureCredit.TabIndex = 3;
            this.pictureCredit.TabStop = false;
            this.pictureCredit.Click += new System.EventHandler(this.pictureCredit_Click);
            // 
            // pictureQR
            // 
            this.pictureQR.BackColor = System.Drawing.Color.White;
            this.pictureQR.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pictureQR.Image = global::Group5_POSToyShop.Properties.Resources.QR_code_for_mobile_English_Wikipedia_svg;
            this.pictureQR.Location = new System.Drawing.Point(196, 14);
            this.pictureQR.Name = "pictureQR";
            this.pictureQR.Size = new System.Drawing.Size(146, 132);
            this.pictureQR.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureQR.TabIndex = 2;
            this.pictureQR.TabStop = false;
            this.pictureQR.Click += new System.EventHandler(this.pictureQR_Click);
            // 
            // pictureCash
            // 
            this.pictureCash.BackColor = System.Drawing.Color.White;
            this.pictureCash.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pictureCash.Image = global::Group5_POSToyShop.Properties.Resources.cash_removebg_preview;
            this.pictureCash.Location = new System.Drawing.Point(22, 14);
            this.pictureCash.Name = "pictureCash";
            this.pictureCash.Size = new System.Drawing.Size(146, 132);
            this.pictureCash.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureCash.TabIndex = 1;
            this.pictureCash.TabStop = false;
            this.pictureCash.Click += new System.EventHandler(this.pictureCash_Click);
            // 
            // labelTotal
            // 
            this.labelTotal.AutoSize = true;
            this.labelTotal.Font = new System.Drawing.Font("Nirmala UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTotal.Location = new System.Drawing.Point(251, 282);
            this.labelTotal.Name = "labelTotal";
            this.labelTotal.Size = new System.Drawing.Size(112, 45);
            this.labelTotal.TabIndex = 7;
            this.labelTotal.Text = "Total :";
            // 
            // buttonCancel
            // 
            this.buttonCancel.Location = new System.Drawing.Point(86, 7);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(140, 48);
            this.buttonCancel.TabIndex = 8;
            this.buttonCancel.Text = "Cancel";
            this.buttonCancel.UseVisualStyleBackColor = true;
            this.buttonCancel.Click += new System.EventHandler(this.buttonCancel_Click);
            // 
            // buttonConfirm
            // 
            this.buttonConfirm.Location = new System.Drawing.Point(291, 7);
            this.buttonConfirm.Name = "buttonConfirm";
            this.buttonConfirm.Size = new System.Drawing.Size(140, 48);
            this.buttonConfirm.TabIndex = 9;
            this.buttonConfirm.Text = "Confirm";
            this.buttonConfirm.UseVisualStyleBackColor = true;
            this.buttonConfirm.Click += new System.EventHandler(this.buttonConfirm_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.panel2.Controls.Add(this.buttonCancel);
            this.panel2.Controls.Add(this.buttonConfirm);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(195, 356);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(534, 62);
            this.panel2.TabIndex = 10;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.LightGray;
            this.panel3.Controls.Add(this.pictureCash);
            this.panel3.Controls.Add(this.pictureQR);
            this.panel3.Controls.Add(this.pictureCredit);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(195, 45);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(534, 164);
            this.panel3.TabIndex = 11;
            // 
            // Payment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(729, 418);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.labelTotal);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.textOrder);
            this.Controls.Add(this.textMember);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Nirmala UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Payment";
            this.Text = "Payment";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureCredit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureQR)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureCash)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textOrder;
        private System.Windows.Forms.PictureBox pictureCash;
        private System.Windows.Forms.PictureBox pictureQR;
        private System.Windows.Forms.PictureBox pictureCredit;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textMember;
        private System.Windows.Forms.Label labelTotal;
        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.Button buttonConfirm;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
    }
}
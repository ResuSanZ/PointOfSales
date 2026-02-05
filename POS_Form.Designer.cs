namespace Group5_POSToyShop
{
    partial class POS_Form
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(POS_Form));
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.SearchProduct = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.textQuantity = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.orderBox = new System.Windows.Forms.TextBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.buttonProceed = new System.Windows.Forms.Button();
            this.buttonClear = new System.Windows.Forms.Button();
            this.totalLabel = new System.Windows.Forms.Label();
            this.categorySelector = new System.Windows.Forms.ComboBox();
            this.productPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel3.SuspendLayout();
            this.productPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.SearchProduct);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.textQuantity);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.orderBox);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.categorySelector);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel1.Location = new System.Drawing.Point(855, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(265, 579);
            this.panel1.TabIndex = 0;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(5, 8);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(28, 38);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 12;
            this.pictureBox1.TabStop = false;
            // 
            // SearchProduct
            // 
            this.SearchProduct.Location = new System.Drawing.Point(39, 12);
            this.SearchProduct.Name = "SearchProduct";
            this.SearchProduct.Size = new System.Drawing.Size(213, 29);
            this.SearchProduct.TabIndex = 11;
            this.SearchProduct.Text = "Search here";
            this.SearchProduct.TextChanged += new System.EventHandler(this.SearchProduct_TextChanged);
            this.SearchProduct.Enter += new System.EventHandler(this.SearchProduct_Enter);
            this.SearchProduct.Leave += new System.EventHandler(this.SearchProduct_Leave);
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Nirmala UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(-4, 50);
            this.label2.Name = "label2";
            this.label2.Padding = new System.Windows.Forms.Padding(5, 8, 0, 0);
            this.label2.Size = new System.Drawing.Size(143, 29);
            this.label2.TabIndex = 5;
            this.label2.Text = "Category Select :";
            this.label2.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // textQuantity
            // 
            this.textQuantity.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.textQuantity.Location = new System.Drawing.Point(149, 415);
            this.textQuantity.Name = "textQuantity";
            this.textQuantity.Size = new System.Drawing.Size(106, 29);
            this.textQuantity.TabIndex = 3;
            this.textQuantity.Text = "1";
            this.textQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 418);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(134, 21);
            this.label1.TabIndex = 2;
            this.label1.Text = "Current Quantity :";
            // 
            // orderBox
            // 
            this.orderBox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.orderBox.BackColor = System.Drawing.Color.White;
            this.orderBox.Font = new System.Drawing.Font("Nirmala UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.orderBox.ForeColor = System.Drawing.Color.Indigo;
            this.orderBox.Location = new System.Drawing.Point(7, 117);
            this.orderBox.Multiline = true;
            this.orderBox.Name = "orderBox";
            this.orderBox.ReadOnly = true;
            this.orderBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.orderBox.Size = new System.Drawing.Size(246, 286);
            this.orderBox.TabIndex = 1;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(150)))), ((int)(((byte)(255)))));
            this.panel3.Controls.Add(this.buttonProceed);
            this.panel3.Controls.Add(this.buttonClear);
            this.panel3.Controls.Add(this.totalLabel);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel3.Location = new System.Drawing.Point(0, 453);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(265, 126);
            this.panel3.TabIndex = 0;
            // 
            // buttonProceed
            // 
            this.buttonProceed.Location = new System.Drawing.Point(140, 69);
            this.buttonProceed.Name = "buttonProceed";
            this.buttonProceed.Size = new System.Drawing.Size(95, 35);
            this.buttonProceed.TabIndex = 2;
            this.buttonProceed.Text = "Proceed";
            this.buttonProceed.UseVisualStyleBackColor = true;
            this.buttonProceed.Click += new System.EventHandler(this.buttonProceed_Click);
            // 
            // buttonClear
            // 
            this.buttonClear.Location = new System.Drawing.Point(29, 69);
            this.buttonClear.Name = "buttonClear";
            this.buttonClear.Size = new System.Drawing.Size(95, 35);
            this.buttonClear.TabIndex = 1;
            this.buttonClear.Text = "Clear";
            this.buttonClear.UseVisualStyleBackColor = true;
            this.buttonClear.Click += new System.EventHandler(this.buttonClear_Click);
            // 
            // totalLabel
            // 
            this.totalLabel.AutoSize = true;
            this.totalLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.totalLabel.Font = new System.Drawing.Font("Nirmala UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.totalLabel.Location = new System.Drawing.Point(0, 0);
            this.totalLabel.Name = "totalLabel";
            this.totalLabel.Padding = new System.Windows.Forms.Padding(5, 15, 0, 0);
            this.totalLabel.Size = new System.Drawing.Size(173, 45);
            this.totalLabel.TabIndex = 0;
            this.totalLabel.Text = "Total : 0.00 THB";
            // 
            // categorySelector
            // 
            this.categorySelector.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.categorySelector.FormattingEnabled = true;
            this.categorySelector.Location = new System.Drawing.Point(5, 82);
            this.categorySelector.MaxDropDownItems = 11;
            this.categorySelector.Name = "categorySelector";
            this.categorySelector.Size = new System.Drawing.Size(247, 29);
            this.categorySelector.TabIndex = 4;
            this.categorySelector.SelectedIndexChanged += new System.EventHandler(this.categorySelector_SelectedIndexChanged);
            // 
            // productPanel
            // 
            this.productPanel.AutoScroll = true;
            this.productPanel.Controls.Add(this.panel2);
            this.productPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.productPanel.Location = new System.Drawing.Point(0, 0);
            this.productPanel.Name = "productPanel";
            this.productPanel.Size = new System.Drawing.Size(855, 579);
            this.productPanel.TabIndex = 1;
            // 
            // panel2
            // 
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(3, 3);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(670, 0);
            this.panel2.TabIndex = 0;
            // 
            // POS_Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1120, 579);
            this.Controls.Add(this.productPanel);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Nirmala UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "POS_Form";
            this.Text = "p";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.productPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.FlowLayoutPanel productPanel;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TextBox textQuantity;
        private System.Windows.Forms.Label label1;
        public System.Windows.Forms.TextBox orderBox;
        private System.Windows.Forms.ComboBox categorySelector;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button buttonProceed;
        private System.Windows.Forms.Button buttonClear;
        public System.Windows.Forms.Label totalLabel;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox SearchProduct;
    }
}
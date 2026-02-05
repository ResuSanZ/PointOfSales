namespace Group5_POSToyShop
{
    partial class Dashboard_Form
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel7 = new System.Windows.Forms.Panel();
            this.labelPay = new System.Windows.Forms.Label();
            this.chartPayments = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.panel6 = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.pictureBoxBestSeller = new System.Windows.Forms.PictureBox();
            this.labelBestSeller = new System.Windows.Forms.Label();
            this.panel5 = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.labelTotalProfit = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.labelTotalOrders = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.labelTotalSales = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label8 = new System.Windows.Forms.Label();
            this.labelEN = new System.Windows.Forms.Label();
            this.labelST = new System.Windows.Forms.Label();
            this.dateTimePickerEnd = new System.Windows.Forms.DateTimePicker();
            this.cmbTimePeriod = new System.Windows.Forms.ComboBox();
            this.dateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartPayments)).BeginInit();
            this.panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxBestSeller)).BeginInit();
            this.panel5.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.panel7);
            this.panel1.Controls.Add(this.panel6);
            this.panel1.Controls.Add(this.panel5);
            this.panel1.Controls.Add(this.panel4);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(878, 579);
            this.panel1.TabIndex = 0;
            // 
            // panel7
            // 
            this.panel7.BackgroundImage = global::Group5_POSToyShop.Properties.Resources.BG2;
            this.panel7.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel7.Controls.Add(this.labelPay);
            this.panel7.Controls.Add(this.chartPayments);
            this.panel7.Location = new System.Drawing.Point(467, 296);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(336, 258);
            this.panel7.TabIndex = 8;
            // 
            // labelPay
            // 
            this.labelPay.AutoSize = true;
            this.labelPay.BackColor = System.Drawing.Color.Transparent;
            this.labelPay.Font = new System.Drawing.Font("Nirmala UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPay.ForeColor = System.Drawing.Color.White;
            this.labelPay.Location = new System.Drawing.Point(16, 14);
            this.labelPay.Name = "labelPay";
            this.labelPay.Size = new System.Drawing.Size(110, 30);
            this.labelPay.TabIndex = 5;
            this.labelPay.Text = "Payment :";
            // 
            // chartPayments
            // 
            this.chartPayments.BackColor = System.Drawing.Color.Transparent;
            chartArea1.BackColor = System.Drawing.Color.Transparent;
            chartArea1.Name = "ChartArea1";
            this.chartPayments.ChartAreas.Add(chartArea1);
            this.chartPayments.IsSoftShadows = false;
            legend1.BackColor = System.Drawing.Color.Transparent;
            legend1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            legend1.ForeColor = System.Drawing.Color.White;
            legend1.IsTextAutoFit = false;
            legend1.Name = "Legend1";
            legend1.TitleFont = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chartPayments.Legends.Add(legend1);
            this.chartPayments.Location = new System.Drawing.Point(52, 14);
            this.chartPayments.Name = "chartPayments";
            this.chartPayments.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.Berry;
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
            series1.CustomProperties = "PieLabelStyle=Disabled, PieDrawingStyle=SoftEdge";
            series1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            series1.LabelBackColor = System.Drawing.Color.Transparent;
            series1.LabelBorderColor = System.Drawing.Color.Transparent;
            series1.LabelBorderDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.NotSet;
            series1.LabelForeColor = System.Drawing.Color.Transparent;
            series1.Legend = "Legend1";
            series1.Name = "Payment";
            this.chartPayments.Series.Add(series1);
            this.chartPayments.Size = new System.Drawing.Size(272, 236);
            this.chartPayments.TabIndex = 9;
            this.chartPayments.Text = "chart1";
            // 
            // panel6
            // 
            this.panel6.BackgroundImage = global::Group5_POSToyShop.Properties.Resources.BG3;
            this.panel6.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel6.Controls.Add(this.label5);
            this.panel6.Controls.Add(this.pictureBoxBestSeller);
            this.panel6.Controls.Add(this.labelBestSeller);
            this.panel6.Location = new System.Drawing.Point(34, 296);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(416, 258);
            this.panel6.TabIndex = 8;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Nirmala UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(30, 21);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(108, 30);
            this.label5.TabIndex = 6;
            this.label5.Text = "BestSeller";
            // 
            // pictureBoxBestSeller
            // 
            this.pictureBoxBestSeller.BackColor = System.Drawing.Color.White;
            this.pictureBoxBestSeller.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pictureBoxBestSeller.Location = new System.Drawing.Point(211, 21);
            this.pictureBoxBestSeller.Name = "pictureBoxBestSeller";
            this.pictureBoxBestSeller.Size = new System.Drawing.Size(179, 213);
            this.pictureBoxBestSeller.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxBestSeller.TabIndex = 4;
            this.pictureBoxBestSeller.TabStop = false;
            // 
            // labelBestSeller
            // 
            this.labelBestSeller.BackColor = System.Drawing.Color.Transparent;
            this.labelBestSeller.Font = new System.Drawing.Font("Nirmala UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelBestSeller.ForeColor = System.Drawing.Color.White;
            this.labelBestSeller.Location = new System.Drawing.Point(30, 60);
            this.labelBestSeller.Name = "labelBestSeller";
            this.labelBestSeller.Size = new System.Drawing.Size(159, 131);
            this.labelBestSeller.TabIndex = 3;
            this.labelBestSeller.Text = "BestSeller";
            // 
            // panel5
            // 
            this.panel5.BackgroundImage = global::Group5_POSToyShop.Properties.Resources.BG2;
            this.panel5.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel5.Controls.Add(this.label4);
            this.panel5.Controls.Add(this.labelTotalProfit);
            this.panel5.Location = new System.Drawing.Point(437, 120);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(170, 153);
            this.panel5.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Nirmala UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(14, 11);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(69, 30);
            this.label4.TabIndex = 5;
            this.label4.Text = "Profit";
            // 
            // labelTotalProfit
            // 
            this.labelTotalProfit.AutoSize = true;
            this.labelTotalProfit.BackColor = System.Drawing.Color.Transparent;
            this.labelTotalProfit.Font = new System.Drawing.Font("Nirmala UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTotalProfit.ForeColor = System.Drawing.Color.White;
            this.labelTotalProfit.Location = new System.Drawing.Point(14, 47);
            this.labelTotalProfit.Name = "labelTotalProfit";
            this.labelTotalProfit.Size = new System.Drawing.Size(63, 30);
            this.labelTotalProfit.TabIndex = 4;
            this.labelTotalProfit.Text = "Profit";
            // 
            // panel4
            // 
            this.panel4.BackgroundImage = global::Group5_POSToyShop.Properties.Resources.BG1;
            this.panel4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel4.Controls.Add(this.label3);
            this.panel4.Controls.Add(this.labelTotalOrders);
            this.panel4.Location = new System.Drawing.Point(236, 120);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(170, 153);
            this.panel4.TabIndex = 7;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Nirmala UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(12, 11);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(126, 30);
            this.label3.TabIndex = 3;
            this.label3.Text = "TotalOrders";
            // 
            // labelTotalOrders
            // 
            this.labelTotalOrders.AutoSize = true;
            this.labelTotalOrders.BackColor = System.Drawing.Color.Transparent;
            this.labelTotalOrders.Font = new System.Drawing.Font("Nirmala UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTotalOrders.ForeColor = System.Drawing.Color.White;
            this.labelTotalOrders.Location = new System.Drawing.Point(12, 47);
            this.labelTotalOrders.Name = "labelTotalOrders";
            this.labelTotalOrders.Size = new System.Drawing.Size(119, 30);
            this.labelTotalOrders.TabIndex = 2;
            this.labelTotalOrders.Text = "TotalOrders";
            // 
            // panel3
            // 
            this.panel3.BackgroundImage = global::Group5_POSToyShop.Properties.Resources.BG;
            this.panel3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel3.Controls.Add(this.label2);
            this.panel3.Controls.Add(this.labelTotalSales);
            this.panel3.Location = new System.Drawing.Point(34, 120);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(170, 153);
            this.panel3.TabIndex = 6;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Nirmala UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(13, 11);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(110, 30);
            this.label2.TabIndex = 2;
            this.label2.Text = "TotalSales";
            // 
            // labelTotalSales
            // 
            this.labelTotalSales.AutoSize = true;
            this.labelTotalSales.BackColor = System.Drawing.Color.Transparent;
            this.labelTotalSales.Font = new System.Drawing.Font("Nirmala UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTotalSales.ForeColor = System.Drawing.Color.White;
            this.labelTotalSales.Location = new System.Drawing.Point(13, 47);
            this.labelTotalSales.Name = "labelTotalSales";
            this.labelTotalSales.Size = new System.Drawing.Size(104, 30);
            this.labelTotalSales.TabIndex = 1;
            this.labelTotalSales.Text = "TotalSales";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Thistle;
            this.panel2.Controls.Add(this.label8);
            this.panel2.Controls.Add(this.labelEN);
            this.panel2.Controls.Add(this.labelST);
            this.panel2.Controls.Add(this.dateTimePickerEnd);
            this.panel2.Controls.Add(this.cmbTimePeriod);
            this.panel2.Controls.Add(this.dateTimePicker);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(878, 100);
            this.panel2.TabIndex = 5;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("Nirmala UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(330, 18);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(87, 30);
            this.label8.TabIndex = 5;
            this.label8.Text = "Range :";
            // 
            // labelEN
            // 
            this.labelEN.AutoSize = true;
            this.labelEN.BackColor = System.Drawing.Color.Transparent;
            this.labelEN.Font = new System.Drawing.Font("Nirmala UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelEN.ForeColor = System.Drawing.Color.White;
            this.labelEN.Location = new System.Drawing.Point(495, 52);
            this.labelEN.Name = "labelEN";
            this.labelEN.Size = new System.Drawing.Size(107, 30);
            this.labelEN.TabIndex = 4;
            this.labelEN.Text = "DateEnd :";
            this.labelEN.Visible = false;
            // 
            // labelST
            // 
            this.labelST.AutoSize = true;
            this.labelST.BackColor = System.Drawing.Color.Transparent;
            this.labelST.Font = new System.Drawing.Font("Nirmala UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelST.ForeColor = System.Drawing.Color.White;
            this.labelST.Location = new System.Drawing.Point(485, 17);
            this.labelST.Name = "labelST";
            this.labelST.Size = new System.Drawing.Size(117, 30);
            this.labelST.TabIndex = 3;
            this.labelST.Text = "DateStart :";
            this.labelST.Visible = false;
            // 
            // dateTimePickerEnd
            // 
            this.dateTimePickerEnd.Location = new System.Drawing.Point(601, 56);
            this.dateTimePickerEnd.Name = "dateTimePickerEnd";
            this.dateTimePickerEnd.Size = new System.Drawing.Size(262, 29);
            this.dateTimePickerEnd.TabIndex = 3;
            this.dateTimePickerEnd.Visible = false;
            this.dateTimePickerEnd.ValueChanged += new System.EventHandler(this.dateTimePickerEnd_ValueChanged);
            // 
            // cmbTimePeriod
            // 
            this.cmbTimePeriod.FormattingEnabled = true;
            this.cmbTimePeriod.Location = new System.Drawing.Point(331, 52);
            this.cmbTimePeriod.Name = "cmbTimePeriod";
            this.cmbTimePeriod.Size = new System.Drawing.Size(139, 29);
            this.cmbTimePeriod.TabIndex = 2;
            this.cmbTimePeriod.SelectedIndexChanged += new System.EventHandler(this.cmbTimePeriod_SelectedIndexChanged);
            // 
            // dateTimePicker
            // 
            this.dateTimePicker.Location = new System.Drawing.Point(598, 20);
            this.dateTimePicker.Name = "dateTimePicker";
            this.dateTimePicker.Size = new System.Drawing.Size(265, 29);
            this.dateTimePicker.TabIndex = 1;
            this.dateTimePicker.Visible = false;
            this.dateTimePicker.ValueChanged += new System.EventHandler(this.dateTimePicker_ValueChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("Nirmala UI", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Padding = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.label1.Size = new System.Drawing.Size(291, 85);
            this.label1.TabIndex = 0;
            this.label1.Text = "Dashboard";
            // 
            // Dashboard_Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(878, 579);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Nirmala UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Dashboard_Form";
            this.Text = "p";
            this.Load += new System.EventHandler(this.Dashboard_Form_Load);
            this.panel1.ResumeLayout(false);
            this.panel7.ResumeLayout(false);
            this.panel7.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartPayments)).EndInit();
            this.panel6.ResumeLayout(false);
            this.panel6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxBestSeller)).EndInit();
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label labelTotalOrders;
        private System.Windows.Forms.Label labelTotalSales;
        private System.Windows.Forms.Label labelTotalProfit;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.Label labelPay;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartPayments;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.PictureBox pictureBoxBestSeller;
        private System.Windows.Forms.Label labelBestSeller;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DateTimePicker dateTimePicker;
        private System.Windows.Forms.ComboBox cmbTimePeriod;
        private System.Windows.Forms.DateTimePicker dateTimePickerEnd;
        private System.Windows.Forms.Label labelEN;
        private System.Windows.Forms.Label labelST;
        private System.Windows.Forms.Label label8;
    }
}
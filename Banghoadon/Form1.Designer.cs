namespace Banghoadon
{
    partial class Form1
    {
        
        private System.ComponentModel.IContainer components = null;

      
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblFromDate = new Label();
            lblToDate = new Label();
            lblTotalEnergy = new Label();
            lblEnergyUsage = new Label();
            lblCheckCovid = new Label();
            lblResults = new Label();
            lblPayment = new Label();
            lblUnpaidEnergy = new Label();
            lblTaxRate = new Label();
            lblTotalPayment = new Label();
            dtpFromDate = new DateTimePicker();
            dtpToDate = new DateTimePicker();
            txtTotalEnergy = new TextBox();
            txtEnergyUsage = new TextBox();
            chkCovid = new CheckBox();
            btnCalculate = new Button();
            dgvResults = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            txtUnpaidEnergy = new TextBox();
            txtTaxRate = new TextBox();
            txtTotalPayment = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvResults).BeginInit();
            SuspendLayout();
            // 
            // lblFromDate
            // 
            lblFromDate.Font = new Font("Arial Narrow", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFromDate.ForeColor = Color.Black;
            lblFromDate.Location = new Point(20, 25);
            lblFromDate.Name = "lblFromDate";
            lblFromDate.Size = new Size(200, 20);
            lblFromDate.TabIndex = 0;
            lblFromDate.Text = "Từ ngày - đến ngày";
            // 
            // lblToDate
            // 
            lblToDate.Location = new Point(400, 20);
            lblToDate.Name = "lblToDate";
            lblToDate.Size = new Size(100, 20);
            lblToDate.TabIndex = 0;
            lblToDate.Visible = false;
            // 
            // lblTotalEnergy
            // 
            lblTotalEnergy.Font = new Font("Arial", 9F);
            lblTotalEnergy.Location = new Point(20, 80);
            lblTotalEnergy.Name = "lblTotalEnergy";
            lblTotalEnergy.Size = new Size(250, 20);
            lblTotalEnergy.TabIndex = 3;
            lblTotalEnergy.Text = "Tổng điện năng tiêu thu (kWh)";
            // 
            // lblEnergyUsage
            // 
            lblEnergyUsage.Font = new Font("Arial", 9F);
            lblEnergyUsage.Location = new Point(20, 115);
            lblEnergyUsage.Name = "lblEnergyUsage";
            lblEnergyUsage.Size = new Size(250, 20);
            lblEnergyUsage.TabIndex = 5;
            lblEnergyUsage.Text = "Số hộ dùng điện (hộ)";
            // 
            // lblCheckCovid
            // 
            lblCheckCovid.Font = new Font("Arial", 9F);
            lblCheckCovid.Location = new Point(20, 150);
            lblCheckCovid.Name = "lblCheckCovid";
            lblCheckCovid.Size = new Size(250, 20);
            lblCheckCovid.TabIndex = 7;
            lblCheckCovid.Text = "☐ Hỗ trợ COVID đợt 4";
            // 
            // lblResults
            // 
            lblResults.Font = new Font("Arial", 11F, FontStyle.Bold);
            lblResults.ForeColor = Color.Red;
            lblResults.Location = new Point(20, 230);
            lblResults.Name = "lblResults";
            lblResults.Size = new Size(200, 20);
            lblResults.TabIndex = 10;
            lblResults.Text = "Kết quả";
            // 
            // lblPayment
            // 
            lblPayment.Font = new Font("Arial", 11F, FontStyle.Bold);
            lblPayment.ForeColor = Color.Red;
            lblPayment.Location = new Point(20, 470);
            lblPayment.Name = "lblPayment";
            lblPayment.Size = new Size(200, 20);
            lblPayment.TabIndex = 12;
            lblPayment.Text = "Thành tiền";
            // 
            // lblUnpaidEnergy
            // 
            lblUnpaidEnergy.Font = new Font("Arial", 9F);
            lblUnpaidEnergy.Location = new Point(20, 500);
            lblUnpaidEnergy.Name = "lblUnpaidEnergy";
            lblUnpaidEnergy.Size = new Size(250, 20);
            lblUnpaidEnergy.TabIndex = 13;
            lblUnpaidEnergy.Text = "Tiền điện chưa thuế";
            // 
            // lblTaxRate
            // 
            lblTaxRate.Font = new Font("Arial", 9F);
            lblTaxRate.Location = new Point(20, 535);
            lblTaxRate.Name = "lblTaxRate";
            lblTaxRate.Size = new Size(250, 20);
            lblTaxRate.TabIndex = 15;
            lblTaxRate.Text = "Thuế GTGT (8%) tiền điện";
            // 
            // lblTotalPayment
            // 
            lblTotalPayment.Font = new Font("Arial", 9F);
            lblTotalPayment.ForeColor = Color.Red;
            lblTotalPayment.Location = new Point(20, 570);
            lblTotalPayment.Name = "lblTotalPayment";
            lblTotalPayment.Size = new Size(250, 20);
            lblTotalPayment.TabIndex = 17;
            lblTotalPayment.Text = "Tổng cộng tiền thành toán (đồng)";
            // 
            // dtpFromDate
            // 
            dtpFromDate.Format = DateTimePickerFormat.Short;
            dtpFromDate.Location = new Point(278, 20);
            dtpFromDate.Name = "dtpFromDate";
            dtpFromDate.Size = new Size(150, 23);
            dtpFromDate.TabIndex = 1;
            // 
            // dtpToDate
            // 
            dtpToDate.Format = DateTimePickerFormat.Short;
            dtpToDate.Location = new Point(448, 20);
            dtpToDate.Name = "dtpToDate";
            dtpToDate.Size = new Size(150, 23);
            dtpToDate.TabIndex = 2;
            // 
            // txtTotalEnergy
            // 
            txtTotalEnergy.Location = new Point(276, 80);
            txtTotalEnergy.Name = "txtTotalEnergy";
            txtTotalEnergy.Size = new Size(150, 23);
            txtTotalEnergy.TabIndex = 4;
            txtTotalEnergy.Text = "0";
            txtTotalEnergy.TextAlign = HorizontalAlignment.Right;
            // 
            // txtEnergyUsage
            // 
            txtEnergyUsage.Location = new Point(276, 121);
            txtEnergyUsage.Name = "txtEnergyUsage";
            txtEnergyUsage.Size = new Size(150, 23);
            txtEnergyUsage.TabIndex = 6;
            txtEnergyUsage.Text = "1";
            txtEnergyUsage.TextAlign = HorizontalAlignment.Right;
            // 
            // chkCovid
            // 
            chkCovid.Location = new Point(276, 150);
            chkCovid.Name = "chkCovid";
            chkCovid.Size = new Size(150, 25);
            chkCovid.TabIndex = 8;
            // 
            // btnCalculate
            // 
            btnCalculate.BackColor = Color.RoyalBlue;
            btnCalculate.FlatStyle = FlatStyle.Flat;
            btnCalculate.Font = new Font("Arial", 10F, FontStyle.Bold);
            btnCalculate.ForeColor = Color.White;
            btnCalculate.Location = new Point(276, 181);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(150, 35);
            btnCalculate.TabIndex = 9;
            btnCalculate.Text = "🔍 Tính toán";
            btnCalculate.UseVisualStyleBackColor = false;
            btnCalculate.Click += BtnCalculate_Click;
            // 
            // dgvResults
            // 
            dgvResults.AllowUserToAddRows = false;
            dgvResults.BackgroundColor = SystemColors.ControlLightLight;
            dgvResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvResults.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4 });
            dgvResults.Location = new Point(20, 260);
            dgvResults.Name = "dgvResults";
            dgvResults.ReadOnly = true;
            dgvResults.Size = new Size(530, 200);
            dgvResults.TabIndex = 11;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.HeaderText = "";
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.HeaderText = "ĐƠN GIÁ THEO QĐ 648/QĐ-BCT\n(đồng/kWh)";
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.HeaderText = "SẢN LƯỢNG\n(kWh)";
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.HeaderText = "THÀNH TIỀN\n(đồng)";
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // txtUnpaidEnergy
            // 
            txtUnpaidEnergy.Location = new Point(400, 500);
            txtUnpaidEnergy.Name = "txtUnpaidEnergy";
            txtUnpaidEnergy.ReadOnly = true;
            txtUnpaidEnergy.Size = new Size(150, 23);
            txtUnpaidEnergy.TabIndex = 14;
            txtUnpaidEnergy.TextAlign = HorizontalAlignment.Right;
            // 
            // txtTaxRate
            // 
            txtTaxRate.Location = new Point(400, 535);
            txtTaxRate.Name = "txtTaxRate";
            txtTaxRate.ReadOnly = true;
            txtTaxRate.Size = new Size(150, 23);
            txtTaxRate.TabIndex = 16;
            txtTaxRate.TextAlign = HorizontalAlignment.Right;
            // 
            // txtTotalPayment
            // 
            txtTotalPayment.Location = new Point(400, 570);
            txtTotalPayment.Name = "txtTotalPayment";
            txtTotalPayment.ReadOnly = true;
            txtTotalPayment.Size = new Size(150, 23);
            txtTotalPayment.TabIndex = 18;
            txtTotalPayment.TextAlign = HorizontalAlignment.Right;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(653, 749);
            Controls.Add(lblFromDate);
            Controls.Add(dtpFromDate);
            Controls.Add(dtpToDate);
            Controls.Add(lblTotalEnergy);
            Controls.Add(txtTotalEnergy);
            Controls.Add(lblEnergyUsage);
            Controls.Add(txtEnergyUsage);
            Controls.Add(lblCheckCovid);
            Controls.Add(chkCovid);
            Controls.Add(btnCalculate);
            Controls.Add(lblResults);
            Controls.Add(dgvResults);
            Controls.Add(lblPayment);
            Controls.Add(lblUnpaidEnergy);
            Controls.Add(txtUnpaidEnergy);
            Controls.Add(lblTaxRate);
            Controls.Add(txtTaxRate);
            Controls.Add(lblTotalPayment);
            Controls.Add(txtTotalPayment);
            Name = "Form1";
            Text = "Bảng Hóa Đơn";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvResults).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFromDate;
        private Label lblToDate;
        private Label lblTotalEnergy;
        private Label lblEnergyUsage;
        private Label lblCheckCovid;
        private Label lblResults;
        private Label lblPayment;
        private Label lblUnpaidEnergy;
        private Label lblTaxRate;
        private Label lblTotalPayment;
        private DateTimePicker dtpFromDate;
        private DateTimePicker dtpToDate;
        private TextBox txtTotalEnergy;
        private TextBox txtEnergyUsage;
        private CheckBox chkCovid;
        private Button btnCalculate;
        private DataGridView dgvResults;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private TextBox txtUnpaidEnergy;
        private TextBox txtTaxRate;
        private TextBox txtTotalPayment;
    }
}
namespace Banghoadon
{
    public partial class Form1 : Form
    {
        private const decimal TAX_RATE = 0.08m; 
        private const decimal COVID_DISCOUNT = 0.10m;
        private readonly int[] unitPrices = { 1678, 1734, 2014, 2539, 2834, 2927 };
        private readonly int[] tierLimits = { 50, 50, 100, 100, 100, 0 };

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            InitializeDataGridView();
        }

        private void InitializeDataGridView()
        {
            dgvResults.Rows.Clear();
            for (int i = 0; i < unitPrices.Length; i++)
            {
                dgvResults.Rows.Add(
                    $"Bậc thang {i + 1}",
                    unitPrices[i].ToString("N0"),
                    "0",
                    "0"
                );
            }
        }

        private void BtnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateInputs())
                    return;

                int totalEnergy = int.Parse(txtTotalEnergy.Text.Trim());
                bool isCovid = chkCovid.Checked;

                // Reset và tính toán lại
                InitializeDataGridView();
                CalculateByTier(totalEnergy);
                
                decimal totalBeforeTax = CalculateTotalBeforeTax();
                decimal tax = CalculateTax(totalBeforeTax);
                decimal totalAmount = totalBeforeTax + tax;

                if (isCovid)
                {
                    totalAmount = Math.Round(totalAmount * (1 - COVID_DISCOUNT));
                }

                txtUnpaidEnergy.Text = totalBeforeTax.ToString("N0");
                txtTaxRate.Text = tax.ToString("N0");
                txtTotalPayment.Text = totalAmount.ToString("N0");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtTotalEnergy.Text))
            {
                MessageBox.Show("Vui lòng nhập tổng điện năng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTotalEnergy.Focus();
                return false;
            }

            if (!int.TryParse(txtTotalEnergy.Text.Trim(), out int totalEnergy) || totalEnergy < 0)
            {
                MessageBox.Show("Vui lòng nhập tổng điện năng hợp lệ (>= 0)", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTotalEnergy.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtEnergyUsage.Text))
            {
                MessageBox.Show("Vui lòng nhập số hộ dùng điện", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEnergyUsage.Focus();
                return false;
            }

            if (!int.TryParse(txtEnergyUsage.Text.Trim(), out int energyUsage) || energyUsage <= 0)
            {
                MessageBox.Show("Vui lòng nhập số hộ dùng điện hợp lệ (> 0)", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEnergyUsage.Focus();
                return false;
            }

            if (dtpFromDate.Value > dtpToDate.Value)
            {
                MessageBox.Show("Ngày bắt đầu không thể lớn hơn ngày kết thúc", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void CalculateByTier(int totalEnergy)
        {
            int remaining = totalEnergy;

            for (int i = 0; i < tierLimits.Length; i++)
            {
                int consumed = 0;

                if (tierLimits[i] == 0)
                {
                    // Bậc cuối cùng, tiêu thụ hết số điện còn lại
                    consumed = remaining;
                    remaining = 0;
                }
                else
                {
                    // Các bậc khác, tiêu thụ tối đa là giới hạn của bậc
                    consumed = Math.Min(remaining, tierLimits[i]);
                    remaining -= consumed;
                }

                long amount = (long)consumed * unitPrices[i];

                dgvResults.Rows[i].Cells[2].Value = consumed.ToString("N0");
                dgvResults.Rows[i].Cells[3].Value = amount.ToString("N0");

                if (remaining <= 0)
                    break;
            }
        }

        private decimal CalculateTotalBeforeTax()
        {
            long total = 0;

            for (int i = 0; i < dgvResults.Rows.Count; i++)
            {
                object cellValue = dgvResults.Rows[i].Cells[3].Value;
                if (cellValue != null)
                {
                    string strValue = cellValue.ToString().Trim();
                    // Loại bỏ định dạng số (dấu chấm phân cách hàng nghìn)
                    strValue = strValue.Replace(".", "").Replace(",", "");
                    
                    if (long.TryParse(strValue, out long amount))
                    {
                        total += amount;
                    }
                }
            }

            return total;
        }

        private decimal CalculateTax(decimal totalBeforeTax)
        {
            return Math.Round(totalBeforeTax * TAX_RATE);
        }
    }
}
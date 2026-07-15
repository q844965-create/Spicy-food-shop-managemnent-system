using nawab_sweets.Model_classes;
using nawab_sweets.Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace nawab_sweets.Forms.UserControls
{
    /// <summary>Udhar screen: customer credit list → drill into unpaid orders → record payment.</summary>
    public class UdharControl : UserControl
    {
        private readonly CreditService _credit;

        private DataGridView gridCustomers, gridOrders;
        private Label lblCustomerHdr, lblOrderHdr, lblBalance;
        private Panel panelRight;
        private Button btnRecordPayment;
        private NumericUpDown nudAmount;
        private ComboBox cboMethod;
        private int _selectedOrderId = -1;
        private decimal _selectedRemaining = 0m;
        private List<CustomerCredit> _credits;

        public UdharControl(CreditService credit)
        {
            _credit   = credit;
            BackColor = Color.FromArgb(248, 248, 250);
            BuildUI();
            _ = LoadCustomersAsync();
        }

        private void BuildUI()
        {
            lblCustomerHdr = new Label { Text = "Outstanding Customer Credit (Udhar)",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold), ForeColor = Color.FromArgb(30,30,40),
                Location = new Point(20, 18), Size = new Size(550, 32), BackColor = Color.Transparent };
            Controls.Add(lblCustomerHdr);

            // Left: customer grid
            gridCustomers = MakeGrid();
            gridCustomers.Location = new Point(20, 60);
            gridCustomers.Size     = new Size(430, 480);
            gridCustomers.SelectionChanged += GridCustomers_SelectionChanged;
            Controls.Add(gridCustomers);

            // Right panel
            panelRight = new Panel { Location = new Point(465, 60), Size = new Size(690, 480), BackColor = Color.White };
            Controls.Add(panelRight);

            lblOrderHdr = new Label { Text = "Select a customer to see unpaid orders",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = Color.FromArgb(30,30,40),
                Location = new Point(10, 12), Size = new Size(660, 25), BackColor = Color.Transparent };
            panelRight.Controls.Add(lblOrderHdr);

            gridOrders = MakeGrid();
            gridOrders.Location = new Point(10, 45);
            gridOrders.Size     = new Size(670, 300);
            gridOrders.SelectionChanged += GridOrders_SelectionChanged;
            panelRight.Controls.Add(gridOrders);

            // Payment form
            lblBalance = new Label { Text = "Remaining Balance: —",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Color.Gray,
                Location = new Point(10, 360), Size = new Size(300, 22), BackColor = Color.Transparent };
            panelRight.Controls.Add(lblBalance);

            var lblAmt = new Label { Text = "Amount:", Font = new Font("Segoe UI", 10F), ForeColor = Color.Gray,
                Location = new Point(10, 393), Size = new Size(70, 22), BackColor = Color.Transparent };
            nudAmount = new NumericUpDown { Location = new Point(85, 390), Size = new Size(130, 28),
                Minimum = 1, Maximum = 999999, DecimalPlaces = 2, Font = new Font("Segoe UI", 10F) };

            var lblMethod = new Label { Text = "Method:", Font = new Font("Segoe UI", 10F), ForeColor = Color.Gray,
                Location = new Point(230, 393), Size = new Size(60, 22), BackColor = Color.Transparent };
            cboMethod = new ComboBox { Location = new Point(295, 390), Size = new Size(110, 28),
                DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10F) };
            cboMethod.Items.AddRange(new object[] { "Cash", "Card", "Online" });
            cboMethod.SelectedIndex = 0;

            btnRecordPayment = new Button { Text = "Record Payment",
                Location = new Point(420, 387), Size = new Size(150, 34),
                BackColor = Color.FromArgb(243, 112, 33), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Enabled = false };
            btnRecordPayment.FlatAppearance.BorderSize = 0;
            btnRecordPayment.Click += BtnRecordPayment_Click;

            panelRight.Controls.AddRange(new Control[] { lblBalance, lblAmt, nudAmount, lblMethod, cboMethod, btnRecordPayment });
        }

        private DataGridView MakeGrid()
        {
            var grid = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false, ReadOnly = true,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                EnableHeadersVisualStyles = false, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(22, 30, 35);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font      = new Font("Segoe UI", 10F, FontStyle.Bold);
            grid.ColumnHeadersHeight = 40;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(243, 112, 33);
            grid.DefaultCellStyle.SelectionForeColor = Color.White;
            grid.DefaultCellStyle.Font               = new Font("Segoe UI", 10F);
            grid.RowTemplate.Height = 38;
            return grid;
        }

        private async System.Threading.Tasks.Task LoadCustomersAsync()
        {
            try
            {
                _credits = await _credit.GetOutstandingByCustomerAsync();
                var dt   = new DataTable();
                dt.Columns.Add("Customer");
                dt.Columns.Add("Owed");
                foreach (var c in _credits) dt.Rows.Add(c.CustomerName, c.TotalOwed.ToString("C2"));
                if (InvokeRequired) Invoke(new Action(() => gridCustomers.DataSource = dt));
                else gridCustomers.DataSource = dt;
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); }
        }

        private async void GridCustomers_SelectionChanged(object sender, EventArgs e)
        {
            if (_credits == null || gridCustomers.CurrentRow == null) return;
            int idx = gridCustomers.CurrentRow.Index;
            if (idx < 0 || idx >= _credits.Count) return;

            var cust = _credits[idx];
            lblOrderHdr.Text = $"Unpaid Orders for {cust.CustomerName}";

            try
            {
                var orders = await _credit.GetUnpaidOrdersForCustomerAsync(cust.CustomerId);
                var dt     = new DataTable();
                dt.Columns.Add("Order ID");
                dt.Columns.Add("Date");
                dt.Columns.Add("Total");
                dt.Columns.Add("Remaining");

                foreach (var o in orders)
                {
                    decimal paid      = await _credit.GetPaidAmountForOrderAsync(o.OrderId);
                    decimal remaining = o.FinalAmount - paid;
                    dt.Rows.Add(o.OrderId, o.OrderDate.ToString("dd-MMM-yyyy"),
                                o.FinalAmount.ToString("C2"), remaining.ToString("C2"));
                }

                void Bind()
                {
                    gridOrders.SelectionChanged -= GridOrders_SelectionChanged;
                    gridOrders.DataSource = dt;
                    gridOrders.ClearSelection();
                    
                    _selectedOrderId = -1;
                    lblBalance.Text  = "Remaining Balance: —";
                    btnRecordPayment.Enabled = false;

                    gridOrders.SelectionChanged += GridOrders_SelectionChanged;
                }
                if (InvokeRequired) Invoke(new Action(Bind)); else Bind();
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); }
        }

        private void GridOrders_SelectionChanged(object sender, EventArgs e)
        {
            if (gridOrders.CurrentRow == null) return;
            var row = gridOrders.CurrentRow;
            _selectedOrderId = Convert.ToInt32(row.Cells[0].Value);

            string remStr = row.Cells[3].Value?.ToString() ?? "0";
            // strip currency symbol then parse
            _selectedRemaining = decimal.TryParse(remStr.Replace("$", "").Replace(",", ""), out decimal r) ? r : 0m;

            lblBalance.Text          = $"Remaining Balance: {_selectedRemaining:C2}";
            nudAmount.Maximum        = _selectedRemaining;
            nudAmount.Value          = Math.Min(nudAmount.Value, _selectedRemaining);
            btnRecordPayment.Enabled = _selectedRemaining > 0;
        }

        private async void BtnRecordPayment_Click(object sender, EventArgs e)
        {
            if (_selectedOrderId < 0) return;
            var method = (PaymentMethod)cboMethod.SelectedIndex;
            try
            {
                btnRecordPayment.Enabled = false;
                await _credit.RecordPaymentAsync(_selectedOrderId, (decimal)nudAmount.Value, method);
                await ActivityLogService.Instance.LogAsync("PAYMENT_RECORDED",
                    $"Udhar payment of Rs.{nudAmount.Value:N2} recorded for Order #{_selectedOrderId} via {method}.",
                    "Order", _selectedOrderId);
                MessageBox.Show("Payment recorded successfully!", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadCustomersAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally { btnRecordPayment.Enabled = true; }
        }
    }
}

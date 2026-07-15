using nawab_sweets.Services;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace nawab_sweets.Forms.UserControls
{
    /// <summary>Full finance report with date-range selector and detailed breakdown table.</summary>
    public class FinanceReportControl : UserControl
    {
        private readonly FinanceService _finance;

        private Label lblSalesVal, lblCogsVal, lblExpVal, lblProfitVal;
        private ComboBox cboRange;
        private DateTimePicker dtFrom, dtTo;
        private Button btnRefresh, btnDownload;

        public FinanceReportControl(FinanceService finance)
        {
            _finance  = finance;
            BackColor = Color.FromArgb(248, 248, 250);
            BuildUI();
            _ = LoadAsync();
        }

        private void BuildUI()
        {
            var title = new Label { Text = "Finance Report", Font = new Font("Segoe UI", 20F, FontStyle.Regular),
                ForeColor = Color.FromArgb(40,40,40), Location = new Point(30, 18), Size = new Size(400, 38), BackColor = Color.Transparent };
            Controls.Add(title);

            // Range row
            cboRange = new ComboBox { Location = new Point(30, 68), Size = new Size(150, 28),
                DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10F) };
            cboRange.Items.AddRange(new object[] { "Today", "This Week", "This Month", "Custom" });
            cboRange.SelectedIndex = 2;
            cboRange.SelectedIndexChanged += (s, e) => {
                bool custom = cboRange.SelectedIndex == 3;
                dtFrom.Visible = dtTo.Visible = custom;
            };

            dtFrom = new DateTimePicker { Location = new Point(195, 66), Size = new Size(130, 28), Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddMonths(-1), Visible = false };
            dtTo   = new DateTimePicker { Location = new Point(335, 66), Size = new Size(130, 28), Format = DateTimePickerFormat.Short, Visible = false };

            btnRefresh = new Button { Text = "Refresh", Location = new Point(480, 64), Size = new Size(90, 32),
                BackColor = Color.FromArgb(243, 112, 33), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += async (s, e) => await LoadAsync();

            btnDownload = new Button { Text = "⬇ Download Report", Location = new Point(585, 64), Size = new Size(170, 32),
                BackColor = Color.FromArgb(22, 30, 35), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            btnDownload.FlatAppearance.BorderSize = 0;
            btnDownload.Click += BtnDownload_Click;

            Controls.AddRange(new Control[] { cboRange, dtFrom, dtTo, btnRefresh, btnDownload });

            // Summary panel
            var summaryPanel = new Panel { Location = new Point(30, 115), Size = new Size(900, 200),
                BackColor = Color.White };
            Controls.Add(summaryPanel);

            lblSalesVal  = AddRow(summaryPanel, "Total Sales (Revenue)",        0,  Color.FromArgb(243, 112, 33));
            lblCogsVal   = AddRow(summaryPanel, "Cost of Goods Sold (COGS)",   50,  Color.FromArgb(52, 152, 219));
            lblExpVal    = AddRow(summaryPanel, "Operating Expenses",          100,  Color.FromArgb(231, 76, 60));
            lblProfitVal = AddRow(summaryPanel, "Net Profit  (Sales−COGS−Exp)",150,  Color.FromArgb(46, 204, 113));
        }

        private Label AddRow(Panel parent, string title, int y, Color accent)
        {
            var dot = new Panel { Location = new Point(18, y + 15), Size = new Size(12, 12), BackColor = accent };
            var lbl = new Label { Text = title, Font = new Font("Segoe UI", 11F), ForeColor = Color.FromArgb(60,60,60),
                Location = new Point(40, y + 10), Size = new Size(400, 28), BackColor = Color.Transparent };
            var val = new Label { Text = "...", Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30,30,30), Location = new Point(700, y + 8), Size = new Size(180, 30),
                TextAlign = ContentAlignment.MiddleRight, BackColor = Color.Transparent };

            // separator
            var sep = new Panel { Location = new Point(18, y + 46), Size = new Size(860, 1), BackColor = Color.FromArgb(230,230,235) };
            parent.Controls.AddRange(new Control[] { dot, lbl, val, sep });
            return val;
        }

        private (DateTime from, DateTime to) GetRange()
        {
            var today = DateTime.Today;
            switch (cboRange.SelectedIndex)
            {
                case 0: return (today, today);
                case 1: return (today.AddDays(-(int)today.DayOfWeek), today);
                case 3: return (dtFrom.Value.Date, dtTo.Value.Date);
                default: return (new DateTime(today.Year, today.Month, 1), today);
            }
        }

        private async System.Threading.Tasks.Task LoadAsync()
        {
            try
            {
                var (from, to) = GetRange();
                var s = await _finance.GetSummaryAsync(from, to);

                void Update()
                {
                    lblSalesVal.Text  = s.Sales.ToString("C2");
                    lblCogsVal.Text   = s.CostOfGoodsSold.ToString("C2");
                    lblExpVal.Text    = s.Expenses.ToString("C2");
                    lblProfitVal.Text = s.Profit.ToString("C2");
                    lblProfitVal.ForeColor = s.Profit >= 0 ? Color.FromArgb(46, 204, 113) : Color.Red;
                }
                if (InvokeRequired) Invoke(new Action(Update)); else Update();
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); }
        }

        private void BtnDownload_Click(object sender, EventArgs e)
        {
            var (from, to) = GetRange();
            using (var dlg = new SaveFileDialog { Filter = "CSV Files|*.csv", FileName = $"Finance_{from:yyyyMMdd}_{to:yyyyMMdd}.csv" })
            {
                if (dlg.ShowDialog() != DialogResult.OK) return;
                var csv = "Metric,Amount\n" +
                          $"Total Sales,{lblSalesVal.Text}\n" +
                          $"COGS,{lblCogsVal.Text}\n" +
                          $"Expenses,{lblExpVal.Text}\n" +
                          $"Net Profit,{lblProfitVal.Text}\n" +
                          $"Report Range,{from:dd-MMM-yyyy} to {to:dd-MMM-yyyy}\n" +
                          $"Generated,{DateTime.Now:dd-MMM-yyyy HH:mm}\n";
                System.IO.File.WriteAllText(dlg.FileName, csv);
                MessageBox.Show("Report downloaded to:\n" + dlg.FileName, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}

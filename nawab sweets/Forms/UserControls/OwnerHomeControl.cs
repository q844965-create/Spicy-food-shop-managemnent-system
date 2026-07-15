using nawab_sweets.Services;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace nawab_sweets.Forms.UserControls
{
    /// <summary>Owner home: today's sales/profit/expenses + total outstanding udhar.</summary>
    public class OwnerHomeControl : UserControl
    {
        private readonly FinanceService _finance;
        private readonly CreditService  _credit;

        private Label lblSales, lblProfit, lblExpenses, lblUdhar;
        private ComboBox cboRange;
        private DateTimePicker dtFrom, dtTo;

        public OwnerHomeControl(FinanceService finance, CreditService credit)
        {
            _finance = finance;
            _credit  = credit;
            BackColor = Color.FromArgb(248, 248, 250);
            BuildUI();
            _ = RefreshAsync();
        }

        private void BuildUI()
        {
            var title = new Label { Text = "Financial Overview", Font = new Font("Segoe UI", 22F, FontStyle.Regular),
                ForeColor = Color.FromArgb(40,40,40), Location = new Point(30, 18), Size = new Size(400, 42), BackColor = Color.Transparent };
            Controls.Add(title);

            // Date range row
            var lblRange = new Label { Text = "Range:", Font = new Font("Segoe UI", 10F), ForeColor = Color.Gray,
                Location = new Point(30, 75), AutoSize = true };
            cboRange = new ComboBox { Location = new Point(90, 72), Size = new Size(160, 28), DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10F) };
            cboRange.Items.AddRange(new object[] { "Today", "This Week", "This Month", "Custom" });
            cboRange.SelectedIndex = 0;
            cboRange.SelectedIndexChanged += async (s, e) => await RefreshAsync();

            dtFrom = new DateTimePicker { Location = new Point(265, 70), Size = new Size(140, 28), Format = DateTimePickerFormat.Short, Visible = false };
            dtTo   = new DateTimePicker { Location = new Point(415, 70), Size = new Size(140, 28), Format = DateTimePickerFormat.Short, Visible = false };
            dtFrom.ValueChanged += async (s, e) => await RefreshAsync();
            dtTo.ValueChanged   += async (s, e) => await RefreshAsync();

            cboRange.SelectedIndexChanged += (s, e) =>
            {
                bool custom = cboRange.SelectedIndex == 3;
                dtFrom.Visible = dtTo.Visible = custom;
            };

            Controls.AddRange(new Control[] { lblRange, cboRange, dtFrom, dtTo });

            // Stat cards row 1
            lblSales    = AddCard("Today's Sales",     "🛒", 30,  120, Color.FromArgb(243, 112, 33));
            lblProfit   = AddCard("Profit",            "📈", 300, 120, Color.FromArgb(46, 204, 113));
            lblExpenses = AddCard("Expenses",          "💸", 570, 120, Color.FromArgb(231, 76, 60));
            lblUdhar    = AddCard("Total Udhar Owed",  "📒", 840, 120, Color.FromArgb(155, 89, 182));
        }

        private Label AddCard(string title, string icon, int x, int y, Color accent)
        {
            var card = new Panel { Location = new Point(x, y), Size = new Size(240, 170), BackColor = Color.FromArgb(22, 30, 35) };

            var accentBar = new Panel { Location = new Point(0, 0), Size = new Size(240, 8), BackColor = accent };

            var iconLbl = new Label { Text = icon, Font = new Font("Segoe UI Emoji", 30),
                ForeColor = accent, Location = new Point(15, 18), Size = new Size(60, 55), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.Transparent };

            var titleLbl = new Label { Text = title, Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.Silver, Location = new Point(80, 28), Size = new Size(150, 18), BackColor = Color.Transparent };

            var valueLbl = new Label { Text = "...", Font = new Font("Segoe UI", 24F, FontStyle.Bold),
                ForeColor = Color.White, Location = new Point(15, 90), Size = new Size(215, 50), BackColor = Color.Transparent };

            card.Controls.AddRange(new Control[] { accentBar, iconLbl, titleLbl, valueLbl });
            Controls.Add(card);
            return valueLbl;
        }

        private (DateTime from, DateTime to) GetRange()
        {
            int sel = cboRange?.SelectedIndex ?? 0;
            var today = DateTime.Today;
            switch (sel)
            {
                case 1: return (today.AddDays(-(int)today.DayOfWeek), today);
                case 2: return (new DateTime(today.Year, today.Month, 1), today);
                case 3: return (dtFrom.Value.Date, dtTo.Value.Date);
                default: return (today, today);
            }
        }

        private async System.Threading.Tasks.Task RefreshAsync()
        {
            try
            {
                var (from, to) = GetRange();
                var summary = await _finance.GetSummaryAsync(from, to);
                var udhar   = await _credit.GetTotalOutstandingAsync();

                void Update()
                {
                    lblSales.Text    = summary.Sales.ToString("C0");
                    lblProfit.Text   = summary.Profit.ToString("C0");
                    lblExpenses.Text = summary.Expenses.ToString("C0");
                    lblUdhar.Text    = udhar.ToString("C0");

                    lblProfit.ForeColor = summary.Profit >= 0 ? Color.LimeGreen : Color.Red;
                }

                if (InvokeRequired) Invoke(new Action(Update)); else Update();
            }
            catch (Exception ex)
            {
                if (InvokeRequired) Invoke(new Action(() => lblSales.Text = "—"));
                else lblSales.Text = "—";
                System.Diagnostics.Debug.WriteLine(ex);
            }
        }
    }
}

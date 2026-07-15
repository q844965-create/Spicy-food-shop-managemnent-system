using nawab_sweets.Services;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace nawab_sweets.Forms.UserControls
{
    /// <summary>Manager home screen: 4 live stat cards.</summary>
    public class ManagerHomeControl : UserControl
    {
        private readonly FinanceService _finance;
        private Label lblTodaySales, lblOrdersToday, lblLowStock, lblCustomers;

        public ManagerHomeControl(FinanceService finance)
        {
            _finance = finance;
            BackColor = Color.FromArgb(248, 248, 250);
            BuildUI();
            _ = LoadDataAsync();
        }

        private void BuildUI()
        {
            var title = MakeLabel("Manager Dashboard", 24, FontStyle.Bold, Color.FromArgb(30, 30, 40));
            title.Location = new Point(30, 20);
            title.Size     = new Size(500, 40);
            Controls.Add(title);

            lblTodaySales  = AddCard("Today's Sales",    "🛒", 30,  100, Color.FromArgb(243, 112, 33));
            lblOrdersToday = AddCard("Orders Today",     "🧾", 300, 100, Color.FromArgb(52, 152, 219));
            lblLowStock    = AddCard("Low Stock Items",  "⚠",  570, 100, Color.FromArgb(231, 76,  60));
            lblCustomers   = AddCard("Total Customers",  "👥", 840, 100, Color.FromArgb(46, 204, 113));
        }

        private Label AddCard(string title, string icon, int x, int y, Color accent)
        {
            var card = new Panel
            {
                Location  = new Point(x, y),
                Size      = new Size(240, 150),
                BackColor = Color.FromArgb(22, 30, 35)
            };

            var iconLbl = new Label
            {
                Text      = icon,
                Font      = new Font("Segoe UI Emoji", 28),
                ForeColor = Color.White,
                BackColor = accent,
                Location  = new Point(10, 0),
                Size      = new Size(70, 70),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var titleLbl = new Label
            {
                Text      = title,
                Font      = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.Silver,
                Location  = new Point(10, 75),
                Size      = new Size(220, 20)
            };

            var valueLbl = new Label
            {
                Text      = "...",
                Font      = new Font("Segoe UI", 22F, FontStyle.Bold),
                ForeColor = Color.White,
                Location  = new Point(10, 98),
                Size      = new Size(220, 40)
            };

            card.Controls.AddRange(new Control[] { iconLbl, titleLbl, valueLbl });
            Controls.Add(card);
            return valueLbl;
        }

        private async System.Threading.Tasks.Task LoadDataAsync()
        {
            try
            {
                var today   = DateTime.Today;
                var summary = await _finance.GetSummaryAsync(today, today);
                var orders  = await _finance.GetOrderCountByDateAsync(today);
                var low     = await _finance.GetLowStockCountAsync();
                var custs   = await _finance.GetTotalCustomersAsync();

                if (InvokeRequired)
                {
                    Invoke(new Action(() => UpdateLabels(summary.Sales, orders, low, custs)));
                }
                else { UpdateLabels(summary.Sales, orders, low, custs); }
            }
            catch (Exception ex)
            {
                if (InvokeRequired) Invoke(new Action(() => ShowError(ex.Message)));
                else ShowError(ex.Message);
            }
        }

        private void UpdateLabels(decimal sales, int orders, int low, int customers)
        {
            lblTodaySales.Text  = sales.ToString("C0");
            lblOrdersToday.Text = orders.ToString();
            lblLowStock.Text    = low.ToString();
            lblCustomers.Text   = customers.ToString();
        }

        private void ShowError(string msg) => lblTodaySales.Text = "Error";

        private static Label MakeLabel(string text, float size, FontStyle style, Color color)
        {
            return new Label
            {
                Text      = text,
                Font      = new Font("Segoe UI", size, style),
                ForeColor = color,
                AutoSize  = true,
                BackColor = Color.Transparent
            };
        }
    }
}

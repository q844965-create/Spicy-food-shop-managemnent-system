using nawab_sweets.Model_classes;
using nawab_sweets.Repositories;
using nawab_sweets.Services;
using nawab_sweets.Forms.UserControls;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace nawab_sweets.Forms
{
    public partial class ManagerDashboardForm : Form
    {
        private readonly User _currentUser;
        private readonly FinanceService _financeService = new FinanceService();
        private List<Button> _navButtons;

        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HT_CAPTION = 0x2;
        [DllImport("user32.dll")] public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [DllImport("user32.dll")] public static extern bool ReleaseCapture();

        public ManagerDashboardForm(User user)
        {
            _currentUser = user;
            InitializeComponent();
            _navButtons = new List<Button> {
                btnNavDashboard, btnNavPOS, btnNavProducts,
                btnNavOrders, btnNavCustomers, btnNavSuppliers, btnNavLogout
            };
            SetupUI();
        }

        private void SetupUI()
        {
            lblUserInfo.Text = "Manager: " + (_currentUser?.Username ?? "");
            lblDate.Text     = "Date: " + DateTime.Now.ToString("dd-MMM-yyyy");

            SetupNavButton(btnNavDashboard, "Dashboard",  "⏱");
            SetupNavButton(btnNavPOS,       "Place Order","🛒");
            SetupNavButton(btnNavProducts,  "Products",   "🍔");
            SetupNavButton(btnNavOrders,    "Orders",     "🧾");
            SetupNavButton(btnNavCustomers, "Customers",  "👥");
            SetupNavButton(btnNavSuppliers, "Suppliers",  "📦");
            SetupNavButton(btnNavLogout,    "Logout",     "🚪");

            foreach (var btn in _navButtons)
                if (btn != btnNavLogout) btn.Click += NavButton_Click;

            btnNavLogout.Click += (s, e) => { new LoginForm().Show(); this.Close(); };
            topBarOrange.MouseDown += TopBar_MouseDown;
            headerWhite.MouseDown  += TopBar_MouseDown;
            btnClose.Click  += (s, e) => Application.Exit();
            btnMinimize.Click += (s, e) => WindowState = FormWindowState.Minimized;

            SetActiveMenu(btnNavDashboard);
        }

        private void NavButton_Click(object sender, EventArgs e)
        {
            SetActiveMenu(sender as Button);
        }

        private void SetActiveMenu(Button activeBtn)
        {
            foreach (var btn in _navButtons)
            {
                btn.Tag       = "";
                btn.BackColor = Color.Transparent;
                btn.ForeColor = Color.FromArgb(200, 200, 210);
                btn.Font      = new Font("Segoe UI", 11.5F, FontStyle.Regular);
                btn.Invalidate();
            }
            activeBtn.Tag       = "active";
            activeBtn.BackColor = Color.FromArgb(16, 22, 26);
            activeBtn.ForeColor = Color.White;
            activeBtn.Font      = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            activeBtn.Invalidate();

            string raw = activeBtn.Text.Trim();
            lblPageTitle.Text = raw.Contains(" ") ? raw.Substring(raw.IndexOf(' ') + 1).Trim() : raw;

            LoadView(activeBtn);
        }

        private void LoadView(Button activeBtn)
        {
            mainContentPanel.Controls.Clear();
            UserControl uc = null;

            if (activeBtn == btnNavDashboard)
                uc = new ManagerHomeControl(_financeService);
            else if (activeBtn == btnNavPOS)
                uc = new PlaceOrderControl(_currentUser);
            else if (activeBtn == btnNavProducts)
                uc = new ProductsCrudControl();
            else if (activeBtn == btnNavCustomers)
                uc = new CustomersCrudControl();
            else if (activeBtn == btnNavSuppliers)
                uc = new SuppliersCrudControl();
            else if (activeBtn == btnNavOrders)
                uc = new OrdersControl();
            else
                uc = new EntityCrudControl(lblPageTitle.Text);

            if (uc != null) { uc.Dock = DockStyle.Fill; mainContentPanel.Controls.Add(uc); }
        }

        private void TopBar_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left) { ReleaseCapture(); SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0); }
        }
    }
}

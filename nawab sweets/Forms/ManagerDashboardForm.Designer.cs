namespace nawab_sweets.Forms
{
    partial class ManagerDashboardForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private System.Windows.Forms.Panel sidebarPanel;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Label lblUserInfo;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Button btnNavDashboard;
        private System.Windows.Forms.Button btnNavPOS;
        private System.Windows.Forms.Button btnNavProducts;
        private System.Windows.Forms.Button btnNavOrders;
        private System.Windows.Forms.Button btnNavCustomers;
        private System.Windows.Forms.Button btnNavSuppliers;
        private System.Windows.Forms.Button btnNavLogout;
        private System.Windows.Forms.Panel  topBarOrange;
        private System.Windows.Forms.Label  btnClose;
        private System.Windows.Forms.Label  btnMinimize;
        private System.Windows.Forms.Panel  headerWhite;
        private System.Windows.Forms.Label  lblPageTitle;
        public  System.Windows.Forms.Panel  mainContentPanel;

        private void InitializeComponent()
        {
            sidebarPanel   = new System.Windows.Forms.Panel();
            lblLogo        = new System.Windows.Forms.Label();
            lblUserInfo    = new System.Windows.Forms.Label();
            lblDate        = new System.Windows.Forms.Label();
            btnNavDashboard= new System.Windows.Forms.Button();
            btnNavPOS      = new System.Windows.Forms.Button();
            btnNavProducts = new System.Windows.Forms.Button();
            btnNavOrders   = new System.Windows.Forms.Button();
            btnNavCustomers= new System.Windows.Forms.Button();
            btnNavSuppliers= new System.Windows.Forms.Button();
            btnNavLogout   = new System.Windows.Forms.Button();
            topBarOrange   = new System.Windows.Forms.Panel();
            btnClose       = new System.Windows.Forms.Label();
            btnMinimize    = new System.Windows.Forms.Label();
            headerWhite    = new System.Windows.Forms.Panel();
            lblPageTitle   = new System.Windows.Forms.Label();
            mainContentPanel = new System.Windows.Forms.Panel();

            sidebarPanel.SuspendLayout();
            topBarOrange.SuspendLayout();
            headerWhite.SuspendLayout();
            SuspendLayout();

            // Sidebar
            sidebarPanel.BackColor = System.Drawing.Color.FromArgb(22, 30, 35);
            sidebarPanel.Dock      = System.Windows.Forms.DockStyle.Left;
            sidebarPanel.Size      = new System.Drawing.Size(250, 780);
            sidebarPanel.Controls.AddRange(new System.Windows.Forms.Control[]
                { lblLogo, btnNavDashboard, btnNavPOS, btnNavProducts, btnNavOrders,
                  btnNavCustomers, btnNavSuppliers, btnNavLogout, lblUserInfo, lblDate });

            lblLogo.Text      = "NAWAB\nSPICES";
            lblLogo.Font      = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic);
            lblLogo.ForeColor = System.Drawing.Color.White;
            lblLogo.Location  = new System.Drawing.Point(10, 18);
            lblLogo.Size      = new System.Drawing.Size(230, 72);
            lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            int sy = 100, h = 45;
            btnNavDashboard.Location = new System.Drawing.Point(0, sy);       btnNavDashboard.Size = new System.Drawing.Size(250, h);
            btnNavPOS.Location       = new System.Drawing.Point(0, sy+h);     btnNavPOS.Size       = new System.Drawing.Size(250, h);
            btnNavProducts.Location  = new System.Drawing.Point(0, sy+h*2);   btnNavProducts.Size  = new System.Drawing.Size(250, h);
            btnNavOrders.Location    = new System.Drawing.Point(0, sy+h*3);   btnNavOrders.Size    = new System.Drawing.Size(250, h);
            btnNavCustomers.Location = new System.Drawing.Point(0, sy+h*4);   btnNavCustomers.Size = new System.Drawing.Size(250, h);
            btnNavSuppliers.Location = new System.Drawing.Point(0, sy+h*5);   btnNavSuppliers.Size = new System.Drawing.Size(250, h);
            btnNavLogout.Location    = new System.Drawing.Point(0, sy+h*6+20);btnNavLogout.Size    = new System.Drawing.Size(250, h);

            lblUserInfo.Font      = new System.Drawing.Font("Segoe UI", 9F);
            lblUserInfo.ForeColor = System.Drawing.Color.LightGray;
            lblUserInfo.Location  = new System.Drawing.Point(15, 720);
            lblUserInfo.Size      = new System.Drawing.Size(220, 20);

            lblDate.Font      = new System.Drawing.Font("Segoe UI", 9F);
            lblDate.ForeColor = System.Drawing.Color.LightGray;
            lblDate.Location  = new System.Drawing.Point(15, 745);
            lblDate.Size      = new System.Drawing.Size(220, 20);

            // Orange top bar
            topBarOrange.BackColor = System.Drawing.Color.FromArgb(243, 112, 33);
            topBarOrange.Dock      = System.Windows.Forms.DockStyle.Top;
            topBarOrange.Size      = new System.Drawing.Size(1030, 30);
            topBarOrange.Controls.AddRange(new System.Windows.Forms.Control[] { btnClose, btnMinimize });

            btnClose.Text      = "X";
            btnClose.Font      = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnClose.ForeColor = System.Drawing.Color.White;
            btnClose.AutoSize  = true;
            btnClose.Cursor    = System.Windows.Forms.Cursors.Hand;
            btnClose.Location  = new System.Drawing.Point(1000, 5);

            btnMinimize.Text      = "−";
            btnMinimize.Font      = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            btnMinimize.ForeColor = System.Drawing.Color.White;
            btnMinimize.AutoSize  = true;
            btnMinimize.Cursor    = System.Windows.Forms.Cursors.Hand;
            btnMinimize.Location  = new System.Drawing.Point(968, 3);

            // White header
            headerWhite.BackColor = System.Drawing.Color.White;
            headerWhite.Dock      = System.Windows.Forms.DockStyle.Top;
            headerWhite.Size      = new System.Drawing.Size(1030, 70);
            headerWhite.Controls.Add(lblPageTitle);

            lblPageTitle.AutoSize  = true;
            lblPageTitle.Font      = new System.Drawing.Font("Segoe UI Light", 22F);
            lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(50, 50, 50);
            lblPageTitle.Location  = new System.Drawing.Point(22, 14);

            // Main content
            mainContentPanel.BackColor = System.Drawing.Color.FromArgb(248, 248, 250);
            mainContentPanel.Dock      = System.Windows.Forms.DockStyle.Fill;

            // Form
            ClientSize       = new System.Drawing.Size(1280, 780);
            FormBorderStyle  = System.Windows.Forms.FormBorderStyle.None;
            StartPosition    = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text             = "Nawab Spices - Manager";

            Controls.AddRange(new System.Windows.Forms.Control[]
                { mainContentPanel, headerWhite, topBarOrange, sidebarPanel });

            sidebarPanel.ResumeLayout(false);
            topBarOrange.ResumeLayout(false);
            topBarOrange.PerformLayout();
            headerWhite.ResumeLayout(false);
            headerWhite.PerformLayout();
            ResumeLayout(false);
        }

        private void SetupNavButton(System.Windows.Forms.Button btn, string text, string icon)
        {
            btn.Text      = "  " + icon + "   " + text;
            btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            btn.Padding   = new System.Windows.Forms.Padding(12, 0, 0, 0);
            btn.Font      = new System.Drawing.Font("Segoe UI", 11.5F);
            btn.Cursor    = System.Windows.Forms.Cursors.Hand;
            btn.BackColor = System.Drawing.Color.Transparent;
            btn.ForeColor = System.Drawing.Color.FromArgb(200, 200, 210);

            btn.MouseEnter += (s, e) => { if (btn.Tag?.ToString() != "active") btn.ForeColor = System.Drawing.Color.White; };
            btn.MouseLeave += (s, e) => { if (btn.Tag?.ToString() != "active") btn.ForeColor = System.Drawing.Color.FromArgb(200, 200, 210); };
            btn.Paint += (s, e) => {
                if (btn.Tag?.ToString() == "active")
                    using (var b = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(243, 112, 33)))
                        e.Graphics.FillRectangle(b, 0, 0, 6, btn.Height);
            };
        }
    }
}

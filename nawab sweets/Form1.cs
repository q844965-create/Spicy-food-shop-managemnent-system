using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace nawab_sweets
{
    public partial class Form1 : Form
    {
        // Colors for UI state
        private Color _btnDefaultColor = Color.FromArgb(44, 30, 22);
        private Color _btnHoverColor = Color.FromArgb(74, 51, 38);
        private Color _btnActiveColor = Color.FromArgb(212, 163, 115);

        public Form1()
        {
            InitializeComponent();
            SetupUI();

        }

        private void SetupUI()
        {
            // Set up button hover events
            Button[] menuButtons = { btnDashboard, btnOrders, btnProducts, btnCustomers, btnSettings };
            foreach (var btn in menuButtons)
            {
                btn.MouseEnter += (s, e) => { if (btn.BackColor != _btnActiveColor) btn.BackColor = _btnHoverColor; };
                btn.MouseLeave += (s, e) => { if (btn.BackColor != _btnActiveColor) btn.BackColor = _btnDefaultColor; };
                btn.Click += MenuButton_Click;
            }

            // Set default active button
            SetActiveButton(btnDashboard);

            // Style DataGridView
            dgvRecentOrders.BorderStyle = BorderStyle.None;
            dgvRecentOrders.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(238, 239, 249);
            dgvRecentOrders.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvRecentOrders.DefaultCellStyle.SelectionBackColor = Color.FromArgb(212, 163, 115);
            dgvRecentOrders.DefaultCellStyle.SelectionForeColor = Color.WhiteSmoke;
            dgvRecentOrders.BackgroundColor = Color.White;

            dgvRecentOrders.EnableHeadersVisualStyles = false;
            dgvRecentOrders.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvRecentOrders.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(44, 30, 22);
            dgvRecentOrders.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvRecentOrders.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvRecentOrders.ColumnHeadersHeight = 40;
        }

        private void MenuButton_Click(object sender, EventArgs e)
        {
            Button clickedBtn = sender as Button;
            SetActiveButton(clickedBtn);
            lblTitle.Text = clickedBtn.Text;
        }

        private void SetActiveButton(Button activeBtn)
        {
            Button[] menuButtons = { btnDashboard, btnOrders, btnProducts, btnCustomers, btnSettings };
            foreach (var btn in menuButtons)
            {
                btn.BackColor = _btnDefaultColor;
                btn.ForeColor = Color.Gainsboro;
            }

            activeBtn.BackColor = _btnActiveColor;
            activeBtn.ForeColor = Color.White;
        }


    }
}

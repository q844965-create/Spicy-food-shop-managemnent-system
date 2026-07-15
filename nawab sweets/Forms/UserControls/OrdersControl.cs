using nawab_sweets.Model_classes;
using nawab_sweets.Repositories;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace nawab_sweets.Forms.UserControls
{
    public class OrdersControl : UserControl
    {
        private OrderRepository _repo;
        private DataGridView _grid;

        public OrdersControl()
        {
            _repo = new OrderRepository();
            BackColor = Color.FromArgb(248, 248, 250);
            BuildUI();
            _ = LoadDataAsync();
        }

        private void BuildUI()
        {
            var lblTitle = new Label { Text = "Orders Management", Font = new Font("Segoe UI", 16F, FontStyle.Bold), ForeColor = Color.FromArgb(30,30,40), Location = new Point(20, 20), Size = new Size(300, 32), BackColor = Color.Transparent };
            Controls.Add(lblTitle);

            _grid = new DataGridView
            {
                AllowUserToAddRows = false, AllowUserToDeleteRows = false, ReadOnly = true,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                EnableHeadersVisualStyles = false, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Location = new Point(20, 70), Size = new Size(950, 500)
            };
            _grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(22, 30, 35);
            _grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            _grid.ColumnHeadersDefaultCellStyle.Font      = new Font("Segoe UI", 10F, FontStyle.Bold);
            _grid.ColumnHeadersHeight = 40;
            _grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(243, 112, 33);
            _grid.DefaultCellStyle.SelectionForeColor = Color.White;
            _grid.DefaultCellStyle.Font               = new Font("Segoe UI", 10F);
            _grid.RowTemplate.Height = 38;

            Controls.Add(_grid);
        }

        private async System.Threading.Tasks.Task LoadDataAsync()
        {
            try
            {
                var orders = await _repo.GetAllOrderSummariesAsync();
                var dt = new DataTable();
                dt.Columns.Add("Order ID");
                dt.Columns.Add("Customer Name");
                dt.Columns.Add("Final Amount");
                dt.Columns.Add("Date");
                dt.Columns.Add("Status");

                foreach (var o in orders)
                    dt.Rows.Add(o.OrderId, o.CustomerName, o.FinalAmount.ToString("C2"), o.OrderDate.ToString("dd-MMM-yyyy hh:mm tt"), o.OrderStatus.ToString());

                if (InvokeRequired) Invoke(new Action(() => _grid.DataSource = dt));
                else _grid.DataSource = dt;
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); }
        }
    }
}

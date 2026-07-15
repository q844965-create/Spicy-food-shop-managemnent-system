using nawab_sweets.Model_classes;
using nawab_sweets.Repositories;
using nawab_sweets.Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;

namespace nawab_sweets.Forms.UserControls
{
    /// <summary>POS / Place Order screen for the manager with Print receipt support.</summary>
    public class PlaceOrderControl : UserControl
    {
        private readonly User         _user;
        private readonly OrderService _orderService;
        private readonly ProductRepository _productRepo = new ProductRepository();
        private readonly CustomerRepository _customerRepo = new CustomerRepository();

        // Cart
        private List<CartItem> _cart = new List<CartItem>();
        private List<Product>  _allProducts = new List<Product>();
        private List<Customer> _allCustomers = new List<Customer>();

        // Controls
        private ComboBox cboCustomer;
        private ComboBox cboProduct;
        private NumericUpDown nudQty;
        private Button btnAddToCart, btnPlaceOrder, btnPrint;
        private DataGridView gridCart;
        private Label lblTotal, lblOrderStatus;
        private RadioButton rbPending, rbPaid;
        private Order _lastOrder;
        private List<CartItem> _lastOrderItems = new List<CartItem>();
        private decimal _lastPaid = 0m;
        private string _lastCustomerName = "";

        private class CartItem
        {
            public Product Product  { get; set; }
            public int     Quantity { get; set; }
            public decimal LineTotal => Product.ProductPrice * Quantity;
        }

        public PlaceOrderControl(User user)
        {
            _user         = user;
            _orderService = new OrderService(new OrderRepository(), _productRepo);
            BackColor     = Color.FromArgb(248, 248, 250);
            BuildUI();
            _ = LoadDataAsync();
        }

        private void BuildUI()
        {
            var title = new Label { Text = "🛒  Place New Order", Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30,30,40), Location = new Point(20, 18), Size = new Size(400, 36), BackColor = Color.Transparent };
            Controls.Add(title);

            // Customer row
            var lc = new Label { Text = "Customer:", Font = new Font("Segoe UI", 10F), Location = new Point(20, 70), AutoSize = true };
            cboCustomer = new ComboBox { Location = new Point(110, 67), Size = new Size(260, 28),
                DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10F) };
            Controls.AddRange(new Control[] { lc, cboCustomer });

            // Product row
            var lp = new Label { Text = "Product:", Font = new Font("Segoe UI", 10F), Location = new Point(20, 110), AutoSize = true };
            cboProduct = new ComboBox { Location = new Point(110, 107), Size = new Size(320, 28),
                DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10F) };
            var lq = new Label { Text = "Qty:", Font = new Font("Segoe UI", 10F), Location = new Point(445, 110), AutoSize = true };
            nudQty = new NumericUpDown { Location = new Point(480, 107), Size = new Size(75, 28),
                Minimum = 1, Maximum = 999, Value = 1, Font = new Font("Segoe UI", 10F) };

            btnAddToCart = new Button { Text = "+ Add", Location = new Point(570, 105), Size = new Size(90, 32),
                BackColor = Color.FromArgb(52, 152, 219), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            btnAddToCart.FlatAppearance.BorderSize = 0;
            btnAddToCart.Click += BtnAddToCart_Click;
            Controls.AddRange(new Control[] { lp, cboProduct, lq, nudQty, btnAddToCart });

            // Cart grid
            gridCart = new DataGridView
            {
                Location = new Point(20, 155), Size = new Size(720, 280),
                AllowUserToAddRows = false, AllowUserToDeleteRows = false, ReadOnly = false,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                EnableHeadersVisualStyles = false, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            gridCart.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(22, 30, 35);
            gridCart.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gridCart.ColumnHeadersDefaultCellStyle.Font      = new Font("Segoe UI", 10F, FontStyle.Bold);
            gridCart.ColumnHeadersHeight = 38;
            gridCart.DefaultCellStyle.SelectionBackColor = Color.FromArgb(243, 112, 33);
            gridCart.DefaultCellStyle.SelectionForeColor = Color.White;
            gridCart.DefaultCellStyle.Font               = new Font("Segoe UI", 10F);
            gridCart.RowTemplate.Height = 35;

            // Delete button column
            var btnCol = new DataGridViewButtonColumn { HeaderText = "Remove", Text = "✕", UseColumnTextForButtonValue = true, Width = 70 };
            gridCart.Columns.AddRange(
                new DataGridViewTextBoxColumn { HeaderText = "Product",   DataPropertyName = "ProductName" },
                new DataGridViewTextBoxColumn { HeaderText = "Unit Price",DataPropertyName = "PriceStr" },
                new DataGridViewTextBoxColumn { HeaderText = "Qty",       DataPropertyName = "QtyStr" },
                new DataGridViewTextBoxColumn { HeaderText = "Line Total", DataPropertyName = "LineTotalStr" },
                btnCol
            );
            gridCart.CellClick += GridCart_CellClick;
            Controls.Add(gridCart);

            // Total
            lblTotal = new Label { Text = "Total: Rs. 0.00", Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(243, 112, 33), Location = new Point(20, 448), Size = new Size(300, 32), BackColor = Color.Transparent };
            Controls.Add(lblTotal);

            // Payment Status
            var lblStatus = new Label { Text = "Payment:", Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(60,60,60), Location = new Point(20, 492), AutoSize = true, BackColor = Color.Transparent };

            rbPaid = new RadioButton { Text = "Paid", Font = new Font("Segoe UI", 10F),
                Location = new Point(100, 491), AutoSize = true, BackColor = Color.Transparent,
                ForeColor = Color.FromArgb(39, 174, 96), Checked = true };

            rbPending = new RadioButton { Text = "Pending (Udhar)", Font = new Font("Segoe UI", 10F),
                Location = new Point(165, 491), AutoSize = true, BackColor = Color.Transparent,
                ForeColor = Color.FromArgb(230, 126, 34) };

            Controls.AddRange(new Control[] { lblStatus, rbPaid, rbPending });

            // Action buttons
            btnPlaceOrder = new Button { Text = "✔  Place Order", Location = new Point(20, 535), Size = new Size(180, 42),
                BackColor = Color.FromArgb(243, 112, 33), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 13F, FontStyle.Bold) };
            btnPlaceOrder.FlatAppearance.BorderSize = 0;
            btnPlaceOrder.Click += BtnPlaceOrder_Click;

            btnPrint = new Button { Text = "🖨 Print Receipt", Location = new Point(215, 535), Size = new Size(170, 42),
                BackColor = Color.FromArgb(22, 30, 35), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 12F, FontStyle.Bold), Enabled = false };
            btnPrint.FlatAppearance.BorderSize = 0;
            btnPrint.Click += BtnPrint_Click;

            lblOrderStatus = new Label { Text = "", Font = new Font("Segoe UI", 10F), ForeColor = Color.Green,
                Location = new Point(400, 546), Size = new Size(360, 22), BackColor = Color.Transparent };

            Controls.AddRange(new Control[] { btnPlaceOrder, btnPrint, lblOrderStatus });
        }

        private async System.Threading.Tasks.Task LoadDataAsync()
        {
            try
            {
                _allProducts  = await _productRepo.GetAllAsync();
                _allCustomers = await _customerRepo.GetAllAsync();

                var walkIn = _allCustomers.FirstOrDefault(c => c.CustomerName == "Walk-in Customer");
                if (walkIn == null)
                {
                    var newWalkIn = new Customer { CustomerName = "Walk-in Customer", CustomerPhone = "", CustomerEmail = "", CustomerAddress = "" };
                    newWalkIn.CustomerId = await _customerRepo.AddAsync(newWalkIn);
                    _allCustomers.Add(newWalkIn);
                    walkIn = newWalkIn;
                }

                void Populate()
                {
                    foreach (var p in _allProducts)
                        cboProduct.Items.Add(p);
                    cboProduct.DisplayMember = "ProductName";

                    foreach (var c in _allCustomers)
                        cboCustomer.Items.Add(c);
                    cboCustomer.DisplayMember = "CustomerName";
                    cboCustomer.SelectedItem = walkIn;
                }
                if (InvokeRequired) Invoke(new Action(Populate)); else Populate();
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); }
        }

        private void BtnAddToCart_Click(object sender, EventArgs e)
        {
            if (cboProduct.SelectedItem is Product product)
            {
                int qty = (int)nudQty.Value;
                var existing = _cart.FirstOrDefault(c => c.Product.ProductId == product.ProductId);
                if (existing != null) existing.Quantity += qty;
                else _cart.Add(new CartItem { Product = product, Quantity = qty });
                RefreshGrid();
            }
        }

        private void GridCart_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 4 && e.RowIndex >= 0)
            {
                _cart.RemoveAt(e.RowIndex);
                RefreshGrid();
            }
        }

        private void RefreshGrid()
        {
            gridCart.Rows.Clear();
            foreach (var item in _cart)
            {
                gridCart.Rows.Add(item.Product.ProductName,
                    item.Product.ProductPrice.ToString("C2"),
                    item.Quantity,
                    item.LineTotal.ToString("C2"),
                    "✕");
            }
            decimal total = _cart.Sum(c => c.LineTotal);
            lblTotal.Text   = $"Total: Rs. {total:N2}";
        }

        private async void BtnPlaceOrder_Click(object sender, EventArgs e)
        {
            if (_cart.Count == 0) { MessageBox.Show("Cart is empty.", "No Items"); return; }

            btnPlaceOrder.Enabled = false;
            try
            {
                int customerId = 1;
                if (cboCustomer.SelectedItem is Customer c) customerId = c.CustomerId;

                var lines = _cart.Select(ci => new OrderLineRequest
                    { ProductId = ci.Product.ProductId, Quantity = ci.Quantity }).ToList();

                bool isPaid = rbPaid.Checked;
                OrderStatus chosenStatus = isPaid ? OrderStatus.Paid : OrderStatus.Pending;

                _lastOrder = await _orderService.PlaceOrderAsync(customerId, lines, 0, chosenStatus);

                // Only record a payment row if customer is actually paying now
                decimal payNow = 0m;
                _lastCustomerName = (cboCustomer.SelectedItem is Customer cust) ? cust.CustomerName : "Walk-in";
                if (isPaid)
                {
                    payNow = _lastOrder.FinalAmount;
                    var credit = new CreditService();
                    await credit.RecordPaymentAsync(_lastOrder.OrderId, payNow, PaymentMethod.Cash);
                    await ActivityLogService.Instance.LogAsync("PAYMENT_RECORDED",
                        $"Full payment of Rs.{payNow:N2} recorded for Order #{_lastOrder.OrderId} ({_lastCustomerName}).",
                        "Order", _lastOrder.OrderId);
                }

                _lastOrderItems  = new List<CartItem>(_cart);
                _lastPaid        = payNow;

                string statusLabel = isPaid ? "Paid ✔" : "Pending (Udhar)";
                await ActivityLogService.Instance.LogAsync("ORDER_PLACED",
                    $"Order #{_lastOrder.OrderId} placed for {_lastCustomerName} — Rs.{_lastOrder.FinalAmount:N2} [{statusLabel}].",
                    "Order", _lastOrder.OrderId);

                lblOrderStatus.Text      = $"✔ Order #{_lastOrder.OrderId} placed — {statusLabel}";
                lblOrderStatus.ForeColor = isPaid ? Color.Green : Color.FromArgb(230, 126, 34);
                btnPrint.Enabled         = true;
                _cart.Clear();
                RefreshGrid();
            }
            catch (Exception ex)
            {
                lblOrderStatus.Text      = "Error: " + ex.Message;
                lblOrderStatus.ForeColor = Color.Red;
            }
            finally { btnPlaceOrder.Enabled = true; }
        }

        private void BtnPrint_Click(object sender, EventArgs e)
        {
            if (_lastOrder == null) return;

            decimal due = _lastOrder.FinalAmount - _lastPaid;

            // Build receipt text
            var receipt = new System.Text.StringBuilder();
            receipt.AppendLine("=====================================");
            receipt.AppendLine("          NAWAB SPICES");
            receipt.AppendLine("         Customer Receipt");
            receipt.AppendLine("=====================================");
            receipt.AppendLine($"Order #   : {_lastOrder.OrderId}");
            receipt.AppendLine($"Date      : {_lastOrder.OrderDate:dd-MMM-yyyy HH:mm}");
            receipt.AppendLine($"Customer  : {_lastCustomerName}");
            receipt.AppendLine("-------------------------------------");
            foreach (var item in _lastOrderItems)
                receipt.AppendLine($"{item.Product.ProductName,-22} x{item.Quantity}  {item.LineTotal:C2}");
            receipt.AppendLine("-------------------------------------");
            receipt.AppendLine($"{"Total:",-30} {_lastOrder.FinalAmount:C2}");
            receipt.AppendLine($"{"Paid:",-30} {_lastPaid:C2}");
            receipt.AppendLine($"{"Balance Due:",-30} {due:C2}");
            receipt.AppendLine("=====================================");
            receipt.AppendLine("     Thank you for your visit!");
            receipt.AppendLine("=====================================");

            string receiptText = receipt.ToString();

            var pd = new PrintDocument();
            pd.PrintPage += (s, ev) =>
            {
                ev.Graphics.DrawString(receiptText,
                    new Font("Courier New", 9F), Brushes.Black, ev.MarginBounds);
            };

            using (var preview = new PrintPreviewDialog { Document = pd, Width = 500, Height = 700 })
            {
                preview.ShowDialog();
            }
        }
    }
}

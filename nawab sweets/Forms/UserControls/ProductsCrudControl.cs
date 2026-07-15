using nawab_sweets.Model_classes;
using nawab_sweets.Repositories;
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;

namespace nawab_sweets.Forms.UserControls
{
    public class ProductsCrudControl : UserControl
    {
        private readonly ProductRepository _repo = new ProductRepository();
        
        private DataGridView grid;
        private Panel sidePanel;
        private TextBox txtSearch;
        
        // Editor Fields
        private TextBox txtId, txtName, txtDesc, txtCategory;
        private NumericUpDown nudPrice, nudCostPrice, nudStock;
        private Label lblTitle;
        private bool isEditMode = false;

        public ProductsCrudControl()
        {
            BackColor = Color.FromArgb(248, 248, 250);
            BuildUI();
            _ = LoadDataAsync();
        }

        private void BuildUI()
        {
            var header = new Label { Text = "Products Management", Font = new Font("Segoe UI", 20F, FontStyle.Regular),
                ForeColor = Color.FromArgb(40,40,40), Location = new Point(20, 15), Size = new Size(400, 40), BackColor = Color.Transparent };
            Controls.Add(header);

            var btnAdd = new Button { Text = "+ Add Product", Location = new Point(20, 70), Size = new Size(130, 35),
                BackColor = Color.FromArgb(243, 112, 33), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.Click += (s, e) => OpenEditor(null);
            Controls.Add(btnAdd);

            txtSearch = new TextBox { Location = new Point(160, 75), Size = new Size(200, 25), Font = new Font("Segoe UI", 10F) };
            txtSearch.TextChanged += async (s, e) => await LoadDataAsync(txtSearch.Text);
            Controls.Add(txtSearch);

            grid = new DataGridView { Location = new Point(20, 120), Size = new Size(700, 500),
                AllowUserToAddRows = false, AllowUserToDeleteRows = false, ReadOnly = true,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                EnableHeadersVisualStyles = false, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(22, 30, 35);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grid.ColumnHeadersHeight = 40;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(243, 112, 33);
            grid.DefaultCellStyle.SelectionForeColor = Color.White;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            grid.RowTemplate.Height = 38;

            grid.Columns.AddRange(
                new DataGridViewTextBoxColumn { HeaderText = "ID", DataPropertyName = "ProductId", Width = 50 },
                new DataGridViewTextBoxColumn { HeaderText = "Name", DataPropertyName = "ProductName" },
                new DataGridViewTextBoxColumn { HeaderText = "Category", DataPropertyName = "ProductCategory" },
                new DataGridViewTextBoxColumn { HeaderText = "Price", DataPropertyName = "ProductPrice" },
                new DataGridViewTextBoxColumn { HeaderText = "Stock", DataPropertyName = "ProductStock" },
                new DataGridViewButtonColumn { HeaderText = "Edit", Text = "✎ Edit", UseColumnTextForButtonValue = true, Width = 70 },
                new DataGridViewButtonColumn { HeaderText = "Delete", Text = "✕ Del", UseColumnTextForButtonValue = true, Width = 70 }
            );
            grid.CellClick += Grid_CellClick;
            Controls.Add(grid);

            BuildSidePanel();
        }

        private void BuildSidePanel()
        {
            sidePanel = new Panel { Location = new Point(740, 0), Size = new Size(300, 700), BackColor = Color.White, Visible = false };
            var shadow = new Panel { Dock = DockStyle.Left, Width = 1, BackColor = Color.LightGray };
            sidePanel.Controls.Add(shadow);

            lblTitle = new Label { Text = "Add Product", Font = new Font("Segoe UI", 14F, FontStyle.Bold), Location = new Point(20, 20), Size = new Size(200, 30) };
            sidePanel.Controls.Add(lblTitle);

            int y = 70;
            
            txtId = new TextBox { Visible = false };
            sidePanel.Controls.Add(txtId);

            txtName = AddField("Name:", y, out y);
            txtCategory = AddField("Category:", y, out y);
            txtDesc = AddField("Description:", y, out y);
            
            nudPrice = AddNumericField("Sale Price:", y, out y, 999999, 2);
            nudCostPrice = AddNumericField("Cost Price:", y, out y, 999999, 2);
            nudStock = AddNumericField("Stock:", y, out y, 999999, 0);

            var btnSave = new Button { Text = "Save", Location = new Point(20, y + 20), Size = new Size(120, 35),
                BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            var btnCancel = new Button { Text = "Cancel", Location = new Point(150, y + 20), Size = new Size(120, 35),
                BackColor = Color.Gray, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => sidePanel.Visible = false;

            sidePanel.Controls.Add(btnSave);
            sidePanel.Controls.Add(btnCancel);
            Controls.Add(sidePanel);
        }

        private TextBox AddField(string label, int startY, out int nextY)
        {
            var lbl = new Label { Text = label, Location = new Point(20, startY), AutoSize = true, Font = new Font("Segoe UI", 9F) };
            var txt = new TextBox { Location = new Point(20, startY + 20), Size = new Size(250, 25), Font = new Font("Segoe UI", 10F) };
            sidePanel.Controls.Add(lbl);
            sidePanel.Controls.Add(txt);
            nextY = startY + 55;
            return txt;
        }

        private NumericUpDown AddNumericField(string label, int startY, out int nextY, int max, int dec)
        {
            var lbl = new Label { Text = label, Location = new Point(20, startY), AutoSize = true, Font = new Font("Segoe UI", 9F) };
            var nud = new NumericUpDown { Location = new Point(20, startY + 20), Size = new Size(250, 25), Font = new Font("Segoe UI", 10F),
                Maximum = max, DecimalPlaces = dec };
            sidePanel.Controls.Add(lbl);
            sidePanel.Controls.Add(nud);
            nextY = startY + 55;
            return nud;
        }

        private async System.Threading.Tasks.Task LoadDataAsync(string search = "")
        {
            try
            {
                var all = await _repo.GetAllAsync();
                if (!string.IsNullOrWhiteSpace(search))
                {
                    search = search.ToLower();
                    all = all.Where(p => p.ProductName.ToLower().Contains(search) || p.ProductCategory.ToLower().Contains(search)).ToList();
                }
                if (InvokeRequired) Invoke(new Action(() => grid.DataSource = all));
                else grid.DataSource = all;
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); }
        }

        private async void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var product = (Product)grid.Rows[e.RowIndex].DataBoundItem;

            if (grid.Columns[e.ColumnIndex].HeaderText == "Edit")
            {
                OpenEditor(product);
            }
            else if (grid.Columns[e.ColumnIndex].HeaderText == "Delete")
            {
                if (MessageBox.Show($"Delete product '{product.ProductName}'?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    await _repo.DeleteAsync(product.ProductId);
                    await LoadDataAsync(txtSearch.Text);
                }
            }
        }

        private void OpenEditor(Product p)
        {
            isEditMode = p != null;
            lblTitle.Text = isEditMode ? "Edit Product" : "Add Product";
            
            txtId.Text = p?.ProductId.ToString() ?? "0";
            txtName.Text = p?.ProductName ?? "";
            txtCategory.Text = p?.ProductCategory ?? "";
            txtDesc.Text = p?.ProductDescription ?? "";
            nudPrice.Value = p?.ProductPrice ?? 0;
            nudCostPrice.Value = p?.ProductCostPrice ?? 0;
            nudStock.Value = p?.ProductStock ?? 0;

            sidePanel.Visible = true;
        }

        private async void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text)) { MessageBox.Show("Name required."); return; }

            var p = new Product
            {
                ProductId = int.Parse(txtId.Text),
                ProductName = txtName.Text,
                ProductCategory = txtCategory.Text,
                ProductDescription = txtDesc.Text,
                ProductPrice = nudPrice.Value,
                ProductCostPrice = nudCostPrice.Value,
                ProductStock = (int)nudStock.Value
            };

            try
            {
                if (isEditMode) await _repo.UpdateAsync(p);
                else await _repo.AddAsync(p);

                sidePanel.Visible = false;
                await LoadDataAsync(txtSearch.Text);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error"); }
        }
    }
}

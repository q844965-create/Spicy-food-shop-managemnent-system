using nawab_sweets.Model_classes;
using nawab_sweets.Repositories;
using nawab_sweets.Services;
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;

namespace nawab_sweets.Forms.UserControls
{
    public class SuppliersCrudControl : UserControl
    {
        private readonly SupplierRepository _repo = new SupplierRepository();
        
        private DataGridView grid;
        private Panel sidePanel;
        private TextBox txtSearch;
        
        // Editor Fields
        private TextBox txtId, txtName, txtPhone, txtAddress, txtProducts, txtDesc;
        private ComboBox cboStatus;
        private Label lblTitle;
        private bool isEditMode = false;

        public SuppliersCrudControl()
        {
            BackColor = Color.FromArgb(248, 248, 250);
            BuildUI();
            _ = LoadDataAsync();
        }

        private void BuildUI()
        {
            var header = new Label { Text = "Suppliers Management", Font = new Font("Segoe UI", 20F, FontStyle.Regular),
                ForeColor = Color.FromArgb(40,40,40), Location = new Point(20, 15), Size = new Size(400, 40), BackColor = Color.Transparent };
            Controls.Add(header);

            var btnAdd = new Button { Text = "+ Add Supplier", Location = new Point(20, 70), Size = new Size(130, 35),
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
                new DataGridViewTextBoxColumn { HeaderText = "ID", DataPropertyName = "SupplierId", Width = 50 },
                new DataGridViewTextBoxColumn { HeaderText = "Name", DataPropertyName = "SupplierName" },
                new DataGridViewTextBoxColumn { HeaderText = "Phone", DataPropertyName = "SupplierPhone" },
                new DataGridViewTextBoxColumn { HeaderText = "Products", DataPropertyName = "SuppliedProducts" },
                new DataGridViewTextBoxColumn { HeaderText = "Status", DataPropertyName = "SupplierStatus" },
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

            lblTitle = new Label { Text = "Add Supplier", Font = new Font("Segoe UI", 14F, FontStyle.Bold), Location = new Point(20, 20), Size = new Size(200, 30) };
            sidePanel.Controls.Add(lblTitle);

            int y = 70;
            
            txtId = new TextBox { Visible = false };
            sidePanel.Controls.Add(txtId);

            txtName = AddField("Name:", y, out y);
            txtPhone = AddField("Phone:", y, out y);
            txtAddress = AddField("Address:", y, out y);
            txtProducts = AddField("Supplied Products:", y, out y);
            txtDesc = AddField("Description:", y, out y);

            var lblStat = new Label { Text = "Status:", Location = new Point(20, y), AutoSize = true, Font = new Font("Segoe UI", 9F) };
            cboStatus = new ComboBox { Location = new Point(20, y + 20), Size = new Size(250, 25), Font = new Font("Segoe UI", 10F), DropDownStyle = ComboBoxStyle.DropDownList };
            cboStatus.Items.AddRange(new string[] { "Active", "Inactive" });
            sidePanel.Controls.Add(lblStat);
            sidePanel.Controls.Add(cboStatus);
            y += 55;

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

        private async System.Threading.Tasks.Task LoadDataAsync(string search = "")
        {
            try
            {
                var all = await _repo.GetAllAsync();
                if (!string.IsNullOrWhiteSpace(search))
                {
                    search = search.ToLower();
                    all = all.Where(s => s.SupplierName.ToLower().Contains(search) || (s.SupplierPhone != null && s.SupplierPhone.Contains(search))).ToList();
                }
                if (InvokeRequired) Invoke(new Action(() => grid.DataSource = all));
                else grid.DataSource = all;
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); }
        }

        private async void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var supplier = (Supplier)grid.Rows[e.RowIndex].DataBoundItem;

            if (grid.Columns[e.ColumnIndex].HeaderText == "Edit")
            {
                OpenEditor(supplier);
            }
            else if (grid.Columns[e.ColumnIndex].HeaderText == "Delete")
            {
                if (MessageBox.Show($"Delete supplier '{supplier.SupplierName}'?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    await _repo.DeleteAsync(supplier.SupplierId);
                    await ActivityLogService.Instance.LogAsync("SUPPLIER_DELETED",
                        $"Supplier '{supplier.SupplierName}' (ID:{supplier.SupplierId}) deleted.",
                        "Supplier", supplier.SupplierId);
                    await LoadDataAsync(txtSearch.Text);
                }
            }
        }

        private void OpenEditor(Supplier s)
        {
            isEditMode = s != null;
            lblTitle.Text = isEditMode ? "Edit Supplier" : "Add Supplier";
            
            txtId.Text = s?.SupplierId.ToString() ?? "0";
            txtName.Text = s?.SupplierName ?? "";
            txtPhone.Text = s?.SupplierPhone ?? "";
            txtAddress.Text = s?.SupplierAddress ?? "";
            txtProducts.Text = s?.SuppliedProducts ?? "";
            txtDesc.Text = s?.SupplierDescription ?? "";
            cboStatus.SelectedItem = s?.SupplierStatus ?? "Active";

            sidePanel.Visible = true;
        }

        private async void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text)) { MessageBox.Show("Name required."); return; }

            if (!string.IsNullOrWhiteSpace(txtPhone.Text) && (txtPhone.Text.Length != 11 || !txtPhone.Text.All(char.IsDigit)))
            {
                MessageBox.Show("Phone number must be 11 digits.");
                return;
            }

            var s = new Supplier
            {
                SupplierId = int.Parse(txtId.Text),
                SupplierName = txtName.Text,
                SupplierPhone = txtPhone.Text,
                SupplierAddress = txtAddress.Text,
                SuppliedProducts = txtProducts.Text,
                SupplierDescription = txtDesc.Text,
                SupplierStatus = cboStatus.SelectedItem?.ToString() ?? "Active"
            };

            try
            {
                if (isEditMode)
                {
                    await _repo.UpdateAsync(s);
                    await ActivityLogService.Instance.LogAsync("SUPPLIER_UPDATED",
                        $"Supplier '{s.SupplierName}' (ID:{s.SupplierId}) updated.",
                        "Supplier", s.SupplierId);
                }
                else
                {
                    await _repo.AddAsync(s);
                    await ActivityLogService.Instance.LogAsync("SUPPLIER_ADDED",
                        $"New supplier '{s.SupplierName}' added.", "Supplier");
                }

                sidePanel.Visible = false;
                await LoadDataAsync(txtSearch.Text);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error"); }
        }
    }
}

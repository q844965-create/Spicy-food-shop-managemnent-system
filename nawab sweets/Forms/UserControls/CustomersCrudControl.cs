using nawab_sweets.Model_classes;
using nawab_sweets.Repositories;
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;

namespace nawab_sweets.Forms.UserControls
{
    public class CustomersCrudControl : UserControl
    {
        private readonly CustomerRepository _repo = new CustomerRepository();
        
        private DataGridView grid;
        private Panel sidePanel;
        private TextBox txtSearch;
        
        // Editor Fields
        private TextBox txtId, txtName, txtPhone, txtEmail, txtAddress;
        private Label lblTitle;
        private bool isEditMode = false;

        public CustomersCrudControl()
        {
            BackColor = Color.FromArgb(248, 248, 250);
            BuildUI();
            _ = LoadDataAsync();
        }

        private void BuildUI()
        {
            var header = new Label { Text = "Customers Management", Font = new Font("Segoe UI", 20F, FontStyle.Regular),
                ForeColor = Color.FromArgb(40,40,40), Location = new Point(20, 15), Size = new Size(400, 40), BackColor = Color.Transparent };
            Controls.Add(header);

            var btnAdd = new Button { Text = "+ Add Customer", Location = new Point(20, 70), Size = new Size(130, 35),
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
                new DataGridViewTextBoxColumn { HeaderText = "ID", DataPropertyName = "CustomerId", Width = 50 },
                new DataGridViewTextBoxColumn { HeaderText = "Name", DataPropertyName = "CustomerName" },
                new DataGridViewTextBoxColumn { HeaderText = "Phone", DataPropertyName = "CustomerPhone" },
                new DataGridViewTextBoxColumn { HeaderText = "Email", DataPropertyName = "CustomerEmail" },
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

            lblTitle = new Label { Text = "Add Customer", Font = new Font("Segoe UI", 14F, FontStyle.Bold), Location = new Point(20, 20), Size = new Size(200, 30) };
            sidePanel.Controls.Add(lblTitle);

            int y = 70;
            
            txtId = new TextBox { Visible = false };
            sidePanel.Controls.Add(txtId);

            txtName = AddField("Name:", y, out y);
            txtPhone = AddField("Phone:", y, out y);
            txtEmail = AddField("Email:", y, out y);
            txtAddress = AddField("Address:", y, out y);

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

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // CustomersCrudControl
            // 
            this.Name = "CustomersCrudControl";
            this.Load += new System.EventHandler(this.CustomersCrudControl_Load);
            this.ResumeLayout(false);

        }

        private void CustomersCrudControl_Load(object sender, EventArgs e)
        {

        }

        private async System.Threading.Tasks.Task LoadDataAsync(string search = "")
        {
            try
            {
                var all = await _repo.GetAllAsync();
                if (!string.IsNullOrWhiteSpace(search))
                {
                    search = search.ToLower();
                    all = all.Where(c => c.CustomerName.ToLower().Contains(search) || (c.CustomerPhone != null && c.CustomerPhone.Contains(search))).ToList();
                }
                if (InvokeRequired) Invoke(new Action(() => grid.DataSource = all));
                else grid.DataSource = all;
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); }
        }

        private async void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var customer = (Customer)grid.Rows[e.RowIndex].DataBoundItem;

            if (grid.Columns[e.ColumnIndex].HeaderText == "Edit")
            {
                OpenEditor(customer);
            }
            else if (grid.Columns[e.ColumnIndex].HeaderText == "Delete")
            {
                if (MessageBox.Show($"Delete customer '{customer.CustomerName}'?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    await _repo.DeleteAsync(customer.CustomerId);
                    await LoadDataAsync(txtSearch.Text);
                }
            }
        }

        private void OpenEditor(Customer c)
        {
            isEditMode = c != null;
            lblTitle.Text = isEditMode ? "Edit Customer" : "Add Customer";
            
            txtId.Text = c?.CustomerId.ToString() ?? "0";
            txtName.Text = c?.CustomerName ?? "";
            txtPhone.Text = c?.CustomerPhone ?? "";
            txtEmail.Text = c?.CustomerEmail ?? "";
            txtAddress.Text = c?.CustomerAddress ?? "";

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

            var c = new Customer
            {
                CustomerId = int.Parse(txtId.Text),
                CustomerName = txtName.Text,
                CustomerPhone = txtPhone.Text,
                CustomerEmail = txtEmail.Text,
                CustomerAddress = txtAddress.Text
            };

            try
            {
                if (isEditMode) await _repo.UpdateAsync(c);
                else await _repo.AddAsync(c);

                sidePanel.Visible = false;
                await LoadDataAsync(txtSearch.Text);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error"); }
        }
    }
}

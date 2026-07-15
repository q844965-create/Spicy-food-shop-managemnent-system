using nawab_sweets.Model_classes;
using nawab_sweets.Repositories;
using nawab_sweets.Services;
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;

namespace nawab_sweets.Forms.UserControls
{
    public class ExpensesCrudControl : UserControl
    {
        private readonly ExpenseRepository _repo = new ExpenseRepository();
        
        private DataGridView grid;
        private Panel sidePanel;
        private TextBox txtSearch;
        
        // Editor Fields
        private TextBox txtId, txtDesc, txtCategory;
        private NumericUpDown nudAmount;
        private DateTimePicker dtDate;
        private Label lblTitle;
        private bool isEditMode = false;

        public ExpensesCrudControl()
        {
            BackColor = Color.FromArgb(248, 248, 250);
            BuildUI();
            _ = LoadDataAsync();
        }

        private void BuildUI()
        {
            var header = new Label { Text = "Expenses Management", Font = new Font("Segoe UI", 20F, FontStyle.Regular),
                ForeColor = Color.FromArgb(40,40,40), Location = new Point(20, 15), Size = new Size(400, 40), BackColor = Color.Transparent };
            Controls.Add(header);

            var btnAdd = new Button { Text = "+ Add Expense", Location = new Point(20, 70), Size = new Size(130, 35),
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
                new DataGridViewTextBoxColumn { HeaderText = "ID", DataPropertyName = "ExpenseId", Width = 50 },
                new DataGridViewTextBoxColumn { HeaderText = "Date", DataPropertyName = "ExpenseDate" },
                new DataGridViewTextBoxColumn { HeaderText = "Category", DataPropertyName = "ExpenseCategory" },
                new DataGridViewTextBoxColumn { HeaderText = "Description", DataPropertyName = "ExpenseDescription" },
                new DataGridViewTextBoxColumn { HeaderText = "Amount", DataPropertyName = "ExpenseAmount" },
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

            lblTitle = new Label { Text = "Add Expense", Font = new Font("Segoe UI", 14F, FontStyle.Bold), Location = new Point(20, 20), Size = new Size(200, 30) };
            sidePanel.Controls.Add(lblTitle);

            int y = 70;
            
            txtId = new TextBox { Visible = false };
            sidePanel.Controls.Add(txtId);

            nudAmount = AddNumericField("Amount:", y, out y, 999999, 2);
            txtCategory = AddField("Category:", y, out y);
            txtDesc = AddField("Description:", y, out y);
            dtDate = AddDateField("Date:", y, out y);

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

        private DateTimePicker AddDateField(string label, int startY, out int nextY)
        {
            var lbl = new Label { Text = label, Location = new Point(20, startY), AutoSize = true, Font = new Font("Segoe UI", 9F) };
            var dt = new DateTimePicker { Location = new Point(20, startY + 20), Size = new Size(250, 25), Font = new Font("Segoe UI", 10F), Format = DateTimePickerFormat.Short };
            sidePanel.Controls.Add(lbl);
            sidePanel.Controls.Add(dt);
            nextY = startY + 55;
            return dt;
        }

        private async System.Threading.Tasks.Task LoadDataAsync(string search = "")
        {
            try
            {
                var all = await _repo.GetAllAsync();
                if (!string.IsNullOrWhiteSpace(search))
                {
                    search = search.ToLower();
                    all = all.Where(e => (e.ExpenseCategory != null && e.ExpenseCategory.ToLower().Contains(search)) || 
                                         (e.ExpenseDescription != null && e.ExpenseDescription.ToLower().Contains(search))).ToList();
                }
                if (InvokeRequired) Invoke(new Action(() => grid.DataSource = all));
                else grid.DataSource = all;
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); }
        }

        private async void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var expense = (Expenses)grid.Rows[e.RowIndex].DataBoundItem;

            if (grid.Columns[e.ColumnIndex].HeaderText == "Edit")
            {
                OpenEditor(expense);
            }
            else if (grid.Columns[e.ColumnIndex].HeaderText == "Delete")
            {
                if (MessageBox.Show($"Delete expense '{expense.ExpenseDescription}'?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    await _repo.DeleteAsync(expense.ExpenseId);
                    await ActivityLogService.Instance.LogAsync("EXPENSE_DELETED",
                        $"Expense '{expense.ExpenseDescription}' (Rs.{expense.ExpenseAmount:N2}) deleted.",
                        "Expense", expense.ExpenseId);
                    await LoadDataAsync(txtSearch.Text);
                }
            }
        }

        private void OpenEditor(Expenses e)
        {
            isEditMode = e != null;
            lblTitle.Text = isEditMode ? "Edit Expense" : "Add Expense";
            
            txtId.Text = e?.ExpenseId.ToString() ?? "0";
            nudAmount.Value = e?.ExpenseAmount ?? 0;
            txtCategory.Text = e?.ExpenseCategory ?? "";
            txtDesc.Text = e?.ExpenseDescription ?? "";
            dtDate.Value = e?.ExpenseDate ?? DateTime.Today;

            sidePanel.Visible = true;
        }

        private async void BtnSave_Click(object sender, EventArgs e)
        {
            if (nudAmount.Value <= 0) { MessageBox.Show("Amount must be greater than 0."); return; }

            var exp = new Expenses
            {
                ExpenseId = int.Parse(txtId.Text),
                ExpenseAmount = nudAmount.Value,
                ExpenseCategory = txtCategory.Text,
                ExpenseDescription = txtDesc.Text,
                ExpenseDate = dtDate.Value
            };

            try
            {
                if (isEditMode)
                {
                    await _repo.UpdateAsync(exp);
                    await ActivityLogService.Instance.LogAsync("EXPENSE_UPDATED",
                        $"Expense '{exp.ExpenseDescription}' (ID:{exp.ExpenseId}) updated to Rs.{exp.ExpenseAmount:N2}.",
                        "Expense", exp.ExpenseId);
                }
                else
                {
                    await _repo.AddAsync(exp);
                    await ActivityLogService.Instance.LogAsync("EXPENSE_ADDED",
                        $"New expense '{exp.ExpenseDescription}' (Rs.{exp.ExpenseAmount:N2}) added under '{exp.ExpenseCategory}'.",
                        "Expense");
                }

                sidePanel.Visible = false;
                await LoadDataAsync(txtSearch.Text);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error"); }
        }
    }
}

using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace nawab_sweets.Forms.UserControls
{
    public partial class EntityCrudControl : UserControl
    {
        private string _entityName;

        public EntityCrudControl(string entityName)
        {
            InitializeComponent();
            _entityName = entityName;
            lblEditorTitle.Text = "Add / Edit " + _entityName;
            
            LoadDummyData();
        }

        private void LoadDummyData()
        {
            // Create a breathtaking looking grid with dummy data to prove UI
            DataTable dt = new DataTable();
            dt.Columns.Add("ID");
            dt.Columns.Add("Name");
            dt.Columns.Add("Status");
            dt.Columns.Add("Date Modified");

            dt.Rows.Add("1", "Sample " + _entityName + " A", "Active", DateTime.Now.ToShortDateString());
            dt.Rows.Add("2", "Sample " + _entityName + " B", "Pending", DateTime.Now.ToShortDateString());
            dt.Rows.Add("3", "Sample " + _entityName + " C", "Inactive", DateTime.Now.ToShortDateString());
            dt.Rows.Add("4", "Sample " + _entityName + " D", "Active", DateTime.Now.ToShortDateString());
            dt.Rows.Add("5", "Sample " + _entityName + " E", "Active", DateTime.Now.ToShortDateString());

            gridData.DataSource = dt;
            gridData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            if (txtSearch.Text == "Search...")
            {
                txtSearch.Text = "";
                txtSearch.ForeColor = Color.Black;
            }
        }

        private void txtSearch_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                txtSearch.Text = "Search...";
                txtSearch.ForeColor = Color.Gray;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            txtMockField1.Text = "";
            txtMockField2.Text = "";
            sideEditorPanel.Visible = true;
        }

        private void gridData_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtMockField1.Text = gridData.Rows[e.RowIndex].Cells[1].Value.ToString();
                txtMockField2.Text = gridData.Rows[e.RowIndex].Cells[2].Value.ToString();
                sideEditorPanel.Visible = true;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            sideEditorPanel.Visible = false;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Implement save logic here mapping to repositories
            MessageBox.Show("Saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            sideEditorPanel.Visible = false;
        }
    }
}

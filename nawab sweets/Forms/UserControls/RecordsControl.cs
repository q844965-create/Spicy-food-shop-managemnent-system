using System.Data;
using System.Windows.Forms;

namespace nawab_sweets.Forms.UserControls
{
    public partial class RecordsControl : UserControl
    {
        public RecordsControl()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Rank");
            dt.Columns.Add("Item Name");
            dt.Columns.Add("Category");
            dt.Columns.Add("Quantity Sold");
            dt.Columns.Add("Revenue Generated");

            dt.Rows.Add("1", "Chicken Tikka Burger", "Fast Food", "145", "$870.00");
            dt.Rows.Add("2", "Zinger Wrap", "Fast Food", "120", "$600.00");
            dt.Rows.Add("3", "Pepperoni Pizza (L)", "Pizza", "90", "$1,080.00");
            dt.Rows.Add("4", "Loaded Fries", "Sides", "210", "$840.00");
            dt.Rows.Add("5", "Gulab Jamun (1kg)", "Sweets", "85", "$510.00");

            gridTopItems.DataSource = dt;
            gridTopItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
    }
}

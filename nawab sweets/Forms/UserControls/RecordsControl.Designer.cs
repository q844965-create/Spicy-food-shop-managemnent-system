namespace nawab_sweets.Forms.UserControls
{
    partial class RecordsControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private System.Windows.Forms.Label lblHeader;
        
        private nawab_sweets.Forms.CustomCardPanel cardTodaySales;
        private nawab_sweets.Forms.CustomCardPanel cardMonthSales;
        private nawab_sweets.Forms.CustomCardPanel cardTodayProfit;
        private nawab_sweets.Forms.CustomCardPanel cardMonthProfit;
        
        private System.Windows.Forms.Label lblTopItems;
        private System.Windows.Forms.DataGridView gridTopItems;

        private void InitializeComponent()
        {
            this.lblHeader = new System.Windows.Forms.Label();
            
            this.cardTodaySales = new nawab_sweets.Forms.CustomCardPanel();
            this.cardMonthSales = new nawab_sweets.Forms.CustomCardPanel();
            this.cardTodayProfit = new nawab_sweets.Forms.CustomCardPanel();
            this.cardMonthProfit = new nawab_sweets.Forms.CustomCardPanel();

            this.lblTopItems = new System.Windows.Forms.Label();
            this.gridTopItems = new System.Windows.Forms.DataGridView();

            ((System.ComponentModel.ISupportInitialize)(this.gridTopItems)).BeginInit();
            this.SuspendLayout();

            // lblHeader
            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(45)))));
            this.lblHeader.Location = new System.Drawing.Point(30, 20);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(260, 30);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "Financial Overview";

            // Cards
            this.cardTodaySales.CardTitle = "Today\'s Sales: $1,250";
            this.cardTodaySales.CardIcon = "🛒";
            this.cardTodaySales.Location = new System.Drawing.Point(35, 70);
            this.cardTodaySales.Size = new System.Drawing.Size(200, 130);

            this.cardMonthSales.CardTitle = "Month Sales: $34,200";
            this.cardMonthSales.CardIcon = "📅";
            this.cardMonthSales.Location = new System.Drawing.Point(260, 70);
            this.cardMonthSales.Size = new System.Drawing.Size(200, 130);

            this.cardTodayProfit.CardTitle = "Today\'s Profit: $450";
            this.cardTodayProfit.CardIcon = "📈";
            this.cardTodayProfit.Location = new System.Drawing.Point(485, 70);
            this.cardTodayProfit.Size = new System.Drawing.Size(200, 130);

            this.cardMonthProfit.CardTitle = "Month Profit: $12,400";
            this.cardMonthProfit.CardIcon = "💰";
            this.cardMonthProfit.Location = new System.Drawing.Point(710, 70);
            this.cardMonthProfit.Size = new System.Drawing.Size(200, 130);

            // lblTopItems
            this.lblTopItems.AutoSize = true;
            this.lblTopItems.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTopItems.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(45)))));
            this.lblTopItems.Location = new System.Drawing.Point(30, 230);
            this.lblTopItems.Name = "lblTopItems";
            this.lblTopItems.Size = new System.Drawing.Size(169, 25);
            this.lblTopItems.Text = "Top Selling Items";

            // gridTopItems
            this.gridTopItems.AllowUserToAddRows = false;
            this.gridTopItems.AllowUserToDeleteRows = false;
            this.gridTopItems.BackgroundColor = System.Drawing.Color.White;
            this.gridTopItems.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridTopItems.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.gridTopItems.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.gridTopItems.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(112)))), ((int)(((byte)(33)))));
            this.gridTopItems.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.gridTopItems.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.gridTopItems.ColumnHeadersHeight = 40;
            this.gridTopItems.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(112)))), ((int)(((byte)(33)))));
            this.gridTopItems.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.gridTopItems.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.gridTopItems.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.gridTopItems.EnableHeadersVisualStyles = false;
            this.gridTopItems.Location = new System.Drawing.Point(35, 270);
            this.gridTopItems.Name = "gridTopItems";
            this.gridTopItems.ReadOnly = true;
            this.gridTopItems.RowHeadersVisible = false;
            this.gridTopItems.RowTemplate.Height = 35;
            this.gridTopItems.Size = new System.Drawing.Size(875, 280);
            this.gridTopItems.TabIndex = 2;

            // 
            // RecordsControl
            // 
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.gridTopItems);
            this.Controls.Add(this.lblTopItems);
            this.Controls.Add(this.cardMonthProfit);
            this.Controls.Add(this.cardTodayProfit);
            this.Controls.Add(this.cardMonthSales);
            this.Controls.Add(this.cardTodaySales);
            this.Controls.Add(this.lblHeader);
            this.Name = "RecordsControl";
            this.Size = new System.Drawing.Size(950, 600);
            
            ((System.ComponentModel.ISupportInitialize)(this.gridTopItems)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

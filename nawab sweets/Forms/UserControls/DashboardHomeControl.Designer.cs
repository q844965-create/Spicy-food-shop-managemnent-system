namespace nawab_sweets.Forms.UserControls
{
    partial class DashboardHomeControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private nawab_sweets.Forms.CustomCardPanel cardTotalOrders;
        private nawab_sweets.Forms.CustomCardPanel cardTotalSales;
        private nawab_sweets.Forms.CustomCardPanel cardPendingOrders;
        private nawab_sweets.Forms.CustomCardPanel cardDeliveredOrders;
        private nawab_sweets.Forms.CustomCardPanel cardRejectedOrders;

        private void InitializeComponent()
        {
            this.cardTotalOrders = new nawab_sweets.Forms.CustomCardPanel();
            this.cardTotalSales = new nawab_sweets.Forms.CustomCardPanel();
            this.cardPendingOrders = new nawab_sweets.Forms.CustomCardPanel();
            this.cardDeliveredOrders = new nawab_sweets.Forms.CustomCardPanel();
            this.cardRejectedOrders = new nawab_sweets.Forms.CustomCardPanel();

            this.SuspendLayout();

            this.cardTotalOrders.CardTitle = "Total Orders";
            this.cardTotalOrders.CardIcon = "🍔";
            this.cardTotalOrders.Location = new System.Drawing.Point(50, 50);
            this.cardTotalOrders.Size = new System.Drawing.Size(240, 140);
            
            this.cardTotalSales.CardTitle = "Total Sales";
            this.cardTotalSales.CardIcon = "💵";
            this.cardTotalSales.Location = new System.Drawing.Point(320, 50);
            this.cardTotalSales.Size = new System.Drawing.Size(240, 140);
            
            this.cardPendingOrders.CardTitle = "Pending Orders";
            this.cardPendingOrders.CardIcon = "⏳";
            this.cardPendingOrders.Location = new System.Drawing.Point(590, 50);
            this.cardPendingOrders.Size = new System.Drawing.Size(240, 140);
            
            this.cardDeliveredOrders.CardTitle = "Delivered Orders";
            this.cardDeliveredOrders.CardIcon = "🚚";
            this.cardDeliveredOrders.Location = new System.Drawing.Point(180, 230);
            this.cardDeliveredOrders.Size = new System.Drawing.Size(240, 140);
            
            this.cardRejectedOrders.CardTitle = "Rejected Orders";
            this.cardRejectedOrders.CardIcon = "❗";
            this.cardRejectedOrders.Location = new System.Drawing.Point(450, 230);
            this.cardRejectedOrders.Size = new System.Drawing.Size(240, 140);

            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.cardTotalOrders);
            this.Controls.Add(this.cardTotalSales);
            this.Controls.Add(this.cardPendingOrders);
            this.Controls.Add(this.cardDeliveredOrders);
            this.Controls.Add(this.cardRejectedOrders);
            this.Name = "DashboardHomeControl";
            this.Size = new System.Drawing.Size(950, 600);
            this.ResumeLayout(false);
        }
    }
}

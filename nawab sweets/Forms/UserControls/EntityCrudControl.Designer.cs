namespace nawab_sweets.Forms.UserControls
{
    partial class EntityCrudControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private System.Windows.Forms.Panel topBar;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblSearchIcon;
        private System.Windows.Forms.Button btnAdd;
        
        private System.Windows.Forms.DataGridView gridData;
        
        private System.Windows.Forms.Panel sideEditorPanel;
        private System.Windows.Forms.Label lblEditorTitle;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblMockField1;
        private System.Windows.Forms.TextBox txtMockField1;
        private System.Windows.Forms.Label lblMockField2;
        private System.Windows.Forms.TextBox txtMockField2;

        private void InitializeComponent()
        {
            this.topBar = new System.Windows.Forms.Panel();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblSearchIcon = new System.Windows.Forms.Label();
            this.btnAdd = new System.Windows.Forms.Button();
            
            this.gridData = new System.Windows.Forms.DataGridView();
            
            this.sideEditorPanel = new System.Windows.Forms.Panel();
            this.lblEditorTitle = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblMockField1 = new System.Windows.Forms.Label();
            this.txtMockField1 = new System.Windows.Forms.TextBox();
            this.lblMockField2 = new System.Windows.Forms.Label();
            this.txtMockField2 = new System.Windows.Forms.TextBox();

            this.topBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridData)).BeginInit();
            this.sideEditorPanel.SuspendLayout();
            this.SuspendLayout();

            // 
            // topBar
            // 
            this.topBar.BackColor = System.Drawing.Color.White;
            this.topBar.Controls.Add(this.lblSearchIcon);
            this.topBar.Controls.Add(this.txtSearch);
            this.topBar.Controls.Add(this.btnAdd);
            this.topBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.topBar.Location = new System.Drawing.Point(0, 0);
            this.topBar.Name = "topBar";
            this.topBar.Size = new System.Drawing.Size(950, 70);
            this.topBar.TabIndex = 0;
            
            // lblSearchIcon
            // 
            this.lblSearchIcon.AutoSize = true;
            this.lblSearchIcon.Font = new System.Drawing.Font("Segoe UI Symbol", 14F);
            this.lblSearchIcon.ForeColor = System.Drawing.Color.Gray;
            this.lblSearchIcon.Location = new System.Drawing.Point(20, 22);
            this.lblSearchIcon.Name = "lblSearchIcon";
            this.lblSearchIcon.Size = new System.Drawing.Size(32, 25);
            this.lblSearchIcon.Text = "🔍";

            // txtSearch
            // 
            this.txtSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(245)))));
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtSearch.Location = new System.Drawing.Point(60, 25);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(300, 22);
            this.txtSearch.TabIndex = 1;
            this.txtSearch.Text = "Search...";
            this.txtSearch.ForeColor = System.Drawing.Color.Gray;
            this.txtSearch.Enter += new System.EventHandler(this.txtSearch_Enter);
            this.txtSearch.Leave += new System.EventHandler(this.txtSearch_Leave);

            // btnAdd
            // 
            this.btnAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(112)))), ((int)(((byte)(33)))));
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(800, 15);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(120, 40);
            this.btnAdd.TabIndex = 2;
            this.btnAdd.Text = "+ Add New";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            // 
            // gridData
            // 
            this.gridData.AllowUserToAddRows = false;
            this.gridData.AllowUserToDeleteRows = false;
            this.gridData.AllowUserToResizeRows = false;
            this.gridData.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.gridData.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridData.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.gridData.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.gridData.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(30)))), ((int)(((byte)(35)))));
            this.gridData.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.gridData.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.gridData.ColumnHeadersHeight = 50;
            this.gridData.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(112)))), ((int)(((byte)(33)))));
            this.gridData.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            this.gridData.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.gridData.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.gridData.DefaultCellStyle.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.gridData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridData.EnableHeadersVisualStyles = false;
            this.gridData.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(235)))));
            this.gridData.Location = new System.Drawing.Point(0, 70);
            this.gridData.Name = "gridData";
            this.gridData.ReadOnly = true;
            this.gridData.RowHeadersVisible = false;
            this.gridData.RowTemplate.Height = 45;
            this.gridData.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridData.Size = new System.Drawing.Size(650, 530);
            this.gridData.TabIndex = 1;
            this.gridData.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridData_CellDoubleClick);

            // 
            // sideEditorPanel
            // 
            this.sideEditorPanel.BackColor = System.Drawing.Color.White;
            this.sideEditorPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.sideEditorPanel.Controls.Add(this.btnCancel);
            this.sideEditorPanel.Controls.Add(this.btnSave);
            this.sideEditorPanel.Controls.Add(this.txtMockField2);
            this.sideEditorPanel.Controls.Add(this.lblMockField2);
            this.sideEditorPanel.Controls.Add(this.txtMockField1);
            this.sideEditorPanel.Controls.Add(this.lblMockField1);
            this.sideEditorPanel.Controls.Add(this.lblEditorTitle);
            this.sideEditorPanel.Dock = System.Windows.Forms.DockStyle.Right;
            this.sideEditorPanel.Location = new System.Drawing.Point(650, 70);
            this.sideEditorPanel.Name = "sideEditorPanel";
            this.sideEditorPanel.Size = new System.Drawing.Size(300, 530);
            this.sideEditorPanel.TabIndex = 2;
            this.sideEditorPanel.Visible = false;

            // lblEditorTitle
            // 
            this.lblEditorTitle.AutoSize = true;
            this.lblEditorTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblEditorTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.lblEditorTitle.Location = new System.Drawing.Point(20, 20);
            this.lblEditorTitle.Name = "lblEditorTitle";
            this.lblEditorTitle.Size = new System.Drawing.Size(130, 30);
            this.lblEditorTitle.Text = "Add / Edit";

            // lblMockField1
            // 
            this.lblMockField1.AutoSize = true;
            this.lblMockField1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblMockField1.Location = new System.Drawing.Point(20, 80);
            this.lblMockField1.Text = "Name / Detail";

            // txtMockField1
            // 
            this.txtMockField1.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtMockField1.Location = new System.Drawing.Point(20, 105);
            this.txtMockField1.Size = new System.Drawing.Size(250, 29);

            // lblMockField2
            // 
            this.lblMockField2.AutoSize = true;
            this.lblMockField2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblMockField2.Location = new System.Drawing.Point(20, 150);
            this.lblMockField2.Text = "Value / Info";

            // txtMockField2
            // 
            this.txtMockField2.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtMockField2.Location = new System.Drawing.Point(20, 175);
            this.txtMockField2.Size = new System.Drawing.Size(250, 29);

            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(112)))), ((int)(((byte)(33)))));
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(20, 240);
            this.btnSave.Size = new System.Drawing.Size(120, 40);
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.Silver;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(150, 240);
            this.btnCancel.Size = new System.Drawing.Size(120, 40);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // 
            // EntityCrudControl
            // 
            this.Controls.Add(this.gridData);
            this.Controls.Add(this.sideEditorPanel);
            this.Controls.Add(this.topBar);
            this.Name = "EntityCrudControl";
            this.Size = new System.Drawing.Size(950, 600);
            
            this.topBar.ResumeLayout(false);
            this.topBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridData)).EndInit();
            this.sideEditorPanel.ResumeLayout(false);
            this.sideEditorPanel.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}

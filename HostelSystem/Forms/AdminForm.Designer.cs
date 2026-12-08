namespace HostelSystem
{
    partial class AdminForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.dgvStudents = new System.Windows.Forms.DataGridView();
            this.colRoll = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMerit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRoom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBill = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearchRoll = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.lblSearchResult = new System.Windows.Forms.Label();
            this.btnChallan = new System.Windows.Forms.Button();
            this.btnMeritList = new System.Windows.Forms.Button();
            this.lblRemove = new System.Windows.Forms.Label();
            this.txtRemoveRoll = new System.Windows.Forms.TextBox();
            this.btnRemove = new System.Windows.Forms.Button();
            this.lblRemoveResult = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).BeginInit();
            this.SuspendLayout();
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(12, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(190, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "ADMIN DASHBOARD";
            this.dgvStudents.AllowUserToAddRows = false;
            this.dgvStudents.AutoGenerateColumns = false;
            this.dgvStudents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStudents.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colRoll,
            this.colName,
            this.colSem,
            this.colMerit,
            this.colRoom,
            this.colBill});
            this.dgvStudents.Location = new System.Drawing.Point(12, 45);
            this.dgvStudents.MultiSelect = false;
            this.dgvStudents.Name = "dgvStudents";
            this.dgvStudents.ReadOnly = true;
            this.dgvStudents.RowHeadersVisible = false;
            this.dgvStudents.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStudents.Size = new System.Drawing.Size(776, 220);
            this.dgvStudents.TabIndex = 1;
            this.colRoll.DataPropertyName = "roll";
            this.colRoll.HeaderText = "Roll";
            this.colRoll.Name = "colRoll";
            this.colRoll.ReadOnly = true;
            this.colRoll.Width = 70;
            this.colName.DataPropertyName = "name";
            this.colName.HeaderText = "Name";
            this.colName.Name = "colName";
            this.colName.ReadOnly = true;
            this.colName.Width = 150;
            this.colSem.DataPropertyName = "sem";
            this.colSem.HeaderText = "Sem";
            this.colSem.Name = "colSem";
            this.colSem.ReadOnly = true;
            this.colSem.Width = 60;
            this.colMerit.DataPropertyName = "merit";
            this.colMerit.HeaderText = "Merit %";
            this.colMerit.Name = "colMerit";
            this.colMerit.ReadOnly = true;
            this.colMerit.Width = 80;
            this.colRoom.DataPropertyName = "room";
            this.colRoom.HeaderText = "Room";
            this.colRoom.Name = "colRoom";
            this.colRoom.ReadOnly = true;
            this.colRoom.Width = 140;
            this.colBill.DataPropertyName = "bill";
            this.colBill.HeaderText = "Total Bill";
            this.colBill.Name = "colBill";
            this.colBill.ReadOnly = true;
            this.colBill.Width = 100;
            this.btnRefresh.Location = new System.Drawing.Point(12, 275);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(100, 30);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(12, 325);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(34, 15);
            this.lblSearch.TabIndex = 3;
            this.lblSearch.Text = "Roll:";
            this.txtSearchRoll.Location = new System.Drawing.Point(52, 322);
            this.txtSearchRoll.Name = "txtSearchRoll";
            this.txtSearchRoll.Size = new System.Drawing.Size(100, 23);
            this.txtSearchRoll.TabIndex = 4;
            this.btnSearch.Location = new System.Drawing.Point(162, 320);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(80, 28);
            this.btnSearch.TabIndex = 5;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            this.lblSearchResult.AutoSize = true;
            this.lblSearchResult.Location = new System.Drawing.Point(252, 325);
            this.lblSearchResult.Name = "lblSearchResult";
            this.lblSearchResult.Size = new System.Drawing.Size(0, 15);
            this.lblSearchResult.TabIndex = 6;
            this.btnChallan.Location = new System.Drawing.Point(12, 355);
            this.btnChallan.Name = "btnChallan";
            this.btnChallan.Size = new System.Drawing.Size(130, 30);
            this.btnChallan.TabIndex = 7;
            this.btnChallan.Text = "Fee Challan";
            this.btnChallan.UseVisualStyleBackColor = true;
            this.btnChallan.Click += new System.EventHandler(this.btnChallan_Click);
            this.btnMeritList.Location = new System.Drawing.Point(152, 355);
            this.btnMeritList.Name = "btnMeritList";
            this.btnMeritList.Size = new System.Drawing.Size(160, 30);
            this.btnMeritList.TabIndex = 8;
            this.btnMeritList.Text = "Generate Merit List";
            this.btnMeritList.UseVisualStyleBackColor = true;
            this.btnMeritList.Click += new System.EventHandler(this.btnMeritList_Click);
            this.lblRemove.AutoSize = true;
            this.lblRemove.Location = new System.Drawing.Point(12, 400);
            this.lblRemove.Name = "lblRemove";
            this.lblRemove.Size = new System.Drawing.Size(82, 15);
            this.lblRemove.TabIndex = 9;
            this.lblRemove.Text = "Remove roll:";
            this.txtRemoveRoll.Location = new System.Drawing.Point(100, 397);
            this.txtRemoveRoll.Name = "txtRemoveRoll";
            this.txtRemoveRoll.Size = new System.Drawing.Size(100, 23);
            this.txtRemoveRoll.TabIndex = 10;
            this.btnRemove.Location = new System.Drawing.Point(210, 395);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(90, 28);
            this.btnRemove.TabIndex = 11;
            this.btnRemove.Text = "Remove";
            this.btnRemove.UseVisualStyleBackColor = true;
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            this.lblRemoveResult.AutoSize = true;
            this.lblRemoveResult.Location = new System.Drawing.Point(310, 400);
            this.lblRemoveResult.Name = "lblRemoveResult";
            this.lblRemoveResult.Size = new System.Drawing.Size(0, 15);
            this.lblRemoveResult.TabIndex = 12;
            this.btnLogout.Location = new System.Drawing.Point(688, 435);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(100, 30);
            this.btnLogout.TabIndex = 13;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 485);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.lblRemoveResult);
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.txtRemoveRoll);
            this.Controls.Add(this.lblRemove);
            this.Controls.Add(this.btnMeritList);
            this.Controls.Add(this.btnChallan);
            this.Controls.Add(this.lblSearchResult);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.txtSearchRoll);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.dgvStudents);
            this.Controls.Add(this.lblTitle);
            this.Name = "AdminForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Admin Dashboard";
            this.Load += new System.EventHandler(this.AdminForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudents)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridView dgvStudents;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRoll;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSem;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMerit;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRoom;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBill;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearchRoll;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label lblSearchResult;
        private System.Windows.Forms.Button btnChallan;
        private System.Windows.Forms.Button btnMeritList;
        private System.Windows.Forms.Label lblRemove;
        private System.Windows.Forms.TextBox txtRemoveRoll;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Label lblRemoveResult;
        private System.Windows.Forms.Button btnLogout;
    }
}

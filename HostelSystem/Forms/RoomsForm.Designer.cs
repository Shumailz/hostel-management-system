namespace HostelSystem
{
    partial class RoomsForm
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
            this.dgvRooms = new System.Windows.Forms.DataGridView();
            this.colRoomType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCapacity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRoomPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblExec = new System.Windows.Forms.Label();
            this.lblStd = new System.Windows.Forms.Label();
            this.lblShared = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRooms)).BeginInit();
            this.SuspendLayout();
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(12, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(80, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "ROOMS";
            this.dgvRooms.AllowUserToAddRows = false;
            this.dgvRooms.AutoGenerateColumns = false;
            this.dgvRooms.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRooms.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colRoomType,
            this.colCapacity,
            this.colRoomPrice});
            this.dgvRooms.Location = new System.Drawing.Point(12, 45);
            this.dgvRooms.MultiSelect = false;
            this.dgvRooms.Name = "dgvRooms";
            this.dgvRooms.ReadOnly = true;
            this.dgvRooms.RowHeadersVisible = false;
            this.dgvRooms.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRooms.Size = new System.Drawing.Size(420, 130);
            this.dgvRooms.TabIndex = 1;
            this.colRoomType.DataPropertyName = "RoomType";
            this.colRoomType.HeaderText = "Room Type";
            this.colRoomType.Name = "colRoomType";
            this.colRoomType.ReadOnly = true;
            this.colRoomType.Width = 160;
            this.colCapacity.DataPropertyName = "Capacity";
            this.colCapacity.HeaderText = "Capacity";
            this.colCapacity.Name = "colCapacity";
            this.colCapacity.ReadOnly = true;
            this.colCapacity.Width = 100;
            this.colRoomPrice.DataPropertyName = "RoomPrice";
            this.colRoomPrice.HeaderText = "Price (Rs)";
            this.colRoomPrice.Name = "colRoomPrice";
            this.colRoomPrice.ReadOnly = true;
            this.colRoomPrice.Width = 100;
            this.lblExec.AutoSize = true;
            this.lblExec.Location = new System.Drawing.Point(12, 190);
            this.lblExec.Name = "lblExec";
            this.lblExec.Size = new System.Drawing.Size(0, 15);
            this.lblExec.TabIndex = 2;
            this.lblStd.AutoSize = true;
            this.lblStd.Location = new System.Drawing.Point(12, 215);
            this.lblStd.Name = "lblStd";
            this.lblStd.Size = new System.Drawing.Size(0, 15);
            this.lblStd.TabIndex = 3;
            this.lblShared.AutoSize = true;
            this.lblShared.Location = new System.Drawing.Point(12, 240);
            this.lblShared.Name = "lblShared";
            this.lblShared.Size = new System.Drawing.Size(0, 15);
            this.lblShared.TabIndex = 4;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(444, 280);
            this.Controls.Add(this.lblShared);
            this.Controls.Add(this.lblStd);
            this.Controls.Add(this.lblExec);
            this.Controls.Add(this.dgvRooms);
            this.Controls.Add(this.lblTitle);
            this.Name = "RoomsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Rooms";
            this.Load += new System.EventHandler(this.RoomsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRooms)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridView dgvRooms;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRoomType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCapacity;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRoomPrice;
        private System.Windows.Forms.Label lblExec;
        private System.Windows.Forms.Label lblStd;
        private System.Windows.Forms.Label lblShared;
    }
}

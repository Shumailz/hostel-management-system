namespace HostelSystem
{
    partial class BillForm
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
            this.lblRoll = new System.Windows.Forms.Label();
            this.txtRoll = new System.Windows.Forms.TextBox();
            this.btnLoad = new System.Windows.Forms.Button();
            this.lblName = new System.Windows.Forms.Label();
            this.lblRollNo = new System.Windows.Forms.Label();
            this.lblSem = new System.Windows.Forms.Label();
            this.lblMerit = new System.Windows.Forms.Label();
            this.lblRoom = new System.Windows.Forms.Label();
            this.lblRoomCost = new System.Windows.Forms.Label();
            this.lblMessCost = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.SuspendLayout();
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(12, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(230, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "UET HOSTEL FEE CHALLAN";
            this.lblRoll.AutoSize = true;
            this.lblRoll.Location = new System.Drawing.Point(12, 55);
            this.lblRoll.Name = "lblRoll";
            this.lblRoll.Size = new System.Drawing.Size(34, 15);
            this.lblRoll.TabIndex = 1;
            this.lblRoll.Text = "Roll:";
            this.txtRoll.Location = new System.Drawing.Point(52, 52);
            this.txtRoll.Name = "txtRoll";
            this.txtRoll.Size = new System.Drawing.Size(120, 23);
            this.txtRoll.TabIndex = 2;
            this.btnLoad.Location = new System.Drawing.Point(182, 50);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(80, 28);
            this.btnLoad.TabIndex = 3;
            this.btnLoad.Text = "Load";
            this.btnLoad.UseVisualStyleBackColor = true;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(12, 100);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(0, 15);
            this.lblName.TabIndex = 4;
            this.lblRollNo.AutoSize = true;
            this.lblRollNo.Location = new System.Drawing.Point(12, 125);
            this.lblRollNo.Name = "lblRollNo";
            this.lblRollNo.Size = new System.Drawing.Size(0, 15);
            this.lblRollNo.TabIndex = 5;
            this.lblSem.AutoSize = true;
            this.lblSem.Location = new System.Drawing.Point(12, 150);
            this.lblSem.Name = "lblSem";
            this.lblSem.Size = new System.Drawing.Size(0, 15);
            this.lblSem.TabIndex = 6;
            this.lblMerit.AutoSize = true;
            this.lblMerit.Location = new System.Drawing.Point(12, 175);
            this.lblMerit.Name = "lblMerit";
            this.lblMerit.Size = new System.Drawing.Size(0, 15);
            this.lblMerit.TabIndex = 7;
            this.lblRoom.AutoSize = true;
            this.lblRoom.Location = new System.Drawing.Point(12, 200);
            this.lblRoom.Name = "lblRoom";
            this.lblRoom.Size = new System.Drawing.Size(0, 15);
            this.lblRoom.TabIndex = 8;
            this.lblRoomCost.AutoSize = true;
            this.lblRoomCost.Location = new System.Drawing.Point(12, 230);
            this.lblRoomCost.Name = "lblRoomCost";
            this.lblRoomCost.Size = new System.Drawing.Size(0, 15);
            this.lblRoomCost.TabIndex = 9;
            this.lblMessCost.AutoSize = true;
            this.lblMessCost.Location = new System.Drawing.Point(12, 255);
            this.lblMessCost.Name = "lblMessCost";
            this.lblMessCost.Size = new System.Drawing.Size(0, 15);
            this.lblMessCost.TabIndex = 10;
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotal.Location = new System.Drawing.Point(12, 285);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(0, 20);
            this.lblTotal.TabIndex = 11;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(420, 330);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.lblMessCost);
            this.Controls.Add(this.lblRoomCost);
            this.Controls.Add(this.lblRoom);
            this.Controls.Add(this.lblMerit);
            this.Controls.Add(this.lblSem);
            this.Controls.Add(this.lblRollNo);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.txtRoll);
            this.Controls.Add(this.lblRoll);
            this.Controls.Add(this.lblTitle);
            this.Name = "BillForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Fee Challan";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblRoll;
        private System.Windows.Forms.TextBox txtRoll;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblRollNo;
        private System.Windows.Forms.Label lblSem;
        private System.Windows.Forms.Label lblMerit;
        private System.Windows.Forms.Label lblRoom;
        private System.Windows.Forms.Label lblRoomCost;
        private System.Windows.Forms.Label lblMessCost;
        private System.Windows.Forms.Label lblTotal;
    }
}

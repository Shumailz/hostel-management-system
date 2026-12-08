namespace HostelSystem
{
    partial class MainForm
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
            this.lblExecLeft = new System.Windows.Forms.Label();
            this.lblStdLeft = new System.Windows.Forms.Label();
            this.btnAdmin = new System.Windows.Forms.Button();
            this.btnApply = new System.Windows.Forms.Button();
            this.btnStatus = new System.Windows.Forms.Button();
            this.btnStudents = new System.Windows.Forms.Button();
            this.btnRooms = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(12, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(420, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "UET HOSTEL MERIT & ALLOCATION SYSTEM";
            this.lblExecLeft.AutoSize = true;
            this.lblExecLeft.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblExecLeft.Location = new System.Drawing.Point(12, 52);
            this.lblExecLeft.Name = "lblExecLeft";
            this.lblExecLeft.Size = new System.Drawing.Size(150, 20);
            this.lblExecLeft.TabIndex = 1;
            this.lblExecLeft.Text = "Executive rooms left: ";
            this.lblStdLeft.AutoSize = true;
            this.lblStdLeft.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblStdLeft.Location = new System.Drawing.Point(12, 78);
            this.lblStdLeft.Name = "lblStdLeft";
            this.lblStdLeft.Size = new System.Drawing.Size(150, 20);
            this.lblStdLeft.TabIndex = 2;
            this.lblStdLeft.Text = "Standard rooms left: ";
            this.btnAdmin.Location = new System.Drawing.Point(160, 120);
            this.btnAdmin.Name = "btnAdmin";
            this.btnAdmin.Size = new System.Drawing.Size(200, 40);
            this.btnAdmin.TabIndex = 3;
            this.btnAdmin.Text = "Admin Portal";
            this.btnAdmin.UseVisualStyleBackColor = true;
            this.btnAdmin.Click += new System.EventHandler(this.btnAdmin_Click);
            this.btnApply.Location = new System.Drawing.Point(160, 170);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(200, 40);
            this.btnApply.TabIndex = 4;
            this.btnApply.Text = "Student Apply";
            this.btnApply.UseVisualStyleBackColor = true;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            this.btnStatus.Location = new System.Drawing.Point(160, 220);
            this.btnStatus.Name = "btnStatus";
            this.btnStatus.Size = new System.Drawing.Size(200, 40);
            this.btnStatus.TabIndex = 5;
            this.btnStatus.Text = "Check Merit Status";
            this.btnStatus.UseVisualStyleBackColor = true;
            this.btnStatus.Click += new System.EventHandler(this.btnStatus_Click);
            this.btnStudents.Location = new System.Drawing.Point(160, 270);
            this.btnStudents.Name = "btnStudents";
            this.btnStudents.Size = new System.Drawing.Size(200, 40);
            this.btnStudents.TabIndex = 6;
            this.btnStudents.Text = "View Students";
            this.btnStudents.UseVisualStyleBackColor = true;
            this.btnStudents.Click += new System.EventHandler(this.btnStudents_Click);
            this.btnRooms.Location = new System.Drawing.Point(160, 320);
            this.btnRooms.Name = "btnRooms";
            this.btnRooms.Size = new System.Drawing.Size(200, 40);
            this.btnRooms.TabIndex = 7;
            this.btnRooms.Text = "Rooms";
            this.btnRooms.UseVisualStyleBackColor = true;
            this.btnRooms.Click += new System.EventHandler(this.btnRooms_Click);
            this.btnExit.Location = new System.Drawing.Point(160, 370);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(200, 40);
            this.btnExit.TabIndex = 8;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(520, 430);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnRooms);
            this.Controls.Add(this.btnStudents);
            this.Controls.Add(this.btnStatus);
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.btnAdmin);
            this.Controls.Add(this.lblStdLeft);
            this.Controls.Add(this.lblExecLeft);
            this.Controls.Add(this.lblTitle);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "UET Hostel - Dashboard";
            this.Activated += new System.EventHandler(this.MainForm_Activated);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblExecLeft;
        private System.Windows.Forms.Label lblStdLeft;
        private System.Windows.Forms.Button btnAdmin;
        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.Button btnStatus;
        private System.Windows.Forms.Button btnStudents;
        private System.Windows.Forms.Button btnRooms;
        private System.Windows.Forms.Button btnExit;
    }
}

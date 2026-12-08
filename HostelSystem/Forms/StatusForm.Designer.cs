namespace HostelSystem
{
    partial class StatusForm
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
            this.btnCheck = new System.Windows.Forms.Button();
            this.lblHello = new System.Windows.Forms.Label();
            this.lblMerit = new System.Windows.Forms.Label();
            this.lblNote = new System.Windows.Forms.Label();
            this.lblRoom = new System.Windows.Forms.Label();
            this.lblBill = new System.Windows.Forms.Label();
            this.SuspendLayout();
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(12, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(150, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "CHECK STATUS";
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
            this.btnCheck.Location = new System.Drawing.Point(182, 50);
            this.btnCheck.Name = "btnCheck";
            this.btnCheck.Size = new System.Drawing.Size(80, 28);
            this.btnCheck.TabIndex = 3;
            this.btnCheck.Text = "Check";
            this.btnCheck.UseVisualStyleBackColor = true;
            this.btnCheck.Click += new System.EventHandler(this.btnCheck_Click);
            this.lblHello.AutoSize = true;
            this.lblHello.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblHello.Location = new System.Drawing.Point(12, 95);
            this.lblHello.Name = "lblHello";
            this.lblHello.Size = new System.Drawing.Size(0, 20);
            this.lblHello.TabIndex = 4;
            this.lblMerit.AutoSize = true;
            this.lblMerit.Location = new System.Drawing.Point(12, 125);
            this.lblMerit.Name = "lblMerit";
            this.lblMerit.Size = new System.Drawing.Size(0, 15);
            this.lblMerit.TabIndex = 5;
            this.lblNote.AutoSize = true;
            this.lblNote.Location = new System.Drawing.Point(12, 150);
            this.lblNote.Name = "lblNote";
            this.lblNote.Size = new System.Drawing.Size(0, 15);
            this.lblNote.TabIndex = 6;
            this.lblRoom.AutoSize = true;
            this.lblRoom.Location = new System.Drawing.Point(12, 175);
            this.lblRoom.Name = "lblRoom";
            this.lblRoom.Size = new System.Drawing.Size(0, 15);
            this.lblRoom.TabIndex = 7;
            this.lblBill.AutoSize = true;
            this.lblBill.Location = new System.Drawing.Point(12, 200);
            this.lblBill.Name = "lblBill";
            this.lblBill.Size = new System.Drawing.Size(0, 15);
            this.lblBill.TabIndex = 8;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(400, 240);
            this.Controls.Add(this.lblBill);
            this.Controls.Add(this.lblRoom);
            this.Controls.Add(this.lblNote);
            this.Controls.Add(this.lblMerit);
            this.Controls.Add(this.lblHello);
            this.Controls.Add(this.btnCheck);
            this.Controls.Add(this.txtRoll);
            this.Controls.Add(this.lblRoll);
            this.Controls.Add(this.lblTitle);
            this.Name = "StatusForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Check Merit Status";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblRoll;
        private System.Windows.Forms.TextBox txtRoll;
        private System.Windows.Forms.Button btnCheck;
        private System.Windows.Forms.Label lblHello;
        private System.Windows.Forms.Label lblMerit;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.Label lblRoom;
        private System.Windows.Forms.Label lblBill;
    }
}

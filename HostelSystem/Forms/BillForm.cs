using System;
using System.Windows.Forms;
using HostelSystem.MODEL;
using HostelSystem.Service;

namespace HostelSystem
{
    public partial class BillForm : Form
    {
        private AdminService admin;

        public BillForm(AdminService admin)
        {
            InitializeComponent();
            this.admin = admin;
        }

        public void LoadRoll(int roll)
        {
            txtRoll.Text = roll.ToString();
            LoadChallan();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadChallan();
        }

        private void LoadChallan()
        {
            int roll = 0;
            int.TryParse(txtRoll.Text, out roll);
            Student s = admin.searchByRoll(roll);
            if (s == null)
            {
                lblName.Text = "Not found.";
                lblRollNo.Text = "";
                lblSem.Text = "";
                lblMerit.Text = "";
                lblRoom.Text = "";
                lblRoomCost.Text = "";
                lblMessCost.Text = "";
                lblTotal.Text = "";
                return;
            }

            lblName.Text = "Name: " + s.name;
            lblRollNo.Text = "Roll No: " + s.roll;
            lblSem.Text = "Semester: " + s.sem;
            lblMerit.Text = "Merit: " + s.merit + "%";
            lblRoom.Text = "Allocated: " + s.room;
            lblRoomCost.Text = "Room Charges: Rs " + s.roomCost();
            lblMessCost.Text = "Mess Plan: Rs " + s.messCost();
            lblTotal.Text = "TOTAL PAYABLE: Rs " + s.bill;
        }
    }
}

using System;
using System.Windows.Forms;
using HostelSystem.MODEL;
using HostelSystem.Service;

namespace HostelSystem
{
    public partial class StatusForm : Form
    {
        private StudentService stud;

        public StatusForm(StudentService stud)
        {
            InitializeComponent();
            this.stud = stud;
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            int roll = 0;
            int.TryParse(txtRoll.Text, out roll);
            Student s = stud.searchByRoll(roll);
            if (s == null)
            {
                lblHello.Text = "Roll Number not found.";
                lblMerit.Text = "";
                lblNote.Text = "";
                lblRoom.Text = "";
                lblBill.Text = "";
                return;
            }

            lblHello.Text = "Hello, " + s.name + "!";
            lblMerit.Text = "Your Merit is : " + s.merit + "%";

            if (s.pref == 1 && s.room != "Executive Cubicle")
            {
                lblNote.Text = "Note: Executive Cubicle denied. (Low Merit or No Space Left)";
            }
            else if (s.pref == 2 && s.room != "Standard Cubicle")
            {
                lblNote.Text = "Note: Standard Cubicle denied. (Low Merit or No Space Left)";
            }
            else
            {
                lblNote.Text = "";
            }

            lblRoom.Text = "Allocated Room: " + s.room;
            lblBill.Text = "Total Monthly Dues: Rs " + s.bill;
        }
    }
}

using System;
using System.Windows.Forms;
using HostelSystem.MODEL;
using HostelSystem.Service;

namespace HostelSystem
{
    public partial class ApplyForm : Form
    {
        private StudentService stud;

        public ApplyForm(StudentService stud)
        {
            InitializeComponent();
            this.stud = stud;
            cmbPref.SelectedIndex = 0;
            cmbMess.SelectedIndex = 0;
            UpdateSemFields();
        }

        private void txtSem_TextChanged(object sender, EventArgs e)
        {
            UpdateSemFields();
        }

        private void UpdateSemFields()
        {
            int sem = 0;
            int.TryParse(txtSem.Text, out sem);
            bool firstYear = (sem == 1);

            lblFirstYear.Visible = firstYear;
            lblMatric.Visible = firstYear;
            txtMatric.Visible = firstYear;
            lblFsc.Visible = firstYear;
            txtFsc.Visible = firstYear;
            lblEcat.Visible = firstYear;
            txtEcat.Visible = firstYear;

            lblSenior.Visible = !firstYear;
            lblGpa.Visible = !firstYear;
            txtGpa.Visible = !firstYear;
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            string name = txtName.Text;
            int roll = 0;
            int.TryParse(txtRoll.Text, out roll);
            int sem = 0;
            int.TryParse(txtSem.Text, out sem);
            float matric = 0;
            float.TryParse(txtMatric.Text, out matric);
            float fsc = 0;
            float.TryParse(txtFsc.Text, out fsc);
            float ecat = 0;
            float.TryParse(txtEcat.Text, out ecat);
            float gpa = 0;
            float.TryParse(txtGpa.Text, out gpa);
            int pref = cmbPref.SelectedIndex + 1;
            int mess = cmbMess.SelectedIndex + 1;

            try
            {
                Student s = new Student(name, roll, sem, matric, fsc, ecat, gpa, pref, mess);
                if (stud.apply(s))
                {
                    lblResult.Text = "Application submitted! Check 'Merit Status' to see your allotment.";
                }
                else
                {
                    lblResult.Text = "Roll Number already exists. Application not submitted.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not submit. The error is in log.txt.\n\n" + ex.Message);
            }
        }
    }
}

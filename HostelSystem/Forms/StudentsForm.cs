using System;
using System.Windows.Forms;
using HostelSystem.MODEL;
using HostelSystem.REPOSITORY;
using HostelSystem.Service;

namespace HostelSystem
{
    public partial class StudentsForm : Form
    {
        private StudentService stud;
        private AdminService admin;
        private StudentRepository repo;

        public StudentsForm(StudentService stud, AdminService admin, StudentRepository repo)
        {
            InitializeComponent();
            this.stud = stud;
            this.admin = admin;
            this.repo = repo;
            cmbPref.SelectedIndex = 0;
            cmbMess.SelectedIndex = 0;
        }

        private void StudentsForm_Load(object sender, EventArgs e)
        {
            LoadGrid();
        }

        private void LoadGrid()
        {
            try
            {
                repo.Reload();
                dgvStudents.DataSource = null;
                dgvStudents.DataSource = stud.getAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load students. The error is in log.txt.\n\n" + ex.Message);
            }
        }

        private void dgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }
            Student s = dgvStudents.Rows[e.RowIndex].DataBoundItem as Student;
            if (s == null)
            {
                return;
            }
            txtName.Text = s.name;
            txtRoll.Text = s.roll.ToString();
            txtSem.Text = s.sem.ToString();
            txtMatric.Text = s.matric.ToString();
            txtFsc.Text = s.fsc.ToString();
            txtEcat.Text = s.ecat.ToString();
            txtGpa.Text = s.gpa.ToString();
            if (s.pref >= 1 && s.pref <= 3)
            {
                cmbPref.SelectedIndex = s.pref - 1;
            }
            if (s.mess >= 1 && s.mess <= 2)
            {
                cmbMess.SelectedIndex = s.mess - 1;
            }
        }

        private Student getStudent()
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
            return new Student(name, roll, sem, matric, fsc, ecat, gpa, pref, mess);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                Student s = getStudent();
                if (stud.apply(s))
                {
                    lblMessage.Text = "Application submitted! Check 'Merit Status' to see your allotment.";
                }
                else
                {
                    lblMessage.Text = "Roll Number already exists. Application not submitted.";
                }
                LoadGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save. The error is in log.txt.\n\n" + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow == null)
            {
                lblMessage.Text = "Click a row in the grid first.";
                return;
            }
            Student selected = dgvStudents.CurrentRow.DataBoundItem as Student;
            if (selected == null)
            {
                lblMessage.Text = "Click a row in the grid first.";
                return;
            }

            try
            {
                Student s = getStudent();
                s.roll = selected.roll;
                s.room = selected.room;
                s.calcMerit();
                s.calcBill();
                repo.UpdateStudent(s);
                lblMessage.Text = "Student updated.";
                LoadGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not update. The error is in log.txt.\n\n" + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow == null)
            {
                lblMessage.Text = "Click a row in the grid first.";
                return;
            }
            Student selected = dgvStudents.CurrentRow.DataBoundItem as Student;
            if (selected == null)
            {
                lblMessage.Text = "Click a row in the grid first.";
                return;
            }
            try
            {
                if (admin.removeByRoll(selected.roll))
                {
                    lblMessage.Text = "Applicant removed. Room given back to hostel administration.";
                }
                else
                {
                    lblMessage.Text = "Not found.";
                }
                LoadGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not delete. The error is in log.txt.\n\n" + ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtName.Text = "";
            txtRoll.Text = "";
            txtSem.Text = "";
            txtMatric.Text = "";
            txtFsc.Text = "";
            txtEcat.Text = "";
            txtGpa.Text = "";
            cmbPref.SelectedIndex = 0;
            cmbMess.SelectedIndex = 0;
            dgvStudents.ClearSelection();
            lblMessage.Text = "";
        }
    }
}

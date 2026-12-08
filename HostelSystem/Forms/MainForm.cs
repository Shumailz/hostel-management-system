using System;
using System.Windows.Forms;
using HostelSystem.REPOSITORY;
using HostelSystem.Service;

namespace HostelSystem
{
    public partial class MainForm : Form
    {
        private AdminService admin;
        private StudentService stud;
        private StudentRepository repo;

        public MainForm(AdminService admin, StudentService stud, StudentRepository repo)
        {
            InitializeComponent();
            this.admin = admin;
            this.stud = stud;
            this.repo = repo;
            RefreshRoomsLeft();
        }

        private void MainForm_Activated(object sender, EventArgs e)
        {
            RefreshRoomsLeft();
        }

        private void RefreshRoomsLeft()
        {
            lblExecLeft.Text = "Executive rooms left: " + admin.execLeft();
            lblStdLeft.Text = "Standard rooms left: " + admin.stdLeft();
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            LoginForm f = new LoginForm(admin);
            f.ShowDialog();
            RefreshRoomsLeft();
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            ApplyForm f = new ApplyForm(stud);
            f.ShowDialog();
            RefreshRoomsLeft();
        }

        private void btnStatus_Click(object sender, EventArgs e)
        {
            StatusForm f = new StatusForm(stud);
            f.ShowDialog();
        }

        private void btnStudents_Click(object sender, EventArgs e)
        {
            StudentsForm f = new StudentsForm(stud, admin, repo);
            f.ShowDialog();
            RefreshRoomsLeft();
        }

        private void btnRooms_Click(object sender, EventArgs e)
        {
            RoomsForm f = new RoomsForm(admin, repo);
            f.ShowDialog();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

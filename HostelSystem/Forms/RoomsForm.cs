using System;
using System.Windows.Forms;
using HostelSystem.MODEL;
using HostelSystem.REPOSITORY;
using HostelSystem.Service;

namespace HostelSystem
{
    public partial class RoomsForm : Form
    {
        private AdminService admin;
        private StudentRepository repo;

        public RoomsForm(AdminService admin, StudentRepository repo)
        {
            InitializeComponent();
            this.admin = admin;
            this.repo = repo;
        }

        private void RoomsForm_Load(object sender, EventArgs e)
        {
            try
            {
                dgvRooms.DataSource = repo.GetRooms();

                int shared = 0;
                foreach (Student s in repo.students)
                {
                    if (s.room == "Shared Dorm")
                    {
                        shared++;
                    }
                }

                lblExec.Text = "Executive Cubicle: " + repo.execCount() + " occupied, " + admin.execLeft() + " left";
                lblStd.Text = "Standard Cubicle: " + repo.stdCount() + " occupied, " + admin.stdLeft() + " left";
                lblShared.Text = "Shared Dorm: " + shared + " occupied, no limit";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load rooms. The error is in log.txt.\n\n" + ex.Message);
            }
        }
    }
}

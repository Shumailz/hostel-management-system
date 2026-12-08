using System;
using System.Collections.Generic;
using System.Windows.Forms;
using HostelSystem.MODEL;
using HostelSystem.Service;

namespace HostelSystem
{
    public partial class AdminForm : Form
    {
        private AdminService admin;

        private int searchedRoll = 0;

        public AdminForm(AdminService admin)
        {
            InitializeComponent();
            this.admin = admin;
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {
            LoadGrid(admin.getAll());
        }

        private void LoadGrid(List<Student> list)
        {
            try
            {
                dgvStudents.DataSource = null;
                dgvStudents.DataSource = list;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load students. The error is in log.txt.\n\n" + ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadGrid(admin.getAll());
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            int roll = 0;
            int.TryParse(txtSearchRoll.Text, out roll);
            if (roll == 0)
            {
                lblSearchResult.Text = "Enter a roll number.";
                return;
            }
            Student s = admin.searchByRoll(roll);
            if (s == null)
            {
                searchedRoll = 0;
                lblSearchResult.Text = "Not found.";
                LoadGrid(admin.getAll());
            }
            else
            {
                searchedRoll = roll;
                lblSearchResult.Text = "Found: " + s.name;
                LoadGrid(new List<Student> { s });
            }
        }

        private void btnChallan_Click(object sender, EventArgs e)
        {
            int roll = searchedRoll;

            if (roll == 0 && dgvStudents.CurrentRow != null)
            {
                Student row = dgvStudents.CurrentRow.DataBoundItem as Student;
                if (row != null)
                {
                    roll = row.roll;
                }
            }

            if (roll == 0)
            {
                int.TryParse(txtSearchRoll.Text, out roll);
            }

            if (roll == 0)
            {
                MessageBox.Show("Enter a roll number and press Search first.");
                return;
            }

            BillForm f = new BillForm(admin);
            f.LoadRoll(roll);
            f.ShowDialog();
        }

        private void btnMeritList_Click(object sender, EventArgs e)
        {
            try
            {
                admin.meritList();
                LoadGrid(admin.getAll());
                lblSearchResult.Text = "Merit list generated.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save the merit list. The error is in log.txt.\n\n" + ex.Message);
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            int roll = 0;
            int.TryParse(txtRemoveRoll.Text, out roll);
            if (roll == 0)
            {
                lblRemoveResult.Text = "Enter a roll number.";
                return;
            }
            try
            {
                if (admin.removeByRoll(roll))
                {
                    lblRemoveResult.Text = "Applicant removed. Room given back to hostel administration.";
                }
                else
                {
                    lblRemoveResult.Text = "Not found.";
                }
                LoadGrid(admin.getAll());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not remove. The error is in log.txt.\n\n" + ex.Message);
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

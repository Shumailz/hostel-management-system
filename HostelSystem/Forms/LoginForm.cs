using System;
using System.Windows.Forms;
using HostelSystem.Service;

namespace HostelSystem
{
    public partial class LoginForm : Form
    {
        private AdminService admin;

        public LoginForm(AdminService admin)
        {
            InitializeComponent();
            this.admin = admin;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (admin.login(txtUser.Text, txtPass.Text))
            {
                AdminForm f = new AdminForm(admin);
                this.Hide();
                f.ShowDialog();
                this.Close();
            }
            else
            {
                lblMessage.Text = "Invalid login.";
            }
        }
    }
}

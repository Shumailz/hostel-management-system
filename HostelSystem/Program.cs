using System;
using System.Windows.Forms;
using HostelSystem.REPOSITORY;
using HostelSystem.Service;

namespace HostelSystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                StudentRepository repo = new StudentRepository();
                AdminService admin = new AdminService(repo);
                StudentService stud = new StudentService(repo);

                Application.Run(new MainForm(admin, stud, repo));
            }
            catch (Exception ex)
            {
                Logger.Log(ex.Message + " " + ex.StackTrace);
                MessageBox.Show(
                    "Could not connect to the database (HostelDB).\n\n" + ex.Message +
                    "\n\nMake sure SQL Server is running and Brick 1 (HostelDB) is created.",
                    "Database error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}

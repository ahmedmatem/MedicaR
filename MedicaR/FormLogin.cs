using MedicaR.Data;
using MedicaR.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace MedicaR
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            var username = textBoxUsername.Text;
            var password = textBoxPassword.Text;
            User? user = Login(username, password);
            if(user is not null)
            {
                ShowPatientsForm(user.Role!.RoleName);
            }
        }

        private void ShowPatientsForm(string roleName)
        {
            var patientsForm = new FormPatients(roleName);
            patientsForm.Show(); // not modal, so we can close the login form
            // close login form
            Hide();
        }

        private User? Login(string username, string password)
        {
            using (var context = new HealthDbContext())
            {
                return context.Users
                    .Include(u => u.Role)
                    .FirstOrDefault(u => 
                    u.Username == username &&
                    u.PasswordHash == password
                );
            }
        }
    }
}

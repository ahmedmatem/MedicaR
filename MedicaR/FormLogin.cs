using MedicaR.Data;
using MedicaR.Data.Models;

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
        }

        private User? Login(string username, string password)
        {
            using (var context = new HealthDbContext())
            {
                return context.Users.FirstOrDefault(u => 
                    u.Username == username &&
                    u.PasswordHash == password
                );
            }
        }
    }
}

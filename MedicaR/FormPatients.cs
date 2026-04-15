using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MedicaR
{
    public partial class FormPatients : Form
    {
        private string roleName;
        public FormPatients(string role)
        {
            InitializeComponent();
            roleName = role;
            if (roleName == "Doctor")
            {
                buttonDelete.Visible = false;
            }
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            var addPatientForm = new FormAddPatient();
            addPatientForm.ShowDialog();
        }
    }
}

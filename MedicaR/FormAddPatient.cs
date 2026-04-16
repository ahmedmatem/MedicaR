using MedicaR.Data.Models;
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
    public partial class FormAddPatient : Form
    {
        public Patient NewPatient { get; private set; }

        public FormAddPatient()
        {
            InitializeComponent();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            var firstName = textBoxFirstName.Text.Trim();
            var lastName = textBoxLastName.Text.Trim();
            var pin = textBoxPin.Text.Trim();
            var gender = comboBoxGender.Text;
            var phone = textBoxPhone.Text.Trim();
            NewPatient = new Patient()
            {
                FirstName = firstName,
                LastName = lastName,
                Pin = pin, 
                Gender = gender,
                Phone = phone
            };
        }
    }
}

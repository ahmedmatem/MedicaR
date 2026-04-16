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
    public partial class FormEditPatient : Form
    {
        public Patient PatientForEdit { get; set; }

        public FormEditPatient(Patient patient)
        {
            InitializeComponent();
            PatientForEdit = patient;
        }

        private void FormEditPatient_Load(object sender, EventArgs e)
        {
            textBoxFirstName.Text = PatientForEdit.FirstName;
            textBoxLastName.Text = PatientForEdit.LastName;
            textBoxPin.Text = PatientForEdit.Pin;
            comboBoxGender.Text = PatientForEdit.Gender;
            textBoxPhone.Text = PatientForEdit.Phone;
        }

        private void buttonEdit_Click(object sender, EventArgs e)
        {
            PatientForEdit.FirstName = textBoxFirstName.Text.Trim();
            PatientForEdit.LastName = textBoxLastName.Text.Trim();
            PatientForEdit.Pin = textBoxPin.Text.Trim();
            PatientForEdit.Gender = comboBoxGender.Text;
            PatientForEdit.Phone = textBoxPhone.Text.Trim();
        }
    }
}

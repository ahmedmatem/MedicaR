using MedicaR.Data;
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
            if (addPatientForm.ShowDialog() == DialogResult.OK)
            {
                var newPatient = addPatientForm.NewPatient;
                SavePatientInDb(newPatient);
                ReloadPatientsInTable();
            }
        }

        private void SavePatientInDb(Patient newPatient)
        {
            using (var context = new HealthDbContext())
            {
                context.Patients.Add(newPatient);
                context.SaveChanges();
            }
        }

        private List<Patient> LoadPatientsFromDb()
        {
            using (var context = new HealthDbContext())
            {
                return context.Patients.ToList();
            }
        }

        private void ReloadPatientsInTable()
        {
            var allPatients = LoadPatientsFromDb();
            patientBindingSource.DataSource = allPatients;
        }

        private void FormPatients_Load(object sender, EventArgs e)
        {
            ReloadPatientsInTable();
        }

        private void buttonEdit_Click(object sender, EventArgs e)
        {
            var patientForEdit = (Patient)patientBindingSource.Current;
            if(patientForEdit is not null)
            {
                var editPatientForm = new FormEditPatient(patientForEdit);
                if(editPatientForm.ShowDialog() == DialogResult.OK)
                {
                    var updatedPatient = editPatientForm.PatientForEdit;
                    UpdatePatientInDb(updatedPatient);
                    ReloadPatientsInTable();
                }
            }            
        }

        private void UpdatePatientInDb(Patient updatedPatient)
        {
            using (var context = new HealthDbContext())
            {
                var patientFromDb = context.Patients.Find(updatedPatient.PatientId);
                if (patientFromDb is not null)
                {
                    patientFromDb.FirstName = updatedPatient.FirstName;
                    patientFromDb.LastName = updatedPatient.LastName;
                    patientFromDb.Pin = updatedPatient.Pin;
                    patientFromDb.Gender = updatedPatient.Gender;
                    patientFromDb.Phone = updatedPatient.Phone;
                    context.SaveChanges();
                }
            }
        }
    }
}

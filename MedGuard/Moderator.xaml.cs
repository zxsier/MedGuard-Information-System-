using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace MedGuard
{
    public partial class Moderator : Window
    {
        Entities entities = new Entities();

        public Moderator()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            LoadPatients();
            LoadCalls();
        }

        private void LoadPatients()
        {
            var patients = entities.Patients.Select(p => new
            {
                p.Id,
                p.FirstName,
                p.LastName,
                p.DateOfBirth,
                p.Gender,
                p.PhoneNumber,
                p.Address
            }).ToList();

            patientsDataGrid.ItemsSource = patients;
        }

        private void PatientSearchButton_Click(object sender, RoutedEventArgs e)
        {
            string searchText = patientSearchBox.Text.ToLower();

            var filteredPatients = entities.Patients
                .Where(p => p.FirstName.ToLower().Contains(searchText) ||
                            p.LastName.ToLower().Contains(searchText) ||
                            p.PhoneNumber.ToLower().Contains(searchText) ||
                            p.Address.ToLower().Contains(searchText))
                .Select(p => new
                {
                    p.Id,
                    p.FirstName,
                    p.LastName,
                    p.DateOfBirth,
                    p.Gender,
                    p.PhoneNumber,
                    p.Address
                }).ToList();

            patientsDataGrid.ItemsSource = filteredPatients;
        }

        private void PatientResetFilterButton_Click(object sender, RoutedEventArgs e)
        {
            LoadPatients();
            patientSearchBox.Text = "";
        }

        private void LoadCalls()
        {
            var calls = entities.Calls.Select(c => new
            {
                c.Id,
                c.PatientId,
                c.CallDateTime,
                c.CallReason,
                c.TeamId,
                c.Status
            }).ToList();

            callsDataGrid.ItemsSource = calls;
        }

        private void CallSearchButton_Click(object sender, RoutedEventArgs e)
        {
            string searchText = callSearchBox.Text.ToLower();

            var filteredCalls = entities.Calls
                .Where(c => c.CallReason.ToLower().Contains(searchText) ||
                            c.Status.ToLower().Contains(searchText))
                .Select(c => new
                {
                    c.Id,
                    c.PatientId,
                    c.CallDateTime,
                    c.CallReason,
                    c.TeamId,
                    c.Status
                }).ToList();

            callsDataGrid.ItemsSource = filteredCalls;
        }

        private void CallResetFilterButton_Click(object sender, RoutedEventArgs e)
        {
            LoadCalls();
            callSearchBox.Text = "";
        }

        private void patientsDataGrid_SelectedCellsChanged(object sender, SelectedCellsChangedEventArgs e)
        {
            if (patientsDataGrid.SelectedItem != null)
            {
                dynamic selectedRow = patientsDataGrid.SelectedItem;
                patientId.Text = selectedRow.Id.ToString();
                patientFirstName.Text = selectedRow.FirstName;
                patientLastName.Text = selectedRow.LastName;
                patientDateOfBirth.SelectedDate = selectedRow.DateOfBirth;

                if (selectedRow.Gender != null)
                {
                    if (selectedRow.Gender.ToString() == "Мужской")
                    {
                        patientGenderComboBox.SelectedIndex = 0;
                    }
                    else if (selectedRow.Gender.ToString() == "Женский")
                    {
                        patientGenderComboBox.SelectedIndex = 1;
                    }
                }
                patientPhoneNumber.Text = selectedRow.PhoneNumber;
                patientAddress.Text = selectedRow.Address;
            }
        }

        private void callsDataGrid_SelectedCellsChanged(object sender, SelectedCellsChangedEventArgs e)
        {
            if (callsDataGrid.SelectedItem != null)
            {
                dynamic selectedRow = callsDataGrid.SelectedItem;
                callId.Text = selectedRow.Id.ToString();
                callPatientComboBox.SelectedValue = selectedRow.PatientId;
                callDateTime.SelectedDate = selectedRow.CallDateTime;
                callReason.Text = selectedRow.CallReason;
                callTeamComboBox.SelectedValue = selectedRow.TeamId;
                callStatus.Text = selectedRow.Status;
            }
        }
    }
}
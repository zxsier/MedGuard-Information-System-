using MedGuard;
using Microsoft.Win32;
using Spire.Doc;
using System;
using System.Collections.Generic;
using System.IO;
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
    public partial class Admin : Window
    {
        Entities entities = new Entities();
        private Patients selectedPatient;
        private Hospitals selectedHospital;
        private AmbulanceTeams selectedAmbulanceTeam;
        private Calls selectedCall;
        public Admin()
        {
            InitializeComponent();
            LoadData();
        }
        private void LoadData()
        {
            LoadPatients();
            LoadHospitals();
            LoadAmbulanceTeams();
            LoadCalls();
            PopulateComboBoxes();
        }

        private void PopulateComboBoxes()
        {
            var hospitals = entities.Hospitals.Select(h => new { h.Id, HospitalName = h.HospitalName }).ToList();
            ambulanceTeamHospitalComboBox.ItemsSource = hospitals;
            ambulanceTeamHospitalComboBox.DisplayMemberPath = "HospitalName";
            ambulanceTeamHospitalComboBox.SelectedValuePath = "Id";

            var patients = entities.Patients.Select(p => new { p.Id, FullName = p.FirstName + " " + p.LastName }).ToList();
            callPatientComboBox.ItemsSource = patients;
            callPatientComboBox.DisplayMemberPath = "FullName";
            callPatientComboBox.SelectedValuePath = "Id";

            var teams = entities.AmbulanceTeams.Select(t => new { t.Id, TeamName = t.TeamName }).ToList();
            callTeamComboBox.ItemsSource = teams;
            callTeamComboBox.DisplayMemberPath = "TeamName";
            callTeamComboBox.SelectedValuePath = "Id";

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

        private void LoadHospitals()
        {
            var hospitals = entities.Hospitals.Select(h => new
            {
                h.Id,
                h.HospitalName,
                h.Address,
                h.PhoneNumber
            }).ToList();

            hospitalsDataGrid.ItemsSource = hospitals;
        }

        private void LoadAmbulanceTeams()
        {
            var ambulanceTeams = entities.AmbulanceTeams.Select(a => new
            {
                a.Id,
                a.TeamName,
                a.HospitalId
            }).ToList();

            ambulanceTeamsDataGrid.ItemsSource = ambulanceTeams;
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

        private void hospitalsDataGrid_SelectedCellsChanged(object sender, SelectedCellsChangedEventArgs e)
        {
            if (hospitalsDataGrid.SelectedItem != null)
            {
                dynamic selectedRow = hospitalsDataGrid.SelectedItem;
                hospitalId.Text = selectedRow.Id.ToString();
                hospitalName.Text = selectedRow.HospitalName;
                hospitalAddress.Text = selectedRow.Address;
                hospitalPhoneNumber.Text = selectedRow.PhoneNumber;
            }
        }

        private void ambulanceTeamsDataGrid_SelectedCellsChanged(object sender, SelectedCellsChangedEventArgs e)
        {
            if (ambulanceTeamsDataGrid.SelectedItem != null)
            {
                dynamic selectedRow = ambulanceTeamsDataGrid.SelectedItem;
                ambulanceTeamId.Text = selectedRow.Id.ToString();
                ambulanceTeamName.Text = selectedRow.TeamName;
                ambulanceTeamHospitalComboBox.SelectedValue = selectedRow.HospitalId;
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

        private void PatientClearButton_Click(object sender, RoutedEventArgs e)
        {
            ClearPatientFields();
        }

        private void PatientSaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(patientId.Text))
            {
                AddNewPatient();
            }
            else
            {
                UpdatePatient();
            }
            LoadPatients();
            ClearPatientFields();
        }

        private void PatientDeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(patientId.Text))
            {
                DeletePatient();
                LoadPatients();
                ClearPatientFields();
            }
        }

        private void ClearPatientFields()
        {
            patientId.Text = string.Empty;
            patientFirstName.Text = string.Empty;
            patientLastName.Text = string.Empty;
            patientDateOfBirth.SelectedDate = null;
            patientGenderComboBox.SelectedIndex = -1;
            patientPhoneNumber.Text = string.Empty;
            patientAddress.Text = string.Empty;
        }

        private void AddNewPatient()
        {
            var patient = new Patients
            {
                FirstName = patientFirstName.Text,
                LastName = patientLastName.Text,
                DateOfBirth = patientDateOfBirth.SelectedDate.HasValue ? patientDateOfBirth.SelectedDate.Value : DateTime.Now,
                Gender = (patientGenderComboBox.SelectedItem as ComboBoxItem)?.Content.ToString(),
                PhoneNumber = patientPhoneNumber.Text,
                Address = patientAddress.Text
            };
            entities.Patients.Add(patient);
            entities.SaveChanges();
        }

        private void UpdatePatient()
        {
            int id = int.Parse(patientId.Text);
            var patient = entities.Patients.Find(id);
            if (patient != null)
            {
                patient.FirstName = patientFirstName.Text;
                patient.LastName = patientLastName.Text;
                patient.DateOfBirth = patientDateOfBirth.SelectedDate.HasValue ? patientDateOfBirth.SelectedDate.Value : DateTime.Now;
                patient.Gender = (patientGenderComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();
                patient.PhoneNumber = patientPhoneNumber.Text;
                patient.Address = patientAddress.Text;
                entities.SaveChanges();
            }
        }

        private void DeletePatient()
        {
            int id = int.Parse(patientId.Text);
            var patient = entities.Patients.Find(id);
            if (patient != null)
            {
                entities.Patients.Remove(patient);
                entities.SaveChanges();
            }
        }
        private void HospitalClearButton_Click(object sender, RoutedEventArgs e)
        {
            ClearHospitalFields();
        }

        private void HospitalSaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(hospitalId.Text))
            {
                AddNewHospital();
            }
            else
            {
                UpdateHospital();
            }
            LoadHospitals();
            ClearHospitalFields();
        }

        private void HospitalDeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(hospitalId.Text))
            {
                DeleteHospital();
                LoadHospitals();
                ClearHospitalFields();
            }
        }

        private void ClearHospitalFields()
        {
            hospitalId.Text = string.Empty;
            hospitalName.Text = string.Empty;
            hospitalAddress.Text = string.Empty;
            hospitalPhoneNumber.Text = string.Empty;
        }

        private void AddNewHospital()
        {
            var hospital = new Hospitals
            {
                HospitalName = hospitalName.Text,
                Address = hospitalAddress.Text,
                PhoneNumber = hospitalPhoneNumber.Text
            };
            entities.Hospitals.Add(hospital);
            entities.SaveChanges();
        }

        private void UpdateHospital()
        {
            int id = int.Parse(hospitalId.Text);
            var hospital = entities.Hospitals.Find(id);
            if (hospital != null)
            {
                hospital.HospitalName = hospitalName.Text;
                hospital.Address = hospitalAddress.Text;
                hospital.PhoneNumber = hospitalPhoneNumber.Text;
                entities.SaveChanges();
            }
        }

        private void DeleteHospital()
        {
            int id = int.Parse(hospitalId.Text);
            var hospital = entities.Hospitals.Find(id);
            if (hospital != null)
            {
                entities.Hospitals.Remove(hospital);
                entities.SaveChanges();
            }
        }
        private void AmbulanceTeamClearButton_Click(object sender, RoutedEventArgs e)
        {
            ClearAmbulanceTeamFields();
        }

        private void AmbulanceTeamSaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(ambulanceTeamId.Text))
            {
                AddNewAmbulanceTeam();
            }
            else
            {
                UpdateAmbulanceTeam();
            }
            LoadAmbulanceTeams();
            ClearAmbulanceTeamFields();
        }

        private void AmbulanceTeamDeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(ambulanceTeamId.Text))
            {
                DeleteAmbulanceTeam();
                LoadAmbulanceTeams();
                ClearAmbulanceTeamFields();
            }
        }

        private void ClearAmbulanceTeamFields()
        {
            ambulanceTeamId.Text = string.Empty;
            ambulanceTeamName.Text = string.Empty;
            ambulanceTeamHospitalComboBox.SelectedIndex = -1;
        }

        private void AddNewAmbulanceTeam()
        {
            var ambulanceTeam = new AmbulanceTeams
            {
                TeamName = ambulanceTeamName.Text,
                HospitalId = (int)ambulanceTeamHospitalComboBox.SelectedValue
            };
            entities.AmbulanceTeams.Add(ambulanceTeam);
            entities.SaveChanges();
        }

        private void UpdateAmbulanceTeam()
        {
            int id = int.Parse(ambulanceTeamId.Text);
            var ambulanceTeam = entities.AmbulanceTeams.Find(id);
            if (ambulanceTeam != null)
            {
                ambulanceTeam.TeamName = ambulanceTeamName.Text;
                ambulanceTeam.HospitalId = (int)ambulanceTeamHospitalComboBox.SelectedValue;
                entities.SaveChanges();
            }
        }

        private void DeleteAmbulanceTeam()
        {
            int id = int.Parse(ambulanceTeamId.Text);
            var ambulanceTeam = entities.AmbulanceTeams.Find(id);
            if (ambulanceTeam != null)
            {
                entities.AmbulanceTeams.Remove(ambulanceTeam);
                entities.SaveChanges();
            }
        }
        private void CallClearButton_Click(object sender, RoutedEventArgs e)
        {
            ClearCallFields();
        }

        private void CallSaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(callId.Text))
            {
                AddNewCall();
            }
            else
            {
                UpdateCall();
            }
            LoadCalls();
            GenerateWordDocument();
            ClearCallFields();
        }

        private void CallDeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(callId.Text))
            {
                DeleteCall();
                LoadCalls();
                ClearCallFields();
            }
        }

        private void ClearCallFields()
        {
            callId.Text = string.Empty;
            callPatientComboBox.SelectedIndex = -1;
            callDateTime.SelectedDate = null;
            callReason.Text = string.Empty;
            callTeamComboBox.SelectedIndex = -1;
            callStatus.Text = string.Empty;
        }

        private void AddNewCall()
        {
            var call = new Calls
            {
                PatientId = (int)callPatientComboBox.SelectedValue,
                CallDateTime = callDateTime.SelectedDate.HasValue ? callDateTime.SelectedDate.Value : DateTime.Now,
                CallReason = callReason.Text,
                TeamId = (int)callTeamComboBox.SelectedValue,
                Status = callStatus.Text
            };
            entities.Calls.Add(call);
            entities.SaveChanges();
        }

        private void UpdateCall()
        {
            int id = int.Parse(callId.Text);
            var call = entities.Calls.Find(id);
            if (call != null)
            {
                call.PatientId = (int)callPatientComboBox.SelectedValue;
                call.CallDateTime = callDateTime.SelectedDate.HasValue ? callDateTime.SelectedDate.Value : DateTime.Now;
                call.CallReason = callReason.Text;
                call.TeamId = (int)callTeamComboBox.SelectedValue;
                call.Status = callStatus.Text;
                entities.SaveChanges();
            }
        }

        private void DeleteCall()
        {
            int id = int.Parse(callId.Text);
            var call = entities.Calls.Find(id);
            if (call != null)
            {
                entities.Calls.Remove(call);
                entities.SaveChanges();
            }
        }
        private void GenerateWordDocument()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Word Document|*.docx";
            if (openFileDialog.ShowDialog() == true)
            {
                string templatePath = openFileDialog.FileName;

                Document document = new Document();

                document.LoadFromFile(templatePath);

                Dictionary<string, string> replaceDict = new Dictionary<string, string>();



                dynamic selectedCallDataGridRow;

                if (callsDataGrid.SelectedItem != null)
                {
                    dynamic callsSelectedItem = callsDataGrid.SelectedItem;

                    int callIdValue = callsSelectedItem.Id;

                    var callEntity = entities.Calls.Find(callIdValue);

                    if (callEntity != null)
                    {

                        dynamic selectedCallSelectedRow = callsSelectedItem;

                        int patientIdValue = selectedCallSelectedRow.PatientId;

                        var patientEntity = entities.Patients.Find(patientIdValue);

                        if (patientEntity != null)
                        {

                            replaceDict.Add("#patientName#", $"{patientEntity.FirstName} {patientEntity.LastName}");
                            replaceDict.Add("#callDate#", callDateTime.SelectedDate.Value.ToString("dd/MM/yyyy"));
                            replaceDict.Add("#reason#", callReason.Text);
                            replaceDict.Add("#teamName#", ((dynamic)callTeamComboBox.SelectedItem).TeamName);
                            replaceDict.Add("#status#", callStatus.Text);

                        }

                    }

                }



                foreach (var kvp in replaceDict)
                {
                    document.Replace(kvp.Key, kvp.Value, true, true);
                }



                SaveFileDialog saveFileDialog1 = new SaveFileDialog();

                saveFileDialog1.DefaultExt = ".docx";

                saveFileDialog1.FileName = $"Call_{DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss")}";
                saveFileDialog1.Filter = "Word (.docx)|*.docx";

                if (saveFileDialog1.ShowDialog() == true)
                {

                    document.SaveToFile(saveFileDialog1.FileName, FileFormat.Docx);

                }

                document.Close();

                MessageBox.Show("Документ успешно сгенерирован!", "Успех", MessageBoxButton.OK,
                MessageBoxImage.Information);

            }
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
        private void HospitalSearchButton_Click(object sender, RoutedEventArgs e)
        {
            string searchText = hospitalSearchBox.Text.ToLower();

            var filteredHospitals = entities.Hospitals
                .Where(h => h.HospitalName.ToLower().Contains(searchText) ||
                            h.Address.ToLower().Contains(searchText) ||
                            h.PhoneNumber.ToLower().Contains(searchText))
                .Select(h => new
                {
                    h.Id,
                    h.HospitalName,
                    h.Address,
                    h.PhoneNumber
                }).ToList();

            hospitalsDataGrid.ItemsSource = filteredHospitals;
        }

        private void HospitalResetFilterButton_Click(object sender, RoutedEventArgs e)
        {
            LoadHospitals();
            hospitalSearchBox.Text = "";
        }

        private void AmbulanceTeamSearchButton_Click(object sender, RoutedEventArgs e)
        {
            string searchText = ambulanceTeamSearchBox.Text.ToLower();

            var filteredAmbulanceTeams = entities.AmbulanceTeams
                .Where(a => a.TeamName.ToLower().Contains(searchText))
                .Select(a => new
                {
                    a.Id,
                    a.TeamName,
                    a.HospitalId
                }).ToList();

            ambulanceTeamsDataGrid.ItemsSource = filteredAmbulanceTeams;
        }

        private void AmbulanceTeamResetFilterButton_Click(object sender, RoutedEventArgs e)
        {
            LoadAmbulanceTeams();
            ambulanceTeamSearchBox.Text = "";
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
    }
}   







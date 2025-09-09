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
    public partial class User : Window
    {
        Entities entities = new Entities();

        public User()
        {
            InitializeComponent();
        }

        private void CallButton_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(lastNameTextBox.Text) &&
                !string.IsNullOrEmpty(firstNameTextBox.Text) &&
                !string.IsNullOrEmpty(addressTextBox.Text) &&
                !string.IsNullOrEmpty(phoneNumberTextBox.Text) &&
                !string.IsNullOrEmpty(callReasonTextBox.Text))
            {
                
                var existingPatient = entities.Patients
                    .FirstOrDefault(p => p.LastName == lastNameTextBox.Text &&
                                         p.FirstName == firstNameTextBox.Text &&
                                         p.PhoneNumber == phoneNumberTextBox.Text);

                Patients patient;
                if (existingPatient == null)
                {
                    patient = new Patients
                    {
                        FirstName = firstNameTextBox.Text,
                        LastName = lastNameTextBox.Text,
                        DateOfBirth = DateTime.Now, 
                        Gender = (genderComboBox.SelectedItem as ComboBoxItem)?.Content.ToString(),
                        PhoneNumber = phoneNumberTextBox.Text,
                        Address = addressTextBox.Text
                    };
                    entities.Patients.Add(patient);
                }
                else
                {
                    patient = existingPatient;
                }

                try
                {
                    entities.SaveChanges();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сохранении пациента: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                
                var call = new Calls
                {
                    PatientId = patient.Id,
                    CallDateTime = DateTime.Now,
                    CallReason = callReasonTextBox.Text,
                    TeamId = 1, 
                    Status = "Новый"
                };

                entities.Calls.Add(call);
                try
                {
                    entities.SaveChanges();
                    MessageBox.Show("Вызов скорой помощи отправлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при отправке вызова: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Заполните все поля!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
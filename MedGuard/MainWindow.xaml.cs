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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MedGuard
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            AppConnect.modelOdb = new Entities();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbLogin.Text) || string.IsNullOrWhiteSpace(tbPassword.Password))
            {
                MessageBox.Show("Поля логина и пароля пустые!", "Ошибка при авторизации!", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                var userObj = AppConnect.modelOdb.Users.FirstOrDefault(x => x.Username == tbLogin.Text && x.PasswordHash == tbPassword.Password);

                if (userObj == null)
                {
                    MessageBox.Show("Такого пользователя нет или неверные данные!", "Ошибка при авторизации!", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                
                OpenRoleBasedForm(userObj.RoleId);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка при авторизации!", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RegistrationButton_Click(object sender, RoutedEventArgs e)
        {
            Registration reg = new Registration();
            reg.Show();
            this.Close();
        }

        private void OpenRoleBasedForm(int roleId)
        {
            switch (roleId)
            {
                case 1:
                    Admin admin = new Admin();
                    admin.Show();
                    this.Close();
                    break;
                case 2:
                    Moderator moder = new Moderator();
                    moder.Show();
                    this.Close();
                    break;
                case 3:
                    User us = new User();
                    us.Show();  
                    this.Close();
                    break;
                default:
                    MessageBox.Show("Данные не обнаружены!", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Warning);
                    break;
            }
        }
    }
}
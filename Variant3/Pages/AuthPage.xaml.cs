using System;
using System.Collections.Generic;
using System.Data.Entity;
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
using Variant3.Connection;

namespace Variant3.Pages
{
    /// <summary>
    /// Логика взаимодействия для AuthPage.xaml
    /// </summary>
    public partial class AuthPage : Page
    {
        public AuthPage()
        {
            InitializeComponent();
            
        }

        private void EnterBtn_Click(object sender, RoutedEventArgs e)
        {
            var db = ConnectionClass.context;
            string login = LoginBox.Text.Trim();
            string password = PasswordBox.Text.Trim();
            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Заполните все поля", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            try
            {
                var user = db.Clients.FirstOrDefault(k => k.Login == login && k.Password == password);
                if (user != null)
                {
                    var role = db.Roles.FirstOrDefault(r => user.Id_role == r.Id_role);
                    if (role != null)
                    {
                       NavigationService.Navigate(new GuestMenedgerPage(user, role));
                    }
                }

            }
            catch(Exception ex)
            {
                MessageBox.Show($"Непредвиденная ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void EnterBtnGuest_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new GuestMenedgerPage(null, null));
        }
    }
}

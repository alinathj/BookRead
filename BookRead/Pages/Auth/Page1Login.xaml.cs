using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BookRead.Pages.Main;

namespace BookRead.Pages.Auth
{
    public partial class Page1Login : Page
    {
        public Page1Login()
        {
            InitializeComponent();
        }

        private void signInButtonClick(object sender, RoutedEventArgs e)
        {
            string login = loginTextBox.Text.Trim();
            string password = passwordBox.Password;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("заполните логин и пароль");
                return;
            }

            var user = bd.Context.Users.Include("Roles").FirstOrDefault(u => u.Login == login && u.Password == password);

            if (user == null)
            {
                MessageBox.Show("неверный логин или пароль");
                return;
            }

            UserData.CurrentUser = user;

            var mainWindow = Application.Current.MainWindow as MainWindow;
            mainWindow?.MainFrame.Navigate(new Page3Main());
        }

        private void goToRegisterButtonClick(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new Page2Register());
        }
    }
}
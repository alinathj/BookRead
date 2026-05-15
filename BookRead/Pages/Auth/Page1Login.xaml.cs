using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Data.Entity;
using BookRead.Pages.Main;

namespace BookRead.Pages.Auth
{
    /// <summary>
    /// страница входа
    /// </summary>
    public partial class Page1Login : Page
    {
        public Page1Login()
        {
            InitializeComponent();
        }

        // вход
        private void EnterProfile(object sender, RoutedEventArgs e)
        {
            string login =
                TxtLogin.Text.Trim();

            string password =
                TxtPassword.Password;

            if (string.IsNullOrWhiteSpace(login) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "заполни поля");

                return;
            }

            Users currentUser =
                bd.Context.Users
                .Include("Roles")
                .FirstOrDefault(x =>
                    x.Login == login &&
                    x.Password == password);

            if (currentUser == null)
            {
                MessageBox.Show(
                    "неверный логин или пароль");

                return;
            }

            UserData.CurrentUser =
                currentUser;

            MainWindow mainWindow =
                Application.Current.MainWindow as MainWindow;

            mainWindow.MainFrame.Navigate(
                new Page3Main());
        }

        // переход к регистрации
        private void OpenRegister(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(
                new Page2Register());
        }
    }
}
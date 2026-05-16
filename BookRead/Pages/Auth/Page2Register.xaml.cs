using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace BookRead.Pages.Auth
{
    public partial class Page2Register : Page
    {
        public Page2Register()
        {
            InitializeComponent();
        }

        private void registerButtonClick(object sender, RoutedEventArgs e)
        {
            string login = loginTextBox.Text.Trim();
            string displayName = displayNameTextBox.Text.Trim();
            string email = emailTextBox.Text.Trim();
            string password = passwordBox.Password;
            string confirmPassword = confirmPasswordBox.Password;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(displayName) ||
                string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                MessageBox.Show("все поля обязательны для заполнения");
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("пароли не совпадают");
                return;
            }

            if (bd.Context.Users.Any(u => u.Login == login))
            {
                MessageBox.Show("пользователь с таким логином уже существует");
                return;
            }

            if (bd.Context.Users.Any(u => u.Email == email))
            {
                MessageBox.Show("пользователь с таким email уже существует");
                return;
            }

            var newUser = new Users
            {
                Login = login,
                Password = password,
                DisplayName = displayName,
                Email = email,
                RoleId = 1,
                IsFrozen = false
            };

            bd.Context.Users.Add(newUser);
            bd.Context.SaveChanges();

            MessageBox.Show("регистрация прошла успешно. теперь войдите");
            NavigationService?.Navigate(new Page1Login());
        }

        private void backButtonClick(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new Page1Login());
        }
    }
}
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace BookRead.Pages.Auth
{
    /// <summary>
    /// страница регистрации
    /// </summary>
    public partial class Page2Register : Page
    {
        public Page2Register()
        {
            InitializeComponent();
        }

        // создаем аккаунт
        private void CreateAccount(object sender, RoutedEventArgs e)
        {
            string login = TxtLogin.Text.Trim();
            string name = TxtName.Text.Trim();
            string mail = TxtMail.Text.Trim();
            string password = TxtPass.Password;
            string repeatPassword = TxtPassRepeat.Password;

            if (string.IsNullOrWhiteSpace(login) ||
                string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(mail) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(repeatPassword))
            {
                MessageBox.Show("заполните все поля");

                return;
            }

            if (password != repeatPassword)
            {
                MessageBox.Show("пароли не совпадают");

                return;
            }

            bool hasLogin = bd.Context.Users
                .Any(x => x.Login == login);

            if (hasLogin)
            {
                MessageBox.Show("логин уже существует");

                return;
            }

            bool hasMail = bd.Context.Users
                .Any(x => x.Email == mail);

            if (hasMail)
            {
                MessageBox.Show("почта уже используется");

                return;
            }

            Users newUser = new Users()
            {
                Login = login,
                Password = password,
                DisplayName = name,
                Email = mail,
                RoleId = 1,
                IsFrozen = false
            };

            bd.Context.Users.Add(newUser);

            bd.Context.SaveChanges();

            MessageBox.Show("аккаунт создан");

            NavigationService.Navigate(new Page1Login());
        }

        // открываем авторизацию
        private void OpenLoginPage(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Page1Login());
        }
    }
}
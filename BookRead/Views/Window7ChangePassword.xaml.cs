using System.Windows;

namespace BookRead.Views
{
    /// <summary>
    /// окно смены пароля пользователя
    /// </summary>
    public partial class Window7ChangePassword : Window
    {
        private Users currentUser;

        /// <summary>
        /// конструктор окна смены пароля
        /// </summary>
        public Window7ChangePassword(Users user)
        {
            InitializeComponent();
            currentUser = user;
        }

        /// <summary>
        /// сохранение нового пароля после проверки
        /// </summary>
        private void savePasswordButtonClick(object sender, RoutedEventArgs e)
        {
            string newPassword = newPasswordBox.Password.Trim();
            string repeatPassword = repeatPasswordBox.Password.Trim();

            if (string.IsNullOrWhiteSpace(newPassword))
            {
                MessageBox.Show("введите пароль");
                return;
            }

            if (newPassword != repeatPassword)
            {
                MessageBox.Show("пароли не совпадают");
                return;
            }

            currentUser.Password = newPassword;
            bd.Context.SaveChanges();
            MessageBox.Show("пароль успешно изменён");
            Close();
        }
    }
}
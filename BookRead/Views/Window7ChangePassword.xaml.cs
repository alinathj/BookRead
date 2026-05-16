using System.Windows;

namespace BookRead.Views
{
    public partial class Window7ChangePassword : Window
    {
        private Users currentUser;

        public Window7ChangePassword(Users user)
        {
            InitializeComponent();
            currentUser = user;
        }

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
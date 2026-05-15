using System;
using System.Windows;

namespace BookRead.Views
{
    // окно смены пароля
    public partial class Window7ChangePassword : Window
    {
        private Users _currentUser;

        public Window7ChangePassword(Users user)
        {
            InitializeComponent();

            _currentUser = user;
        }

        // сохранение пароля
        private void BtnUpdatePassword_Click(object sender, RoutedEventArgs e)
        {
            string firstPassword = PbNewPassword.Password.Trim();
            string secondPassword = PbRepeatPassword.Password.Trim();

            if (string.IsNullOrWhiteSpace(firstPassword))
            {
                MessageBox.Show("введите пароль");
                return;
            }

            if (firstPassword != secondPassword)
            {
                MessageBox.Show("пароли не совпадают");
                return;
            }

            _currentUser.Password = firstPassword;

            bd.Context.SaveChanges();

            MessageBox.Show("пароль изменен");

            Close();
        }
    }
}
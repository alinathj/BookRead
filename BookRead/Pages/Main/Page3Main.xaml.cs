using System.Windows;
using System.Windows.Controls;
using BookRead.Pages.Lists;
using BookRead.Pages.Profile;

namespace BookRead.Pages.Main
{
    /// <summary>
    /// главная страница
    /// </summary>
    public partial class Page3Main : Page
    {
        public Page3Main()
        {
            InitializeComponent();

            CheckRoles();

            MainContentFrame.Navigate(
                new Page1Catalog());
        }

        // проверяем роль
        private void CheckRoles()
        {
            if (UserData.CurrentUser.Roles?.RoleName == "Администратор")
            {
                BtnOpenAdmin.Visibility =
                    Visibility.Visible;
            }

            if (UserData.CurrentUser.Roles?.RoleName == "Автор")
            {
                BtnOpenAuthor.Visibility =
                    Visibility.Visible;
            }

            if (UserData.CurrentUser.IsFrozen)
            {
                BtnFreezeAlert.Visibility =
                    Visibility.Visible;
            }
        }

        // каталог
        private void OpenCatalogPage(object sender, RoutedEventArgs e)
        {
            MainContentFrame.Navigate(
                new Page1Catalog());
        }

        // списки
        private void OpenReadingPage(object sender, RoutedEventArgs e)
        {
            MainContentFrame.Navigate(
                new Page5ReadingBooks());
        }

        // админ
        private void OpenAdminPage(object sender, RoutedEventArgs e)
        {
            MainContentFrame.Navigate(
                new Page7Admin());
        }

        // автор
        private void OpenAuthorPage(object sender, RoutedEventArgs e)
        {
            MainContentFrame.Navigate(
                new Page8Author());
        }

        // профиль
        private void OpenProfilePage(object sender, RoutedEventArgs e)
        {
            MainContentFrame.Navigate(
                new Page6UserProfile());
        }

        // выходим
        private void ExitAccount(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(
                new Page1Login());
        }

        // предупреждение
        private void ShowFreezeMessage(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "аккаунт заморожен");
        }
    }
}
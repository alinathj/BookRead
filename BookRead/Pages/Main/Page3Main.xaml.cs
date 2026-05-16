using System.Windows;
using System.Windows.Controls;
using BookRead.Pages.Catalog;
using BookRead.Pages.Lists;
using BookRead.Pages.Admin;
using BookRead.Pages.Author;
using BookRead.Pages.Profile;
using BookRead.Pages.Auth;

namespace BookRead.Pages.Main
{
    public partial class Page3Main : Page
    {
        public Page3Main()
        {
            InitializeComponent();

            string role = UserData.CurrentUser.Roles?.RoleName;
            if (role == "Администратор")
                adminButton.Visibility = Visibility.Visible;
            else if (role == "Автор")
                authorButton.Visibility = Visibility.Visible;

            if (UserData.CurrentUser.IsFrozen)
                frozenWarningButton.Visibility = Visibility.Visible;

            ContentFrame.Navigate(new Page4Catalog());
        }

        private void catalogButtonClick(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(new Page4Catalog());
        }

        private void listsButtonClick(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(new Page5ReadingBooks());
        }

        private void adminButtonClick(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(new Page7Admin());
        }

        private void authorButtonClick(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(new Page10AuthorPanel());
        }

        private void profileButtonClick(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(new Page6UserProfile());
        }

        private void logoutButtonClick(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Page1Login());
        }

        private void frozenWarningButtonClick(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("ваш аккаунт заморожен. вы можете оспорить заморозку в профиле");
        }
    }
}
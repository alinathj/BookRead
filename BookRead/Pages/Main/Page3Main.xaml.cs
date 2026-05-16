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
    /// <summary>
    /// главная страница приложения с боковым меню
    /// </summary>
    public partial class Page3Main : Page
    {
        /// <summary>
        /// конструктор главной страницы
        /// </summary>
        public Page3Main()
        {
            InitializeComponent();

            int roleId = UserData.CurrentUser.RoleId;

            if (roleId == 3)
                adminButton.Visibility = Visibility.Visible;
            else if (roleId == 4)
                authorButton.Visibility = Visibility.Visible;

            if (UserData.CurrentUser.IsFrozen)
                frozenWarningButton.Visibility = Visibility.Visible;

            ContentFrame.Navigate(new Page4Catalog());
        }

        /// <summary>
        /// переход на страницу каталога книг
        /// </summary>
        private void catalogButtonClick(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(new Page4Catalog());
        }

        /// <summary>
        /// переход на страницу списков книг пользователя
        /// </summary>
        private void listsButtonClick(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(new Page5ReadingBooks());
        }

        /// <summary>
        /// переход на страницу администрирования
        /// </summary>
        private void adminButtonClick(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(new Page7Admin());
        }

        /// <summary>
        /// переход на страницу панели автора
        /// </summary>
        private void authorButtonClick(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(new Page10AuthorPanel());
        }

        /// <summary>
        /// переход на страницу профиля пользователя
        /// </summary>
        private void profileButtonClick(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(new Page6UserProfile());
        }

        /// <summary>
        /// выход из профиля и переход на страницу входа
        /// </summary>
        private void logoutButtonClick(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Page1Login());
        }

        /// <summary>
        /// отображение предупреждения о замороженном аккаунте
        /// </summary>
        private void frozenWarningButtonClick(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("ваш аккаунт заморожен. вы можете оспорить заморозку в профиле");
        }
    }
}
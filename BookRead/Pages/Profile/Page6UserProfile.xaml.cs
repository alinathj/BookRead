using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BookRead.Pages.Catalog;
using BookRead.Pages.Main;
using BookRead.Views;

namespace BookRead.Pages.Profile
{
    /// <summary>
    /// страница профиля пользователя
    /// </summary>
    public partial class Page6UserProfile : Page
    {
        /// <summary>
        /// конструктор страницы профиля
        /// </summary>
        public Page6UserProfile()
        {
            InitializeComponent();
            Loaded += ProfilePage_Loaded;
        }

        /// <summary>
        /// загрузка страницы, проверка заморозки и отображение данных
        /// </summary>
        private void ProfilePage_Loaded(object sender, RoutedEventArgs e)
        {
            var user = UserData.CurrentUser;

            if (user.Roles?.RoleName == "Читатель")
                authorRequestButton.Visibility = Visibility.Visible;
            else
                authorRequestButton.Visibility = Visibility.Collapsed;

            if (user.IsFrozen)
            {
                string reason = "причина не указана";

                var lastComplaint = bd.Context.Complaints
                    .Where(c =>
                        c.TargetTypeId == 3 &&
                        c.IsConfirmed == true &&
                        c.Books.AuthorId == user.Id)
                    .OrderByDescending(c => c.CreatedAt)
                    .FirstOrDefault();

                if (lastComplaint != null &&
                    lastComplaint.ComplaintReasons != null)
                {
                    reason = lastComplaint.ComplaintReasons.Name;
                }

                var result = MessageBox.Show(
                    $"ваш аккаунт заморожен.\nпричина: {reason}\n\nхотите подать заявку на разморозку?",
                    "заморожен",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    var request = new UnfreezeApplications
                    {
                        UserId = user.Id,
                        Reason = "оспаривание заморозки аккаунта",
                        StatusId = 1,
                        CreatedAt = DateTime.Now,
                        BookId = null
                    };

                    bd.Context.UnfreezeApplications.Add(request);
                    bd.Context.SaveChanges();

                    MessageBox.Show("заявка на разморозку отправлена");
                }

                var mainWindow = Application.Current.MainWindow as MainWindow;
                mainWindow?.MainFrame.Navigate(new Page3Main());

                return;
            }

            DataContext = user;

            var reviews = bd.Context.Reviews
                .Where(r => r.UserId == user.Id)
                .Include("Books")
                .OrderByDescending(r => r.CreatedAt)
                .ToList();

            reviewsListBox.ItemsSource = reviews;
        }

        /// <summary>
        /// смена пароля пользователя
        /// </summary>
        private void changePasswordButtonClick(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;

            if (button == null) return;

            var user = button.DataContext as Users;

            if (user == null) return;

            var window = new Window7ChangePassword(user);

            window.ShowDialog();
        }

        /// <summary>
        /// подача заявки на роль автора
        /// </summary>
        private void authorRequestButtonClick(object sender, RoutedEventArgs e)
        {
            var user = UserData.CurrentUser;

            bool alreadyRequested =
                bd.Context.AuthorApplications.Any(a => a.UserId == user.Id);

            if (alreadyRequested)
            {
                MessageBox.Show("вы уже подавали заявку на роль автора");
                return;
            }

            var result = MessageBox.Show(
                "подать заявку на получение роли «автор»?",
                "подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var request = new AuthorApplications
                    {
                        UserId = user.Id,
                        StatusId = 1,
                        CreatedAt = DateTime.Now
                    };

                    bd.Context.AuthorApplications.Add(request);

                    bd.Context.SaveChanges();

                    MessageBox.Show("заявка принята");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"ошибка: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// переход к книге по клику на отзыв
        /// </summary>
        private void reviewBorderMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var border = sender as Border;

            if (border == null) return;

            var review = border.DataContext as Reviews;

            if (review == null) return;

            if (review.IsFrozen)
            {
                MessageBox.Show(
                    "этот отзыв заморожен и недоступен для просмотра",
                    "доступ ограничен",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                return;
            }

            if (review.Books != null)
            {
                var mainWindow = Application.Current.MainWindow as MainWindow;

                mainWindow?.MainFrame.Navigate(
                    new Page9BookInfo(review.Books));
            }
        }
    }
}
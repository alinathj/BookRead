using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace BookRead.Pages.Profile
{
    /// <summary>
    /// страница профиля
    /// </summary>
    public partial class Page6UserProfile : Page
    {
        public Page6UserProfile()
        {
            InitializeComponent();

            Loaded += LoadProfilePage;
        }

        // загружаем профиль
        private void LoadProfilePage(object sender, RoutedEventArgs e)
        {
            Users currentUser = UserData.CurrentUser;

            if (currentUser.Roles?.RoleName == "Читатель")
            {
                BtnBecomeAuthor.Visibility = Visibility.Visible;
            }
            else
            {
                BtnBecomeAuthor.Visibility = Visibility.Collapsed;
            }

            if (currentUser.IsFrozen)
            {
                string freezeReason = "причина не указана";

                var lastComplaint = bd.Context.Complaints
                    .Where(x =>
                        x.TargetTypeId == 3 &&
                        x.IsConfirmed == true &&
                        x.Books.AuthorId == currentUser.Id)
                    .OrderByDescending(x => x.CreatedAt)
                    .FirstOrDefault();

                if (lastComplaint != null &&
                    lastComplaint.ComplaintReasons != null)
                {
                    freezeReason =
                        lastComplaint.ComplaintReasons.Name;
                }

                MessageBoxResult result =
                    MessageBox.Show(
                        $"аккаунт заморожен\n\nпричина: {freezeReason}\n\nотправить заявку на разморозку?",
                        "блокировка",
                        MessageBoxButton.YesNo);

                if (result == MessageBoxResult.Yes)
                {
                    UnfreezeApplications request =
                        new UnfreezeApplications()
                        {
                            UserId = currentUser.Id,
                            Reason = "оспаривание блокировки",
                            StatusId = 1,
                            CreatedAt = DateTime.Now,
                            BookId = null
                        };

                    bd.Context.UnfreezeApplications.Add(request);

                    bd.Context.SaveChanges();

                    MessageBox.Show("заявка отправлена");
                }

                MainWindow main =
                    Application.Current.MainWindow as MainWindow;

                main.MainFrame.Navigate(new MainPage());

                return;
            }

            DataContext = currentUser;

            ListUserReviews.ItemsSource =
                bd.Context.Reviews
                .Where(x => x.UserId == currentUser.Id)
                .Include("Books")
                .OrderByDescending(x => x.CreatedAt)
                .ToList();
        }

        // меняем пароль
        private void ChangeUserPassword(object sender, RoutedEventArgs e)
        {
            ChangePasswordWindow passwordWindow =
                new ChangePasswordWindow(UserData.CurrentUser);

            passwordWindow.ShowDialog();
        }

        // заявка на автора
        private void SendAuthorRequest(object sender, RoutedEventArgs e)
        {
            Users currentUser = UserData.CurrentUser;

            bool hasRequest =
                bd.Context.AuthorApplications
                .Any(x => x.UserId == currentUser.Id);

            if (hasRequest)
            {
                MessageBox.Show("заявка уже отправлена");

                return;
            }

            MessageBoxResult result =
                MessageBox.Show(
                    "отправить заявку на автора?",
                    "подтверждение",
                    MessageBoxButton.YesNo);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    AuthorApplications request =
                        new AuthorApplications()
                        {
                            UserId = currentUser.Id,
                            StatusId = 1,
                            CreatedAt = DateTime.Now
                        };

                    bd.Context.AuthorApplications.Add(request);

                    bd.Context.SaveChanges();

                    MessageBox.Show("заявка отправлена");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        // открываем книгу
        private void OpenReviewBook(object sender, MouseButtonEventArgs e)
        {
            Border border = sender as Border;

            Reviews currentReview =
                border.DataContext as Reviews;

            if (currentReview == null)
                return;

            if (currentReview.IsFrozen)
            {
                MessageBox.Show("отзыв заморожен");

                return;
            }

            if (currentReview.Books != null)
            {
                MainWindow main =
                    Application.Current.MainWindow as MainWindow;

                main.MainFrame.Navigate(
                    new Page4Book(currentReview.Books));
            }
        }
    }
}
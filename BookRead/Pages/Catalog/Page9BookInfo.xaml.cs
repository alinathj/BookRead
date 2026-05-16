using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BookRead.Views;

namespace BookRead.Pages.Catalog
{
    /// <summary>
    /// страница подробной информации о книге
    /// </summary>
    public partial class Page9BookInfo : Page
    {
        private Books currentBook;
        private List<ComplaintTargetTypes> complaintTargetTypes;

        /// <summary>
        /// конструктор страницы, принимает объект книги
        /// </summary>
        public Page9BookInfo(Books book)
        {
            InitializeComponent();
            currentBook = book;
            DataContext = currentBook;

            double avgRating = currentBook.Reviews.Any() ? currentBook.Reviews.Average(r => r.Rating) : 0;
            ratingTextBlock.Text = avgRating.ToString("0");

            complaintTargetTypes = bd.Context.ComplaintTargetTypes.ToList();
            loadReviews();

            if (UserData.CurrentUser.Roles != null && UserData.CurrentUser.Roles.RoleName == "Администратор")
            {
                freezeBookButton.Visibility = Visibility.Visible;
            }
        }

        /// <summary>
        /// загрузка незамороженных отзывов к книге
        /// </summary>
        private void loadReviews()
        {
            reviewsItemsControl.Items.Clear();
            var reviews = bd.Context.Reviews
                .Where(r => r.BookId == currentBook.Id && !r.IsFrozen)
                .Include("Users")
                .ToList();
            foreach (var review in reviews)
            {
                reviewsItemsControl.Items.Add(review);
            }
        }

        /// <summary>
        /// отображение кнопки заморозки отзыва для администратора
        /// </summary>
        private void freezeReviewButtonLoaded(object sender, RoutedEventArgs e)
        {
            if (UserData.CurrentUser?.Roles?.RoleName == "Администратор")
                ((Button)sender).Visibility = Visibility.Visible;
        }

        /// <summary>
        /// открытие окна чтения текста книги
        /// </summary>
        private void readBookButtonClick(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(currentBook.Content))
            {
                var window = new Window2BookRead(currentBook.Content);
                window.Owner = Window.GetWindow(this);
                window.Show();
            }
        }

        /// <summary>
        /// добавление книги в список чтения
        /// </summary>
        private void addToListButtonClick(object sender, RoutedEventArgs e)
        {
            var window = new Window4MoveBook(currentBook);
            window.Owner = Window.GetWindow(this);
            window.ShowDialog();
        }

        /// <summary>
        /// подача жалобы на книгу
        /// </summary>
        private void complainBookButtonClick(object sender, RoutedEventArgs e)
        {
            var window = new Window6Complaint(1, currentBook.Title, currentBook.Id);
            window.Owner = Window.GetWindow(this);
            window.ShowDialog();
        }

        /// <summary>
        /// подача жалобы на отзыв
        /// </summary>
        private void complainReviewButtonClick(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
            if (button.Tag != null)
            {
                int reviewId = Convert.ToInt32(button.Tag);
                var window = new Window6Complaint(2, $"отзыв #{reviewId}", currentBook.Id, reviewId);
                window.Owner = Window.GetWindow(this);
                window.ShowDialog();
            }
        }

        /// <summary>
        /// подача жалобы на автора
        /// </summary>
        private void complainAuthorButtonClick(object sender, RoutedEventArgs e)
        {
            string authorName = currentBook.Users?.DisplayName ?? "автор";
            var window = new Window6Complaint(3, authorName, currentBook.Id);
            window.Owner = Window.GetWindow(this);
            window.ShowDialog();
        }

        /// <summary>
        /// отправка нового отзыва
        /// </summary>
        private void submitReviewButtonClick(object sender, RoutedEventArgs e)
        {
            string text = newReviewTextBox.Text.Trim();
            if (text == "")
            {
                MessageBox.Show("введите текст отзыва");
                return;
            }

            var selectedItem = (ComboBoxItem)ratingComboBox.SelectedItem;
            int rating = int.Parse(selectedItem.Content.ToString());

            var newReview = new Reviews
            {
                BookId = currentBook.Id,
                UserId = UserData.CurrentUser.Id,
                Text = text,
                Rating = rating,
                CreatedAt = DateTime.Now,
                IsFrozen = false
            };
            bd.Context.Reviews.Add(newReview);
            bd.Context.SaveChanges();

            newReviewTextBox.Clear();
            ratingComboBox.SelectedIndex = 7;
            loadReviews();
            updateAverageRating();
        }

        /// <summary>
        /// обновление среднего рейтинга книги
        /// </summary>
        private void updateAverageRating()
        {
            double avgRating = 0;
            if (currentBook.Reviews.Count > 0)
            {
                double sum = 0;
                foreach (var review in currentBook.Reviews)
                {
                    sum += review.Rating;
                }
                avgRating = sum / currentBook.Reviews.Count;
            }
            ratingTextBlock.Text = Math.Round(avgRating).ToString();
        }

        /// <summary>
        /// заморозка книги (только для администратора)
        /// </summary>
        private void freezeBookButtonClick(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show($"заморозить книгу «{currentBook.Title}»?", "подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                currentBook.IsFrozen = true;
                bd.Context.SaveChanges();
                MessageBox.Show("книга заморожена");
            }
        }

        /// <summary>
        /// заморозка отзыва (только для администратора)
        /// </summary>
        private void freezeReviewButtonClick(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
            int reviewId = (int)button.Tag;
            var review = bd.Context.Reviews.FirstOrDefault(r => r.Id == reviewId);
            if (review == null)
            {
                MessageBox.Show("отзыв не найден");
                return;
            }
            if (review.IsFrozen)
            {
                MessageBox.Show("этот отзыв уже заморожен");
                return;
            }
            var result = MessageBox.Show("заморозить этот отзыв?", "подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                review.IsFrozen = true;
                bd.Context.SaveChanges();
                loadReviews();
            }
        }

        /// <summary>
        /// возврат на предыдущую страницу
        /// </summary>
        private void backButtonClick(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }
    }
}
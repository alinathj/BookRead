using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using BookRead.Views;

namespace BookRead.Pages
{
    // страница книги
    public partial class Page9BookInfo : Page
    {
        private Books _currentBook;
        private List<ComplaintTargetTypes> _targetTypes;

        public Page9BookInfo(Books book)
        {
            InitializeComponent();

            _currentBook = book;

            DataContext = _currentBook;

            double averageRating = _currentBook.Reviews.Any()
                ? _currentBook.Reviews.Average(x => x.Rating)
                : 0;

            TbBookRating.Text = averageRating.ToString("0");

            _targetTypes = bd.Context.ComplaintTargetTypes.ToList();

            LoadBookReviews();

            if (UserData.CurrentUser.Roles != null)
            {
                if (UserData.CurrentUser.Roles.RoleName == "Администратор")
                {
                    BtnFreezeBook.Visibility = Visibility.Visible;
                }
            }
        }

        // загрузка отзывов
        private void LoadBookReviews()
        {
            IcReviews.Items.Clear();

            var reviewList = bd.Context.Reviews
                .Where(x => x.BookId == _currentBook.Id && !x.IsFrozen)
                .Include("Users")
                .ToList();

            foreach (var item in reviewList)
            {
                IcReviews.Items.Add(item);
            }
        }

        // отображение кнопки
        private void BtnFreezeReview_Loaded(object sender, RoutedEventArgs e)
        {
            if (UserData.CurrentUser?.Roles?.RoleName == "Администратор")
            {
                ((Button)sender).Visibility = Visibility.Visible;
            }
        }

        // чтение книги
        private void BtnOpenBook_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(_currentBook.Content))
            {
                Window2BookRead window = new Window2BookRead(_currentBook.Content);

                window.Owner = Window.GetWindow(this);

                window.Show();
            }
        }

        // добавление книги
        private void BtnMoveBook_Click(object sender, RoutedEventArgs e)
        {
            Window4MoveBook window = new Window4MoveBook(_currentBook);

            window.Owner = Window.GetWindow(this);

            window.ShowDialog();
        }

        // жалоба на книгу
        private void BtnBookComplaint_Click(object sender, RoutedEventArgs e)
        {
            Window6Complaint window = new Window6Complaint(
                1,
                _currentBook.Title,
                _currentBook.Id);

            window.Owner = Window.GetWindow(this);

            window.ShowDialog();
        }

        // жалоба на отзыв
        private void BtnReviewComplaint_Click(object sender, RoutedEventArgs e)
        {
            Button currentButton = (Button)sender;

            if (currentButton.Tag != null)
            {
                int reviewId = Convert.ToInt32(currentButton.Tag);

                Window6Complaint window = new Window6Complaint(
                    2,
                    $"отзыв #{reviewId}",
                    _currentBook.Id);

                window.Owner = Window.GetWindow(this);

                window.ShowDialog();
            }
        }

        // жалоба на автора
        private void BtnAuthorComplaint_Click(object sender, RoutedEventArgs e)
        {
            string authorName = "автор";

            if (_currentBook.Users != null &&
                _currentBook.Users.DisplayName != null)
            {
                authorName = _currentBook.Users.DisplayName;
            }

            Window6Complaint window = new Window6Complaint(
                3,
                authorName,
                _currentBook.Id);

            window.Owner = Window.GetWindow(this);

            window.ShowDialog();
        }

        // отправка отзыва
        private void BtnSendReview_Click(object sender, RoutedEventArgs e)
        {
            string reviewText = TbReviewText.Text.Trim();

            if (reviewText == "")
            {
                MessageBox.Show("введите отзыв");
                return;
            }

            ComboBoxItem currentItem =
                (ComboBoxItem)CbReviewRating.SelectedItem;

            int reviewRating =
                int.Parse(currentItem.Content.ToString());

            Reviews newReview = new Reviews()
            {
                BookId = _currentBook.Id,
                UserId = UserData.CurrentUser.Id,
                Text = reviewText,
                Rating = reviewRating,
                CreatedAt = DateTime.Now,
                IsFrozen = false
            };

            bd.Context.Reviews.Add(newReview);

            bd.Context.SaveChanges();

            TbReviewText.Clear();

            CbReviewRating.SelectedIndex = 7;

            LoadBookReviews();

            UpdateBookRating();
        }

        // обновление рейтинга
        private void UpdateBookRating()
        {
            double average = 0;

            if (_currentBook.Reviews.Count > 0)
            {
                double total = 0;

                foreach (var item in _currentBook.Reviews)
                {
                    total += item.Rating;
                }

                average = total / _currentBook.Reviews.Count;
            }

            TbBookRating.Text =
                Math.Round(average).ToString();
        }

        // заморозка книги
        private void BtnFreezeBook_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show(
                $"заморозить книгу «{_currentBook.Title}»?",
                "подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                _currentBook.IsFrozen = true;

                bd.Context.SaveChanges();

                MessageBox.Show("книга заморожена");
            }
        }

        // заморозка отзыва
        private void BtnFreezeReview_Click(object sender, RoutedEventArgs e)
        {
            Button currentButton = (Button)sender;

            int reviewId = (int)currentButton.Tag;

            var currentReview = bd.Context.Reviews
                .FirstOrDefault(x => x.Id == reviewId);

            if (currentReview == null)
            {
                MessageBox.Show("отзыв не найден");
                return;
            }

            if (currentReview.IsFrozen)
            {
                MessageBox.Show("отзыв уже заморожен");
                return;
            }

            MessageBoxResult result = MessageBox.Show(
                "заморозить отзыв?",
                "подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                currentReview.IsFrozen = true;

                bd.Context.SaveChanges();

                LoadBookReviews();
            }
        }

        // возврат назад
        private void BtnBackPage_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }
    }
}
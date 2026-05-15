using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace BookRead.Views
{
    /// <summary>
    /// окно сохранения книги
    /// </summary>
    public partial class Window3SaveBook : Window
    {
        private Books CurrentBook;

        private StatusBooks SelectedBookStatus;

        public Window3SaveBook(Books book)
        {
            InitializeComponent();

            CurrentBook = book;

            DataContext = CurrentBook;

            ListStatuses.ItemsSource =
                bd.Context.StatusBooks.ToList();
        }

        // выбираем статус
        private void ChooseStatus(object sender, RoutedEventArgs e)
        {
            SelectedBookStatus =
                ((RadioButton)sender).DataContext as StatusBooks;
        }

        // сохраняем книгу
        private void SaveBookToList(object sender, RoutedEventArgs e)
        {
            if (SelectedBookStatus == null)
            {
                MessageBox.Show("выберите статус");

                return;
            }

            bool hasBook = bd.Context.ReadingLists.Any(x =>
                x.UserId == UserData.CurrentUser.Id &&
                x.BookId == CurrentBook.Id);

            if (hasBook)
            {
                MessageBox.Show("книга уже добавлена");

                DialogResult = false;

                Close();

                return;
            }

            try
            {
                bd.Context.ReadingLists.Add(new ReadingLists()
                {
                    UserId = UserData.CurrentUser.Id,
                    BookId = CurrentBook.Id,
                    StatusId = SelectedBookStatus.Id,
                    UpdatedAt = DateTime.Now
                });

                bd.Context.SaveChanges();

                MessageBox.Show("книга сохранена");

                DialogResult = true;

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
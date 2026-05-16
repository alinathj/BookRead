using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace BookRead.Views
{
    /// <summary>
    /// окно добавления книги в список чтения с выбором статуса
    /// </summary>
    public partial class Window4MoveBook : Window
    {
        private Books currentBook;
        private StatusBooks selectedStatus;

        /// <summary>
        /// конструктор окна добавления книги в список
        /// </summary>
        public Window4MoveBook(Books book)
        {
            InitializeComponent();
            currentBook = book;
            DataContext = currentBook;
            statusListBox.ItemsSource = bd.Context.StatusBooks.ToList();
        }

        /// <summary>
        /// выбор статуса из списка
        /// </summary>
        private void statusRadioButtonChecked(object sender, RoutedEventArgs e)
        {
            selectedStatus = ((RadioButton)sender).DataContext as StatusBooks;
        }

        /// <summary>
        /// сохранение книги в список с выбранным статусом
        /// </summary>
        private void addToListButtonClick(object sender, RoutedEventArgs e)
        {
            if (selectedStatus == null)
            {
                MessageBox.Show("выберите статус");
                return;
            }

            if (bd.Context.ReadingLists.Any(r => r.UserId == UserData.CurrentUser.Id && r.BookId == currentBook.Id))
            {
                MessageBox.Show("эта книга уже есть в вашем списке");
                this.DialogResult = false;
                this.Close();
                return;
            }

            try
            {
                bd.Context.ReadingLists.Add(new ReadingLists
                {
                    UserId = UserData.CurrentUser.Id,
                    BookId = currentBook.Id,
                    StatusId = selectedStatus.Id,
                    UpdatedAt = DateTime.Now
                });
                bd.Context.SaveChanges();
                MessageBox.Show("книга успешно сохранена");
                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"ошибка сохранения: {ex.Message}");
            }
        }
    }
}
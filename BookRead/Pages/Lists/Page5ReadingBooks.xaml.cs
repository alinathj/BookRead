using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BookRead.Pages.Catalog;
using BookRead.Views;

namespace BookRead.Pages.Lists
{
    /// <summary>
    /// страница списков чтения пользователя
    /// </summary>
    public partial class Page5ReadingBooks : Page
    {
        private List<ReadingLists> allUserBooks;
        private List<StatusBooks> statuses;
        private List<Genres> genres;

        /// <summary>
        /// конструктор страницы списков
        /// </summary>
        public Page5ReadingBooks()
        {
            InitializeComponent();
            loadData();
        }

        /// <summary>
        /// загрузка книг пользователя, статусов и жанров из базы данных
        /// </summary>
        private void loadData()
        {
            int userId = UserData.CurrentUser.Id;
            allUserBooks = bd.Context.ReadingLists
                .Where(r => r.UserId == userId)
                .Include("Books.Users")
                .ToList();

            statuses = bd.Context.StatusBooks.ToList();
            statuses.Insert(0, new StatusBooks { Id = 0, Name = "все" });
            statusListBox.ItemsSource = statuses;
            statusListBox.SelectedIndex = 0;

            genres = bd.Context.Genres.ToList();
            genres.Insert(0, new Genres { Id = 0, Name = "все жанры" });
            genreComboBox.ItemsSource = genres;
            genreComboBox.DisplayMemberPath = "Name";
            genreComboBox.SelectedIndex = 0;
        }

        private void genreComboBoxSelectionChanged(object sender, SelectionChangedEventArgs e) => updateList();
        private void statusListBoxSelectionChanged(object sender, SelectionChangedEventArgs e) => updateList();
        private void searchTextBoxTextChanged(object sender, TextChangedEventArgs e) => updateList();
        private void sortComboBoxSelectionChanged(object sender, SelectionChangedEventArgs e) => updateList();

        /// <summary>
        /// обновление списка книг с учётом фильтров и сортировки
        /// </summary>
        private void updateList()
        {
            if (allUserBooks == null) return;
            var filtered = allUserBooks.AsEnumerable();

            if (statusListBox.SelectedItem is StatusBooks selectedStatus && selectedStatus.Id != 0)
                filtered = filtered.Where(r => r.StatusId == selectedStatus.Id);

            string text = searchTextBox.Text.ToLower();
            if (!string.IsNullOrWhiteSpace(text))
                filtered = filtered.Where(r => r.Books.Title.ToLower().Contains(text) || r.Books.Users.DisplayName.ToLower().Contains(text));

            if (genreComboBox.SelectedItem is Genres selectedGenre && selectedGenre.Id != 0)
                filtered = filtered.Where(r => r.Books.BookGenres.Any(bg => bg.GenreId == selectedGenre.Id));

            switch (sortComboBox.SelectedIndex)
            {
                case 1:
                    filtered = filtered.OrderBy(r => r.Books.Title);
                    break;
                case 2:
                    filtered = filtered.OrderByDescending(r => r.Books.Reviews.Any() ? r.Books.Reviews.Average(rev => rev.Rating) : 0);
                    break;
            }

            booksListBox.ItemsSource = filtered.ToList();
        }

        /// <summary>
        /// перемещение книги в другой статус
        /// </summary>
        private void moveButtonClick(object sender, RoutedEventArgs e)
        {
            if (((Button)sender).DataContext is ReadingLists selectedEntry)
            {
                var window = new Window4MoveBook(selectedEntry.Books);
                window.Owner = Window.GetWindow(this);
                window.ShowDialog();
                updateList();
            }
        }

        /// <summary>
        /// переход на страницу книги по двойному клику
        /// </summary>
        private void booksListBoxMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (booksListBox.SelectedItem is ReadingLists entry)
            {
                var mainWindow = Application.Current.MainWindow as MainWindow;
                mainWindow?.MainFrame.Navigate(new Page9BookInfo(entry.Books));
            }
        }
    }
}
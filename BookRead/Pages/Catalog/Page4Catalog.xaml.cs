using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BookRead.Views;

namespace BookRead.Pages.Catalog
{
    /// <summary>
    /// страница каталога книг с поиском, фильтрацией и сортировкой
    /// </summary>
    public partial class Page4Catalog : Page
    {
        private List<Books> allBooks;

        /// <summary>
        /// конструктор страницы каталога
        /// </summary>
        public Page4Catalog()
        {
            InitializeComponent();
            loadData();
        }

        /// <summary>
        /// загрузка книг и жанров из базы данных
        /// </summary>
        private void loadData()
        {
            allBooks = bd.Context.Books.Where(b => !b.IsFrozen).ToList();
            booksListBox.ItemsSource = allBooks;

            var genres = bd.Context.Genres.ToList();
            genres.Insert(0, new Genres { Id = 0, Name = "все жанры" });
            genreComboBox.ItemsSource = genres;
            genreComboBox.SelectedIndex = 0;
        }

        private void searchTextBoxTextChanged(object sender, TextChangedEventArgs e) => applyFilters();
        private void sortComboBoxSelectionChanged(object sender, SelectionChangedEventArgs e) => applyFilters();
        private void genreComboBoxSelectionChanged(object sender, SelectionChangedEventArgs e) => applyFilters();

        /// <summary>
        /// применение фильтров поиска, жанра и сортировки
        /// </summary>
        private void applyFilters()
        {
            if (allBooks == null) return;
            var filtered = allBooks.AsEnumerable();

            string text = searchTextBox.Text.ToLower();
            if (!string.IsNullOrWhiteSpace(text))
                filtered = filtered.Where(b => b.Title.ToLower().Contains(text) || b.Users.DisplayName.ToLower().Contains(text));

            if (genreComboBox.SelectedItem is Genres genre && genre.Id != 0)
                filtered = filtered.Where(b => b.BookGenres.Any(bg => bg.GenreId == genre.Id));

            switch (sortComboBox.SelectedIndex)
            {
                case 1:
                    filtered = filtered.OrderBy(b => b.Title);
                    break;
                case 2:
                    filtered = filtered.OrderByDescending(b => b.Reviews.Any() ? b.Reviews.Average(r => r.Rating) : 0);
                    break;
            }

            booksListBox.ItemsSource = filtered.ToList();
        }

        /// <summary>
        /// переход на страницу подробной информации о книге по двойному клику
        /// </summary>
        private void booksListBoxMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (booksListBox.SelectedItem is Books selectedBook)
            {
                var mainWindow = Application.Current.MainWindow as MainWindow;
                mainWindow?.MainFrame.Navigate(new Page9BookInfo(selectedBook));
            }
        }

        /// <summary>
        /// добавление книги в список чтения
        /// </summary>
        private void addToListButtonClick(object sender, RoutedEventArgs e)
        {
            if (((Button)sender).DataContext is Books selectedBook)
            {
                var window = new Window4MoveBook(selectedBook);
                window.Owner = Window.GetWindow(this);
                window.ShowDialog();
            }
        }
    }
}
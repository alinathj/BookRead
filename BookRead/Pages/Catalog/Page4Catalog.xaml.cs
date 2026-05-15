using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BookRead.Views;

namespace BookRead.Pages
{
    // страница каталога
    public partial class Page4Catalog : Page
    {
        private List<Books> _bookCollection;

        public Page4Catalog()
        {
            InitializeComponent();

            LoadBooksData();
        }

        // загрузка данных
        private void LoadBooksData()
        {
            _bookCollection = bd.Context.Books
                .Where(x => !x.IsFrozen)
                .ToList();

            LvBooks.ItemsSource = _bookCollection;

            var genreList = bd.Context.Genres.ToList();

            genreList.Insert(0, new Genres()
            {
                Id = 0,
                Name = "все жанры"
            });

            CbGenre.ItemsSource = genreList;
            CbGenre.SelectedIndex = 0;
        }

        private void TbSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateBooks();
        }

        private void CbSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateBooks();
        }

        private void CbGenre_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateBooks();
        }

        // обновление списка
        private void UpdateBooks()
        {
            if (_bookCollection == null)
                return;

            var currentBooks = _bookCollection.AsEnumerable();

            string searchText = TbSearch.Text.ToLower();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                currentBooks = currentBooks.Where(x =>
                    x.Title.ToLower().Contains(searchText) ||
                    x.Users.DisplayName.ToLower().Contains(searchText));
            }

            if (CbGenre.SelectedItem is Genres selectedGenre && selectedGenre.Id != 0)
            {
                currentBooks = currentBooks.Where(x =>
                    x.BookGenres.Any(g => g.GenreId == selectedGenre.Id));
            }

            switch (CbSort.SelectedIndex)
            {
                case 1:
                    currentBooks = currentBooks.OrderBy(x => x.Title);
                    break;

                case 2:
                    currentBooks = currentBooks.OrderByDescending(x =>
                        x.Reviews.Any()
                        ? x.Reviews.Average(r => r.Rating)
                        : 0);
                    break;
            }

            LvBooks.ItemsSource = currentBooks.ToList();
        }

        // открытие книги
        private void LvBooks_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (LvBooks.SelectedItem is Books selectedBook)
            {
                var currentWindow = Application.Current.MainWindow as MainWindow;

                currentWindow?.MainFrame.Navigate(new Page9BookInfo(selectedBook));
            }
        }

        // добавление книги
        private void BtnAddBook_Click(object sender, RoutedEventArgs e)
        {
            if (((Button)sender).DataContext is Books selectedBook)
            {
                Window4MoveBook window = new Window4MoveBook(selectedBook);

                window.Owner = Window.GetWindow(this);

                window.ShowDialog();
            }
        }
    }
}
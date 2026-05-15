using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace BookRead.Pages.Lists
{
    /// <summary>
    /// страница списков книг
    /// </summary>
    public partial class Page5ReadingBooks : Page
    {
        private List<ReadingLists> UserBooks;

        private List<StatusBooks> StatusList;

        private List<Genres> GenreList;

        public Page5ReadingBooks()
        {
            InitializeComponent();

            GetData();
        }

        // загружаем данные
        private void GetData()
        {
            int currentUser = UserData.CurrentUser.Id;

            UserBooks = bd.Context.ReadingLists
                .Where(x => x.UserId == currentUser)
                .Include("Books.Users")
                .ToList();

            StatusList = bd.Context.StatusBooks.ToList();

            StatusList.Insert(0, new StatusBooks()
            {
                Id = 0,
                Name = "Все"
            });

            ListStatusBooks.ItemsSource = StatusList;

            ListStatusBooks.SelectedIndex = 0;

            GenreList = bd.Context.Genres.ToList();

            GenreList.Insert(0, new Genres()
            {
                Id = 0,
                Name = "Все жанры"
            });

            ComboGenres.ItemsSource = GenreList;

            ComboGenres.SelectedIndex = 0;

            UpdateBooks();
        }

        // обновляем список
        private void UpdateBooks()
        {
            if (UserBooks == null)
                return;

            var currentBooks = UserBooks.AsEnumerable();

            if (ListStatusBooks.SelectedItem is StatusBooks status &&
                status.Id != 0)
            {
                currentBooks = currentBooks
                    .Where(x => x.StatusId == status.Id);
            }

            string search = TxtFindBook.Text.ToLower();

            if (!string.IsNullOrWhiteSpace(search))
            {
                currentBooks = currentBooks.Where(x =>
                    x.Books.Title.ToLower().Contains(search) ||
                    x.Books.Users.DisplayName.ToLower().Contains(search));
            }

            if (ComboGenres.SelectedItem is Genres genre &&
                genre.Id != 0)
            {
                currentBooks = currentBooks.Where(x =>
                    x.Books.BookGenres.Any(g =>
                        g.GenreId == genre.Id));
            }

            switch (ComboSort.SelectedIndex)
            {
                case 1:

                    currentBooks = currentBooks
                        .OrderBy(x => x.Books.Title);

                    break;

                case 2:

                    currentBooks = currentBooks
                        .OrderByDescending(x =>
                            x.Books.Reviews.Any()
                            ? x.Books.Reviews.Average(r => r.Rating)
                            : 0);

                    break;
            }

            ListBooks.ItemsSource = currentBooks.ToList();
        }

        // поиск
        private void SearchBookText(object sender, TextChangedEventArgs e)
        {
            UpdateBooks();
        }

        // сортировка
        private void ChangeSortBooks(object sender, SelectionChangedEventArgs e)
        {
            UpdateBooks();
        }

        // жанры
        private void ChooseGenre(object sender, SelectionChangedEventArgs e)
        {
            UpdateBooks();
        }

        // статус
        private void SelectStatusBook(object sender, SelectionChangedEventArgs e)
        {
            UpdateBooks();
        }

        // меняем статус
        private void MoveBookStatus(object sender, RoutedEventArgs e)
        {
            if (((Button)sender).DataContext is ReadingLists currentBook)
            {
                Window4MoveBook moveWindow =
                    new Window4MoveBook(currentBook);

                moveWindow.Owner = Window.GetWindow(this);

                moveWindow.ShowDialog();

                UpdateBooks();
            }
        }

        // открываем книгу
        private void OpenBookPage(object sender, MouseButtonEventArgs e)
        {
            if (ListBooks.SelectedItem is ReadingLists book)
            {
                MainWindow main =
                    Application.Current.MainWindow as MainWindow;

                main.MainFrame.Navigate(
                    new Page4Book(book.Books));
            }
        }
    }
}
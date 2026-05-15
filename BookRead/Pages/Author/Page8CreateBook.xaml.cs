using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace BookRead.Pages.Author
{
    /// <summary>
    /// страница добавления книги
    /// </summary>
    public partial class Page8CreateBook : Page
    {
        private List<Genres> AddedGenres;
        private List<Genres> FreeGenres;

        public Page8CreateBook()
        {
            InitializeComponent();

            AddedGenres = new List<Genres>();

            UpdateGenreList();
        }

        // обновляем жанры
        private void UpdateGenreList()
        {
            var genreList = bd.Context.Genres.OrderBy(x => x.Name).ToList();

            FreeGenres = genreList
                .Where(x => !AddedGenres.Any(g => g.Id == x.Id))
                .ToList();

            ComboGenres.ItemsSource = FreeGenres;
            ComboGenres.SelectedIndex = FreeGenres.Any() ? 0 : -1;

            ListGenres.ItemsSource = AddedGenres.ToList();
        }

        // добавляем жанр
        private void AddGenreBook(object sender, RoutedEventArgs e)
        {
            if (ComboGenres.SelectedItem is Genres selectedGenre)
            {
                if (AddedGenres.Any(x => x.Id == selectedGenre.Id))
                {
                    MessageBox.Show("жанр уже добавлен");

                    return;
                }

                AddedGenres.Add(selectedGenre);

                UpdateGenreList();
            }
        }

        // удаляем жанр
        private void DeleteGenreBook(object sender, RoutedEventArgs e)
        {
            var currentBtn = (Button)sender;

            var currentGenre = currentBtn.DataContext as Genres;

            if (currentGenre == null)
                return;

            AddedGenres.Remove(currentGenre);

            UpdateGenreList();
        }

        // создаем книгу
        private void SaveNewBook(object sender, RoutedEventArgs e)
        {
            string image = TxtImage.Text.Trim();
            string title = TxtBookName.Text.Trim();
            string description = TxtInfo.Text.Trim();
            string textBook = TxtBookText.Text.Trim();

            if (string.IsNullOrWhiteSpace(image) ||
                string.IsNullOrWhiteSpace(title) ||
                string.IsNullOrWhiteSpace(description) ||
                string.IsNullOrWhiteSpace(textBook))
            {
                MessageBox.Show("заполните все поля");

                return;
            }

            try
            {
                Books newBook = new Books()
                {
                    CoverPath = image,
                    Title = title,
                    Description = description,
                    Content = textBook,
                    AuthorId = UserData.CurrentUser.Id,
                    IsFrozen = false
                };

                bd.Context.Books.Add(newBook);

                bd.Context.SaveChanges();

                if (AddedGenres.Any())
                {
                    int lastId = bd.Context.BookGenres.Any()
                        ? bd.Context.BookGenres.Max(x => x.Id)
                        : 0;

                    foreach (var item in AddedGenres)
                    {
                        lastId++;

                        bd.Context.BookGenres.Add(new BookGenres()
                        {
                            Id = lastId,
                            BookId = newBook.Id,
                            GenreId = item.Id
                        });
                    }

                    bd.Context.SaveChanges();
                }

                MessageBox.Show("книга добавлена");

                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
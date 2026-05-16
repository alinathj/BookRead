using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace BookRead.Pages.Author
{
    /// <summary>
    /// страница добавления новой книги
    /// </summary>
    public partial class Page8CreateBook : Page
    {
        private List<Genres> selectedGenres;
        private List<Genres> availableGenres;

        /// <summary>
        /// конструктор страницы добавления книги
        /// </summary>
        public Page8CreateBook()
        {
            InitializeComponent();
            selectedGenres = new List<Genres>();
            refreshGenres();
        }

        /// <summary>
        /// обновление списков доступных и выбранных жанров
        /// </summary>
        private void refreshGenres()
        {
            var allGenres = bd.Context.Genres.OrderBy(g => g.Name).ToList();
            availableGenres = allGenres.Where(g => !selectedGenres.Any(sg => sg.Id == g.Id)).ToList();
            genreComboBox.ItemsSource = availableGenres;
            genreComboBox.SelectedIndex = availableGenres.Any() ? 0 : -1;
            genresListBox.ItemsSource = selectedGenres.ToList();
        }

        /// <summary>
        /// добавление жанра к книге
        /// </summary>
        private void addGenreButtonClick(object sender, RoutedEventArgs e)
        {
            if (genreComboBox.SelectedItem is Genres selectedGenre)
            {
                if (selectedGenres.Any(g => g.Id == selectedGenre.Id))
                {
                    MessageBox.Show("этот жанр уже выбран");
                    return;
                }
                selectedGenres.Add(selectedGenre);
                refreshGenres();
            }
        }

        /// <summary>
        /// удаление жанра из списка выбранных
        /// </summary>
        private void deleteGenreButtonClick(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var genre = button?.Tag as Genres;
            if (genre == null) return;

            selectedGenres.Remove(genre);
            refreshGenres();
        }

        /// <summary>
        /// сохранение новой книги в базу данных
        /// </summary>
        private void addBookButtonClick(object sender, RoutedEventArgs e)
        {
            string coverPath = coverPathTextBox.Text.Trim();
            string title = titleTextBox.Text.Trim();
            string description = descriptionTextBox.Text.Trim();
            string content = contentTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(coverPath) ||
                string.IsNullOrWhiteSpace(title) ||
                string.IsNullOrWhiteSpace(description) ||
                string.IsNullOrWhiteSpace(content))
            {
                MessageBox.Show("все поля обязательны для заполнения");
                return;
            }

            try
            {
                var newBook = new Books
                {
                    CoverPath = coverPath,
                    Title = title,
                    Description = description,
                    Content = content,
                    AuthorId = UserData.CurrentUser.Id,
                    IsFrozen = false
                };
                bd.Context.Books.Add(newBook);
                bd.Context.SaveChanges();

                if (selectedGenres.Any())
                {
                    int maxId = bd.Context.BookGenres.Any() ? bd.Context.BookGenres.Max(bg => bg.Id) : 0;
                    foreach (var genre in selectedGenres)
                    {
                        maxId++;
                        bd.Context.BookGenres.Add(new BookGenres
                        {
                            Id = maxId,
                            BookId = newBook.Id,
                            GenreId = genre.Id
                        });
                    }
                    bd.Context.SaveChanges();
                }

                MessageBox.Show("книга успешно добавлена");
                NavigationService?.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"ошибка при добавлении книги: {ex.Message}");
            }
        }
    }
}
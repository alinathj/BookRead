using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace BookRead.Views
{
    /// <summary>
    /// окно редактирования существующей книги
    /// </summary>
    public partial class Window3SaveBook : Window
    {
        private Books currentBook;
        private List<BookGenres> bookGenres;
        private List<Genres> availableGenres;

        /// <summary>
        /// конструктор окна редактирования книги
        /// </summary>
        public Window3SaveBook(Books book)
        {
            InitializeComponent();
            currentBook = book;
            DataContext = currentBook;
            refreshData();
        }

        /// <summary>
        /// обновление списков жанров (выбранные и доступные)
        /// </summary>
        private void refreshData()
        {
            bookGenres = bd.Context.BookGenres.Where(bg => bg.BookId == currentBook.Id).Include("Genres").ToList();
            var allGenres = bd.Context.Genres.ToList();
            availableGenres = allGenres.Where(g => !bookGenres.Any(bg => bg.GenreId == g.Id)).OrderBy(g => g.Name).ToList();

            genresListBox.ItemsSource = bookGenres;
            genreComboBox.ItemsSource = availableGenres;
            genreComboBox.SelectedIndex = availableGenres.Any() ? 0 : -1;
        }

        /// <summary>
        /// добавление жанра к книге
        /// </summary>
        private void addGenreButtonClick(object sender, RoutedEventArgs e)
        {
            if (genreComboBox.SelectedItem == null) return;

            Genres selectedGenre = (Genres)genreComboBox.SelectedItem;

            if (bookGenres.Any(bg => bg.GenreId == selectedGenre.Id))
            {
                MessageBox.Show("этот жанр уже добавлен");
                return;
            }

            int newId = 1;
            if (bd.Context.BookGenres.Any())
            {
                newId = bd.Context.BookGenres.Max(bg => bg.Id) + 1;
            }

            var newBookGenre = new BookGenres
            {
                Id = newId,
                BookId = currentBook.Id,
                GenreId = selectedGenre.Id
            };

            bd.Context.BookGenres.Add(newBookGenre);
            bd.Context.SaveChanges();

            bookGenres.Add(newBookGenre);
            refreshData();
        }

        /// <summary>
        /// удаление жанра у книги
        /// </summary>
        private void deleteGenreButtonClick(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
            BookGenres bookGenre = (BookGenres)button.DataContext;
            if (bookGenre == null) return;

            bd.Context.BookGenres.Remove(bookGenre);
            bd.Context.SaveChanges();

            bookGenres.Remove(bookGenre);
            refreshData();
        }

        /// <summary>
        /// сохранение изменений книги в базу данных
        /// </summary>
        private void saveButtonClick(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(coverPathTextBox.Text) ||
                string.IsNullOrWhiteSpace(titleTextBox.Text) ||
                string.IsNullOrWhiteSpace(descriptionTextBox.Text) ||
                string.IsNullOrWhiteSpace(contentTextBox.Text))
            {
                MessageBox.Show("все поля обязательны для заполнения");
                return;
            }

            try
            {
                currentBook.CoverPath = coverPathTextBox.Text;
                currentBook.Title = titleTextBox.Text;
                currentBook.Description = descriptionTextBox.Text;
                currentBook.Content = contentTextBox.Text;
                bd.Context.SaveChanges();
                MessageBox.Show("изменения сохранены");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"ошибка сохранения: {ex.Message}");
            }
        }
    }
}
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace BookRead.Views
{
    /// <summary>
    /// окно изменения книги
    /// </summary>
    public partial class Window5EditBook : Window
    {
        private Books CurrentBook;

        private List<BookGenres> CurrentGenres;

        private List<Genres> FreeGenres;

        public Window5EditBook(Books book)
        {
            InitializeComponent();

            CurrentBook = book;

            DataContext = CurrentBook;

            LoadGenres();
        }

        // обновляем жанры
        private void LoadGenres()
        {
            CurrentGenres =
                bd.Context.BookGenres
                .Where(x => x.BookId == CurrentBook.Id)
                .Include("Genres")
                .ToList();

            List<Genres> allGenres =
                bd.Context.Genres.ToList();

            FreeGenres =
                allGenres
                .Where(x =>
                    !CurrentGenres.Any(g =>
                        g.GenreId == x.Id))
                .OrderBy(x => x.Name)
                .ToList();

            ListGenres.ItemsSource =
                CurrentGenres;

            ComboGenres.ItemsSource =
                FreeGenres;

            ComboGenres.SelectedIndex =
                FreeGenres.Any() ? 0 : -1;
        }

        // добавляем жанр
        private void AddGenreToBook(object sender, RoutedEventArgs e)
        {
            if (ComboGenres.SelectedItem == null)
            {
                return;
            }

            Genres selectedGenre =
                ComboGenres.SelectedItem as Genres;

            if (CurrentGenres.Any(x =>
                x.GenreId == selectedGenre.Id))
            {
                MessageBox.Show(
                    "жанр уже добавлен");

                return;
            }

            int newId = 1;

            if (bd.Context.BookGenres.Any())
            {
                newId =
                    bd.Context.BookGenres.Max(x => x.Id) + 1;
            }

            BookGenres newGenre =
                new BookGenres()
                {
                    Id = newId,
                    BookId = CurrentBook.Id,
                    GenreId = selectedGenre.Id
                };

            bd.Context.BookGenres.Add(newGenre);

            bd.Context.SaveChanges();

            LoadGenres();
        }

        // удаляем жанр
        private void DeleteGenreFromBook(object sender, RoutedEventArgs e)
        {
            Button currentButton =
                sender as Button;

            BookGenres selectedGenre =
                currentButton.DataContext as BookGenres;

            if (selectedGenre == null)
            {
                return;
            }

            bd.Context.BookGenres.Remove(selectedGenre);

            bd.Context.SaveChanges();

            LoadGenres();
        }

        // сохраняем изменения
        private void SaveBookChanges(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtBookName.Text) ||
                string.IsNullOrWhiteSpace(TxtImagePath.Text) ||
                string.IsNullOrWhiteSpace(TxtDescriptionBook.Text) ||
                string.IsNullOrWhiteSpace(TxtBookContent.Text))
            {
                MessageBox.Show(
                    "заполни поля");

                return;
            }

            try
            {
                CurrentBook.Title =
                    TxtBookName.Text;

                CurrentBook.CoverPath =
                    TxtImagePath.Text;

                CurrentBook.Description =
                    TxtDescriptionBook.Text;

                CurrentBook.Content =
                    TxtBookContent.Text;

                bd.Context.SaveChanges();

                MessageBox.Show(
                    "изменения сохранены");

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message);
            }
        }
    }
}
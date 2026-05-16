using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BookRead.Views;

namespace BookRead.Pages.Author
{
    /// <summary>
    /// страница панели автора
    /// </summary>
    public partial class Page10AuthorPanel : Page
    {
        private List<Books> activeBooks;
        private List<Books> frozenBooks;

        /// <summary>
        /// конструктор страницы панели автора
        /// </summary>
        public Page10AuthorPanel()
        {
            InitializeComponent();
            DataContext = UserData.CurrentUser;
            loadData();
        }

        /// <summary>
        /// загрузка активных и замороженных книг автора
        /// </summary>
        private void loadData()
        {
            int currentUserId = UserData.CurrentUser.Id;

            if (UserData.CurrentUser.IsFrozen)
            {
                addNewBookButton.IsEnabled = false;
                addNewBookButton.ToolTip = "добавление книг недоступно (аккаунт заморожен)";
            }

            activeBooks = bd.Context.Books.Where(b => b.AuthorId == currentUserId && !b.IsFrozen).ToList();
            activeBooksListBox.ItemsSource = activeBooks;

            frozenBooks = bd.Context.Books.Where(b => b.AuthorId == currentUserId && b.IsFrozen).ToList();
            frozenBooksListBox.ItemsSource = frozenBooks;
        }

        /// <summary>
        /// переход на страницу добавления новой книги
        /// </summary>
        private void addNewBookButtonClick(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new Page8CreateBook());
        }

        /// <summary>
        /// открытие окна редактирования книги
        /// </summary>
        private void editBookButtonClick(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
            if (button.DataContext is Books selectedBook)
            {
                var window = new Window3SaveBook(selectedBook);
                window.Owner = Window.GetWindow(this);
                window.ShowDialog();
                loadData();
            }
        }

        /// <summary>
        /// подача заявки на разморозку замороженной книги
        /// </summary>
        private void appealFrozenBookButtonClick(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
            if (button.DataContext is Books selectedBook)
            {
                var result = MessageBox.Show($"оспорить заморозку книги «{selectedBook.Title}»?", "оспаривание заморозки", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        var request = new UnfreezeApplications
                        {
                            UserId = UserData.CurrentUser.Id,
                            Reason = "оспаривание заморозки книги",
                            StatusId = 1,
                            CreatedAt = DateTime.Now,
                            BookId = selectedBook.Id
                        };
                        bd.Context.UnfreezeApplications.Add(request);
                        bd.Context.SaveChanges();
                        MessageBox.Show("заявка на разморозку отправлена");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"ошибка: {ex.Message}");
                    }
                }
            }
        }
    }
}
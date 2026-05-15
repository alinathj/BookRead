using System;
using System.Linq;
using System.Windows;

namespace BookRead.Views
{
    /// <summary>
    /// окно смены статуса
    /// </summary>
    public partial class Window4MoveBook : Window
    {
        private ReadingLists CurrentEntry;

        public Window4MoveBook(ReadingLists entry)
        {
            InitializeComponent();

            CurrentEntry = entry;

            DataContext = CurrentEntry;

            var allStatuses =
                bd.Context.StatusBooks.ToList();

            ComboStatuses.ItemsSource = allStatuses;

            ComboStatuses.SelectedItem =
                allStatuses.FirstOrDefault(x =>
                    x.Id == CurrentEntry.StatusId);
        }

        // сохраняем новый статус
        private void SaveNewStatus(object sender, RoutedEventArgs e)
        {
            if (ComboStatuses.SelectedItem is StatusBooks newStatus)
            {
                if (newStatus.Id == CurrentEntry.StatusId)
                {
                    MessageBox.Show("этот статус уже выбран");

                    return;
                }

                ReadingLists currentBook =
                    bd.Context.ReadingLists.Find(CurrentEntry.Id);

                if (currentBook != null)
                {
                    currentBook.StatusId = newStatus.Id;

                    currentBook.UpdatedAt = DateTime.Now;

                    bd.Context.SaveChanges();

                    DialogResult = true;

                    Close();
                }
            }
        }
    }
}
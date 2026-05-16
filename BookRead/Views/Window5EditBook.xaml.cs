using System;
using System.Linq;
using System.Windows;

namespace BookRead.Views
{
    /// <summary>
    /// окно для изменения статуса книги в списке чтения
    /// </summary>
    public partial class Window5EditBook : Window
    {
        private ReadingLists currentEntry;

        /// <summary>
        /// конструктор окна изменения статуса
        /// </summary>
        public Window5EditBook(ReadingLists entry)
        {
            InitializeComponent();
            currentEntry = entry;
            DataContext = currentEntry;

            var statuses = bd.Context.StatusBooks.ToList();
            statusComboBox.ItemsSource = statuses;
            statusComboBox.SelectedItem = statuses.FirstOrDefault(s => s.Id == currentEntry.StatusId);
        }

        /// <summary>
        /// перемещение книги в выбранный статус
        /// </summary>
        private void moveButtonClick(object sender, RoutedEventArgs e)
        {
            if (statusComboBox.SelectedItem is StatusBooks newStatus)
            {
                if (newStatus.Id == currentEntry.StatusId)
                {
                    MessageBox.Show("книга уже находится в этом статусе");
                    return;
                }

                var dbEntry = bd.Context.ReadingLists.Find(currentEntry.Id);
                if (dbEntry != null)
                {
                    dbEntry.StatusId = newStatus.Id;
                    dbEntry.UpdatedAt = DateTime.Now;
                    bd.Context.SaveChanges();
                    this.DialogResult = true;
                    this.Close();
                }
            }
        }
    }
}
using System;
using System.Linq;
using System.Windows;

namespace BookRead.Views
{
    /// <summary>
    /// окно подачи жалобы на книгу, автора или отзыв
    /// </summary>
    public partial class Window6Complaint : Window
    {
        private int targetTypeId;
        private string targetName;
        private int bookId;
        private int? targetId;

        /// <summary>
        /// конструктор окна жалобы
        /// </summary>
        public Window6Complaint(int targetTypeId, string targetName, int bookId, int? targetId = null)
        {
            InitializeComponent();

            this.targetTypeId = targetTypeId;
            this.targetName = targetName;
            this.bookId = bookId;
            this.targetId = targetId;

            string typeText;

            switch (targetTypeId)
            {
                case 1:
                    typeText = "книгу";
                    break;

                case 2:
                    typeText = "отзыв";
                    break;

                case 3:
                    typeText = "автора";
                    break;

                default:
                    typeText = "объект";
                    break;
            }

            targetInfoTextBlock.Text = typeText;
            targetNameTextBlock.Text = targetName;

            reasonsComboBox.ItemsSource = bd.Context.ComplaintReasons.ToList();
            reasonsComboBox.SelectedIndex = 0;
        }

        /// <summary>
        /// отправка жалобы в базу данных
        /// </summary>
        private void sendComplaintButtonClick(object sender, RoutedEventArgs e)
        {
            if (reasonsComboBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите причину жалобы");
                return;
            }

            var selectedReason = (ComplaintReasons)reasonsComboBox.SelectedItem;

            var result = MessageBox.Show(
                $"Отправить жалобу на {targetInfoTextBlock.Text} «{targetName}»?\nПричина: {selectedReason.Name}",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                var complaint = new Complaints
                {
                    UserId = UserData.CurrentUser.Id,
                    TargetTypeId = targetTypeId,
                    ReasonId = selectedReason.Id,
                    BookId = bookId,
                    TargetId = targetId,
                    CreatedAt = DateTime.Now
                };

                bd.Context.Complaints.Add(complaint);

                bd.Context.SaveChanges();

                MessageBox.Show("Жалоба отправлена");

                DialogResult = true;

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
    }
}
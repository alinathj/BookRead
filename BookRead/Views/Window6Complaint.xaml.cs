using System;
using System.Linq;
using System.Windows;

namespace BookRead.Views
{
    // окно жалобы
    public partial class Window6Complaint : Window
    {
        private int _selectedTypeId;
        private string _selectedName;
        private int _selectedBookId;
        private int? _selectedTargetId;

        public Window6Complaint(int targetTypeId, string targetName, int bookId, int? targetId = null)
        {
            InitializeComponent();

            _selectedTypeId = targetTypeId;
            _selectedName = targetName;
            _selectedBookId = bookId;
            _selectedTargetId = targetId;

            string currentType;

            switch (targetTypeId)
            {
                case 1:
                    currentType = "книгу";
                    break;

                case 2:
                    currentType = "отзыв";
                    break;

                case 3:
                    currentType = "автора";
                    break;

                default:
                    currentType = "объект";
                    break;
            }

            TbObjectType.Text = $"жалоба на {currentType}";
            TbObjectName.Text = targetName;

            CbComplaintReason.ItemsSource = bd.Context.ComplaintReasons.ToList();
            CbComplaintReason.SelectedIndex = 0;
        }

        // отправка жалобы
        private void BtnSendComplaint_Click(object sender, RoutedEventArgs e)
        {
            if (CbComplaintReason.SelectedItem == null)
            {
                MessageBox.Show("выберите причину");
                return;
            }

            var currentReason = (ComplaintReasons)CbComplaintReason.SelectedItem;

            var resultMessage = MessageBox.Show(
                $"отправить жалобу?\nпричина: {currentReason.Name}",
                "подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (resultMessage != MessageBoxResult.Yes)
                return;

            try
            {
                var newComplaint = new Complaints()
                {
                    UserId = UserData.CurrentUser.Id,
                    TargetTypeId = _selectedTypeId,
                    ReasonId = currentReason.Id,
                    BookId = _selectedBookId,
                    CreatedAt = DateTime.Now
                };

                bd.Context.Complaints.Add(newComplaint);
                bd.Context.SaveChanges();

                MessageBox.Show("жалоба отправлена");

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"ошибка: {ex.Message}");
            }
        }
    }
}
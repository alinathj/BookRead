using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BookRead.Views;

namespace BookRead.Pages.Admin
{
    public partial class Page7Admin : Page
    {
        public Page7Admin()
        {
            InitializeComponent();

            DataContext = UserData.CurrentUser;

            loadData();
        }

        // загрузка всех данных
        private void loadData()
        {
            loadComplaints();
            loadUnfreezeRequests();
            loadAuthorRequests();
            loadFrozenObjects();
            loadUsers();
        }

        // жалобы
        private void loadComplaints()
        {
            complaintsListBox.ItemsSource = bd.Context.Complaints
                .Where(x => x.IsConfirmed == null)
                .Include(x => x.Users)
                .Include(x => x.ComplaintReasons)
                .Include(x => x.ComplaintTargetTypes)
                .Include(x => x.Books)
                .ToList();
        }

        // заявки на разморозку
        private void loadUnfreezeRequests()
        {
            unfreezeRequestsListBox.ItemsSource = bd.Context.UnfreezeApplications
                .Where(x => x.StatusId == 1)
                .Include(x => x.Users)
                .Include(x => x.Books)
                .ToList();
        }

        // заявки на автора
        private void loadAuthorRequests()
        {
            authorRequestsListBox.ItemsSource = bd.Context.AuthorApplications
                .Where(x => x.StatusId == 1)
                .Include(x => x.Users)
                .ToList();
        }

        // замороженные объекты
        private void loadFrozenObjects()
        {
            frozenBooksListBox.ItemsSource = bd.Context.Books
                .Where(x => x.IsFrozen)
                .Include(x => x.Users)
                .ToList();

            frozenUsersListBox.ItemsSource = bd.Context.Users
                .Where(x => x.IsFrozen)
                .Include(x => x.Roles)
                .ToList();

            frozenReviewsListBox.ItemsSource = bd.Context.Reviews
                .Where(x => x.IsFrozen)
                .Include(x => x.Users)
                .Include(x => x.Books)
                .ToList();
        }

        // все пользователи
        private void loadUsers()
        {
            allUsersListBox.ItemsSource = bd.Context.Users
                .Include(x => x.Roles)
                .ToList();
        }

        // принять жалобу
        private void acceptComplaintButtonClick(object sender, RoutedEventArgs e)
        {
            var complaint = (sender as Button)?.DataContext as Complaints;

            if (complaint == null)
                return;

            complaint.IsConfirmed = true;

            // книга
            if (complaint.TargetTypeId == 1)
            {
                var book = bd.Context.Books
                    .FirstOrDefault(x => x.Id == complaint.BookId);

                if (book != null)
                    book.IsFrozen = true;
            }

            // автор
            if (complaint.TargetTypeId == 3)
            {
                var book = bd.Context.Books
                    .FirstOrDefault(x => x.Id == complaint.BookId);

                if (book != null)
                {
                    var user = bd.Context.Users
                        .FirstOrDefault(x => x.Id == book.AuthorId);

                    if (user != null)
                        user.IsFrozen = true;
                }
            }

            // отзыв
            if (complaint.TargetTypeId == 2 && complaint.TargetId != null)
            {
                var review = bd.Context.Reviews
                    .FirstOrDefault(x => x.Id == complaint.TargetId);

                if (review != null)
                    review.IsFrozen = true;
            }

            bd.Context.SaveChanges();

            loadComplaints();
            loadFrozenObjects();
        }

        // отклонить жалобу
        private void rejectComplaintButtonClick(object sender, RoutedEventArgs e)
        {
            var complaint = (sender as Button)?.DataContext as Complaints;

            if (complaint == null)
                return;

            complaint.IsConfirmed = false;

            bd.Context.SaveChanges();

            loadComplaints();
        }

        // одобрить разморозку
        private void acceptUnfreezeButtonClick(object sender, RoutedEventArgs e)
        {
            var request = (sender as Button)?.DataContext as UnfreezeApplications;

            if (request == null)
                return;

            request.StatusId = 2;

            // разморозка книги
            if (request.BookId != null)
            {
                var book = bd.Context.Books
                    .FirstOrDefault(x => x.Id == request.BookId);

                if (book != null)
                    book.IsFrozen = false;
            }
            // разморозка пользователя
            else
            {
                var user = bd.Context.Users
                    .FirstOrDefault(x => x.Id == request.UserId);

                if (user != null)
                    user.IsFrozen = false;
            }

            bd.Context.SaveChanges();

            loadUnfreezeRequests();
            loadFrozenObjects();
        }

        // отклонить разморозку
        private void rejectUnfreezeButtonClick(object sender, RoutedEventArgs e)
        {
            var request = (sender as Button)?.DataContext as UnfreezeApplications;

            if (request == null)
                return;

            request.StatusId = 3;

            bd.Context.SaveChanges();

            loadUnfreezeRequests();
        }

        // одобрить автора
        private void acceptAuthorAppButtonClick(object sender, RoutedEventArgs e)
        {
            var app = (sender as Button)?.DataContext as AuthorApplications;

            if (app == null)
                return;

            app.StatusId = 2;

            var user = bd.Context.Users
                .FirstOrDefault(x => x.Id == app.UserId);

            if (user != null)
                user.RoleId = 2;

            bd.Context.SaveChanges();

            loadAuthorRequests();
            loadUsers();
        }

        // отклонить автора
        private void rejectAuthorAppButtonClick(object sender, RoutedEventArgs e)
        {
            var app = (sender as Button)?.DataContext as AuthorApplications;

            if (app == null)
                return;

            app.StatusId = 3;

            bd.Context.SaveChanges();

            loadAuthorRequests();
        }

        // загрузка ролей в combobox
        private void roleComboBoxLoaded(object sender, RoutedEventArgs e)
        {
            var comboBox = sender as ComboBox;

            if (comboBox == null)
                return;

            if (comboBox.Items.Count == 0)
            {
                comboBox.Items.Add("Читатель");
                comboBox.Items.Add("Автор");
                comboBox.Items.Add("Администратор");
            }

            var user = comboBox.DataContext as Users;

            if (user != null && user.Roles != null)
                comboBox.SelectedItem = user.Roles.RoleName;
        }

        // смена роли
        private void roleComboBoxSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var comboBox = sender as ComboBox;

            if (comboBox == null || comboBox.SelectedItem == null)
                return;

            var user = comboBox.DataContext as Users;

            if (user == null)
                return;

            string selectedRole = comboBox.SelectedItem.ToString();

            int roleId = 1;

            if (selectedRole == "Автор")
                roleId = 2;

            if (selectedRole == "Администратор")
                roleId = 3;

            if (user.RoleId == roleId)
                return;

            user.RoleId = roleId;

            user.Roles = bd.Context.Roles
                .FirstOrDefault(x => x.Id == roleId);

            bd.Context.SaveChanges();

            loadUsers();
        }

        // смена пароля
        private void changePasswordButtonClick(object sender, RoutedEventArgs e)
        {
            var user = (sender as Button)?.DataContext as Users;

            if (user == null)
                return;

            var window = new Window7ChangePassword(user);

            window.ShowDialog();
        }

        // разморозить книгу
        private void unfreezeBookButtonClick(object sender, RoutedEventArgs e)
        {
            var book = (sender as Button)?.DataContext as Books;

            if (book == null)
                return;

            book.IsFrozen = false;

            bd.Context.SaveChanges();

            loadFrozenObjects();
        }

        // разморозить пользователя
        private void unfreezeUserButtonClick(object sender, RoutedEventArgs e)
        {
            var user = (sender as Button)?.DataContext as Users;

            if (user == null)
                return;

            user.IsFrozen = false;

            bd.Context.SaveChanges();

            loadFrozenObjects();
        }

        // разморозить отзыв
        private void unfreezeReviewButtonClick(object sender, RoutedEventArgs e)
        {
            var review = (sender as Button)?.DataContext as Reviews;

            if (review == null)
                return;

            review.IsFrozen = false;

            bd.Context.SaveChanges();

            loadFrozenObjects();
        }
    }
}
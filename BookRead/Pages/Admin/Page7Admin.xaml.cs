using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BookRead.Views;

namespace BookRead.Pages.Admin
{
    /// <summary>
    /// страница панели администратора
    /// </summary>
    public partial class Page7Admin : Page
    {
        /// <summary>
        /// конструктор страницы администрирования
        /// </summary>
        public Page7Admin()
        {
            InitializeComponent();
            DataContext = UserData.CurrentUser;
            loadData();
        }

        /// <summary>
        /// загрузка всех данных для админки
        /// </summary>
        private void loadData()
        {
            loadComplaints();
            loadUnfreezeRequests();
            loadAuthorRequests();
            loadFrozenObjects();
            loadUsers();
        }

        /// <summary>
        /// загрузка списка необработанных жалоб
        /// </summary>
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

        /// <summary>
        /// загрузка заявок на разморозку
        /// </summary>
        private void loadUnfreezeRequests()
        {
            unfreezeRequestsListBox.ItemsSource = bd.Context.UnfreezeApplications
                .Where(x => x.StatusId == 1)
                .Include(x => x.Users)
                .Include(x => x.Books)
                .ToList();
        }

        /// <summary>
        /// загрузка заявок на роль автора
        /// </summary>
        private void loadAuthorRequests()
        {
            authorRequestsListBox.ItemsSource = bd.Context.AuthorApplications
                .Where(x => x.StatusId == 1)
                .Include(x => x.Users)
                .ToList();
        }

        /// <summary>
        /// загрузка замороженных книг, пользователей и отзывов
        /// </summary>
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

        /// <summary>
        /// загрузка всех пользователей
        /// </summary>
        private void loadUsers()
        {
            allUsersListBox.ItemsSource = bd.Context.Users
                .Include(x => x.Roles)
                .ToList();
        }

        /// <summary>
        /// принятие жалобы и заморозка объекта
        /// </summary>
        private void acceptComplaintButtonClick(object sender, RoutedEventArgs e)
        {
            var complaint = (sender as Button)?.DataContext as Complaints;

            if (complaint == null)
                return;

            complaint.IsConfirmed = true;

            if (complaint.TargetTypeId == 1)
            {
                var book = bd.Context.Books
                    .FirstOrDefault(x => x.Id == complaint.BookId);

                if (book != null)
                    book.IsFrozen = true;
            }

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

        /// <summary>
        /// отклонение жалобы
        /// </summary>
        private void rejectComplaintButtonClick(object sender, RoutedEventArgs e)
        {
            var complaint = (sender as Button)?.DataContext as Complaints;

            if (complaint == null)
                return;

            complaint.IsConfirmed = false;

            bd.Context.SaveChanges();

            loadComplaints();
        }

        /// <summary>
        /// одобрение заявки на разморозку
        /// </summary>
        private void acceptUnfreezeButtonClick(object sender, RoutedEventArgs e)
        {
            var request = (sender as Button)?.DataContext as UnfreezeApplications;

            if (request == null)
                return;

            request.StatusId = 2;

            if (request.BookId != null)
            {
                var book = bd.Context.Books
                    .FirstOrDefault(x => x.Id == request.BookId);

                if (book != null)
                    book.IsFrozen = false;
            }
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

        /// <summary>
        /// отклонение заявки на разморозку
        /// </summary>
        private void rejectUnfreezeButtonClick(object sender, RoutedEventArgs e)
        {
            var request = (sender as Button)?.DataContext as UnfreezeApplications;

            if (request == null)
                return;

            request.StatusId = 3;

            bd.Context.SaveChanges();

            loadUnfreezeRequests();
        }

        /// <summary>
        /// одобрение заявки на роль автора
        /// </summary>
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

        /// <summary>
        /// отклонение заявки на роль автора
        /// </summary>
        private void rejectAuthorAppButtonClick(object sender, RoutedEventArgs e)
        {
            var app = (sender as Button)?.DataContext as AuthorApplications;

            if (app == null)
                return;

            app.StatusId = 3;

            bd.Context.SaveChanges();

            loadAuthorRequests();
        }

        /// <summary>
        /// загрузка списка ролей в combobox
        /// </summary>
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

        /// <summary>
        /// изменение роли пользователя
        /// </summary>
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

        /// <summary>
        /// открытие окна смены пароля
        /// </summary>
        private void changePasswordButtonClick(object sender, RoutedEventArgs e)
        {
            var user = (sender as Button)?.DataContext as Users;

            if (user == null)
                return;

            var window = new Window7ChangePassword(user);

            window.ShowDialog();
        }

        /// <summary>
        /// разморозка книги напрямую
        /// </summary>
        private void unfreezeBookButtonClick(object sender, RoutedEventArgs e)
        {
            var book = (sender as Button)?.DataContext as Books;

            if (book == null)
                return;

            book.IsFrozen = false;

            bd.Context.SaveChanges();

            loadFrozenObjects();
        }

        /// <summary>
        /// разморозка пользователя напрямую
        /// </summary>
        private void unfreezeUserButtonClick(object sender, RoutedEventArgs e)
        {
            var user = (sender as Button)?.DataContext as Users;

            if (user == null)
                return;

            user.IsFrozen = false;

            bd.Context.SaveChanges();

            loadFrozenObjects();
        }

        /// <summary>
        /// разморозка отзыва напрямую
        /// </summary>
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
using System.Windows;

namespace BookRead.Views
{
    /// <summary>
    /// окно для чтения текста книги
    /// </summary>
    public partial class Window2BookRead : Window
    {
        /// <summary>
        /// конструктор окна чтения, принимает текст книги
        /// </summary>
        public Window2BookRead(string text)
        {
            InitializeComponent();
            this.DataContext = new { Content = text };
        }

        /// <summary>
        /// закрытие окна по кнопке назад
        /// </summary>
        private void closeButtonClick(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
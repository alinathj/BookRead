using System.Windows;

namespace BookRead.Views
{
    /// <summary>
    /// окно чтения книги
    /// </summary>
    public partial class Window2BookRead : Window
    {
        // создаем окно
        public Window2BookRead(string textBook)
        {
            InitializeComponent();

            // передаем текст
            DataContext = new
            {
                BookText = textBook
            };
        }

        // закрываем окно
        private void CloseReaderWindow(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
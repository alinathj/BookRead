using System.Windows;

namespace BookRead.Views
{
    public partial class Window2BookRead : Window
    {
        public Window2BookRead(string text)
        {
            InitializeComponent();
            this.DataContext = new { Content = text };
        }

        private void closeButtonClick(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
using System.Windows;
using BookRead.Pages.Auth;

namespace BookRead
{
    /// <summary>
    /// главное окно
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new Page1Login());
        }
    }
}
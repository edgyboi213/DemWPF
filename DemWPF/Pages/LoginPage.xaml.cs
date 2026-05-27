using DemWPF.Data;
using System.Windows;
using System.Windows.Controls;

namespace DemWPF.Pages
{
    /// <summary>
    /// Interaction logic for LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Page
    {
        private Frame _frame;
        private readonly ShopContext context = new();

        public LoginPage(Frame frame)
        {
            InitializeComponent();
            _frame = frame;
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            var user = context.Users.FirstOrDefault(u => u.Login == LoginTextBox.Text && u.Password == PasswordTextBox.Password);
            if (user == null)
            {
                MessageBox.Show("Неверный логин или пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            _frame.Navigate(new ProductPage(_frame, user));
        }

        private void LoginAsGuest_Click(object sender, RoutedEventArgs e)
        {
            _frame.Navigate(new ProductPage(_frame, null));
        }
    }
}

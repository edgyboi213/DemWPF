using DemWPF.Data;
using DemWPF.Models;
using Microsoft.EntityFrameworkCore;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace DemWPF.Pages
{
    /// <summary>
    /// Interaction logic for OrdersPage.xaml
    /// </summary>
    public partial class OrdersPage : Page
    {
        private Frame _frame;
        private User _user;
        private readonly ShopContext _context = new();

        public OrdersPage(Frame frame, User user)
        {
            InitializeComponent();
            _frame = frame;
            _user = user;

            LoadOrders();
        }

        private void LoadOrders()
        {
            OrderListView.ItemsSource = _context.OrderedProducts
                .Include(x => x.Product)
                .Include(x => x.Order)
                .ThenInclude(x => x.PickupPoint).ToList();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            _frame.Navigate(new EditOrderPage(_frame, null, null));
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            _frame.Navigate(new ProductPage(_frame, _user));
        }

        private void OrderListView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (OrderListView.SelectedItem is OrderedProduct orderedProduct)
                _frame.Navigate(new EditOrderPage(_frame, orderedProduct.OrderId, orderedProduct.ProductId));
        }
    }
}

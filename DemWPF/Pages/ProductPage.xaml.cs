using DemWPF.Data;
using DemWPF.Models;
using Microsoft.EntityFrameworkCore;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace DemWPF.Pages
{
    /// <summary>
    /// Interaction logic for ProductPage.xaml
    /// </summary>
    public partial class ProductPage : Page
    {
        private Frame _frame;
        private User _currentUser;
        private List<Product> _products;
        private readonly ShopContext _context = new();

        public ProductPage(Frame frame, User? user)
        {
            InitializeComponent();
            _frame = frame;
            _currentUser = user;

            LoadUser();

            LoadProducts();
            LoadSuppliers();

            if (_currentUser == null || _currentUser.Role != "Администратор" && _currentUser.Role != "Менеджер")
            {
                SupplierFilter.Visibility = Visibility.Collapsed;
                SortBox.Visibility = Visibility.Collapsed;
            }
        }

        private void LoadProducts()
        {
            _products = _context.Products
                .Include(x => x.Manufacturer)
                .Include(x => x.Supplier).ToList();

            ProductListView.ItemsSource = _products;
        }

        private void LoadSuppliers()
        {
            SupplierFilter.Items.Clear();
            SupplierFilter.Items.Add("Все поставщики");

            foreach (var supplier in _context.Suppliers.Select(s => s.Name))
            {
                SupplierFilter.Items.Add(supplier);
            }

            SupplierFilter.SelectedIndex = 0;
            SortBox.SelectedIndex = 0;
        }

        private void LoadUser()
        {
            if (_currentUser == null || _currentUser.Role != "Администратор")
            {
                AddButton.Visibility = Visibility.Hidden;
                OrdersButton.Visibility = Visibility.Hidden;
            }

            UserNameText.Text = _currentUser == null
                 ? "Гость"
                 : _currentUser.FullName;
        }

        private void FilterChanged(object sender, EventArgs e)
        {
            IEnumerable<Product> result = _products;

            string search = SearchTextBox.Text?.ToLower();
            if (!string.IsNullOrWhiteSpace(search))
            {
                result = result.Where(p => 
                    p.Article.ToLower().Contains(search) ||
                    p.Description.ToLower().Contains(search));
            }

            if (SupplierFilter.SelectedIndex > 0)
            {
                string supplier = SupplierFilter.SelectedItem.ToString();
                result = result.Where(p => p.Supplier.Name == supplier);
            }

            switch (SortBox.SelectedIndex)
            {
                case 1:
                    result = result.OrderBy(p => p.Amount);
                    break;
                case 2:
                    result = result.OrderByDescending(p => p.Amount);
                    break;
            }


            ProductListView.ItemsSource = result.ToList();
        }

        private void ProductListView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (_currentUser == null || _currentUser.Role != "Администратор")
            {
                e.Handled = true;
            }
            else
            {
                if (ProductListView.SelectedItem is Product product)
                {
                    _frame.Navigate(new EditProductPage(_frame, _currentUser, product.Id));
                }
            }
        }

        private void ExitButton_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            _frame.Navigate(new LoginPage(_frame));
        }

        private void AddButton_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            _frame.Navigate(new EditProductPage(_frame, _currentUser, 0));
        }

        private void OrdersButton_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            _frame.Navigate(new OrdersPage(_frame, _currentUser));
        }
    }
}

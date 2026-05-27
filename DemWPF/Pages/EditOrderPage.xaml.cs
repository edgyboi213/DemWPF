using DemWPF.Data;
using DemWPF.Models;
using Microsoft.EntityFrameworkCore;
using System.Windows;
using System.Windows.Controls;

namespace DemWPF.Pages
{
    /// <summary>
    /// Interaction logic for EditOrderPage.xaml
    /// </summary>
    public partial class EditOrderPage : Page
    {
        private Frame _frame;
        private OrderedProduct _orderedProduct;
        private readonly ShopContext _context;

        public EditOrderPage(Frame frame, int? orderId, int? productId)
        {
            InitializeComponent();
            _frame = frame;

            LoadLists();

            if (orderId.HasValue && productId.HasValue)
                LoadOrder(orderId.Value, productId.Value);
        }

        private void LoadLists()
        {
            StatusBox.ItemsSource = new[]
            {
                "Новый",
                "Завершен"
            };
        }

        private void LoadOrder(int orderId, int productId)
        {
            using var context = new ShopContext();
            _orderedProduct = context.OrderedProducts
                .Include(x => x.Product)
                .Include(x => x.Order)
                .ThenInclude(x => x.PickupPoint)
                .First(o => o.OrderId == orderId && o.ProductId == productId);

            PickupPoint.ItemsSource = context.PickUpPoints.ToList();

            ArticleBox.Text = _orderedProduct.Product.Article;
            StatusBox.SelectedItem = _orderedProduct.Order.Status;
            PickupPoint.SelectedItem = _orderedProduct.Order.PickupPoint;
            OrderDatePicker.SelectedDate = _orderedProduct.Order.OrderDate.ToDateTime(TimeOnly.MinValue);
            DeliveryDatePicker.SelectedDate = _orderedProduct.Order.DeliveryDate.ToDateTime(TimeOnly.MinValue);

            CodeTextBox.Text = _orderedProduct.Order.Code.ToString();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            using var context = new ShopContext();
            _orderedProduct.Product = context.Products.First(x => x.Article == ArticleBox.Text);
            if (_orderedProduct.Product == null)
            {
                MessageBox.Show("Указанный артикул не существует");
                return;
            }

            _orderedProduct.Product.Article = ArticleBox.Text;
            _orderedProduct.Order.Status = StatusBox.SelectedItem?.ToString();
            _orderedProduct.Order.OrderDate = DateOnly.FromDateTime(OrderDatePicker.SelectedDate.Value.Date);
            _orderedProduct.Order.DeliveryDate = DateOnly.FromDateTime(DeliveryDatePicker.SelectedDate.Value);
            _orderedProduct.Order.Code = int.Parse(CodeTextBox.Text);
            _orderedProduct.Order.PickupPoint = (PickUpPoint)PickupPoint.SelectedItem;

            if (context.OrderedProducts.Any(o => o.OrderId == _orderedProduct.OrderId && o.ProductId == _orderedProduct.ProductId))
            {
                context.Orders.Update(_orderedProduct.Order);
                context.OrderedProducts.Update(_orderedProduct);
            }
            else
            {
                context.Orders.Add(_orderedProduct.Order);
                context.OrderedProducts.Add(_orderedProduct);
            }
            context.SaveChanges();
            _frame.Navigate(new OrdersPage(_frame, null));
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            _frame.Navigate(new OrdersPage(_frame, null));
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            _frame.Navigate(new OrdersPage(_frame, null));
        }
    }
}

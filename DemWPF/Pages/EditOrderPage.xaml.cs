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
        private User _currentUser;
        private readonly ShopContext _context = new ShopContext();

        public EditOrderPage(Frame frame, User user, int? orderId, int? productId)
        {
            InitializeComponent();
            _frame = frame;

            LoadLists();

            if (orderId.HasValue && productId.HasValue)
                LoadOrder(orderId.Value, productId.Value);
            else
            {
                // Создаём пустые объекты для нового заказа
                _orderedProduct = new OrderedProduct
                {
                    Order = new Order()
                };
            }
        }

        private void LoadLists()
        {
            StatusBox.ItemsSource = new[]
            {
                "Новый",
                "Завершен"
            };

            using var context = new ShopContext();
            PickupPoint.ItemsSource = context.PickUpPoints.ToList();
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
            // 1. Валидация
            var product = _context.Products
                .FirstOrDefault(x => x.Article == ArticleBox.Text);

            if (product == null)
            {
                MessageBox.Show("Указанный артикул не существует");
                return;
            }
            if (StatusBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите статус");
                return;
            }
            if (OrderDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Укажите дату заказа");
                return;
            }

            // 2. Заполняем объект
            _orderedProduct.Product = product;
            _orderedProduct.Order.Status = StatusBox.SelectedItem.ToString();
            _orderedProduct.Order.OrderDate = DateOnly.FromDateTime(OrderDatePicker.SelectedDate.Value);
            _orderedProduct.Order.DeliveryDate = DateOnly.FromDateTime(DeliveryDatePicker.SelectedDate.Value);
            _orderedProduct.Order.Code = int.Parse(CodeTextBox.Text);
            var selectedPoint = (PickUpPoint)PickupPoint.SelectedItem;
            _orderedProduct.Order.PickupPointId = selectedPoint.Id;

            // 3. Обновление или добавление
            bool exists = _context.OrderedProducts
                .Any(o => o.OrderId == _orderedProduct.OrderId
                       && o.ProductId == _orderedProduct.ProductId);

            if (exists)
            {
                _context.Orders.Update(_orderedProduct.Order);
                _context.OrderedProducts.Update(_orderedProduct);
            }
            else
            {
                _orderedProduct.Order.UserId = 7;
                _context.Orders.Add(_orderedProduct.Order);
                _context.OrderedProducts.Add(_orderedProduct);
            }

            _context.SaveChanges();
            _frame.Navigate(new OrdersPage(_frame, null));
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            using var context = new ShopContext();

            try
            {
                context.OrderedProducts.Remove(_orderedProduct);
                context.Orders.Remove(_orderedProduct.Order);

                context.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            _frame.Navigate(new OrdersPage(_frame, _currentUser));
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            _frame.Navigate(new OrdersPage(_frame, _currentUser));
        }
    }
}

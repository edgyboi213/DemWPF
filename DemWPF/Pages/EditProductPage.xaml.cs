using DemWPF.Data;
using DemWPF.Models;
using Microsoft.Win32;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace DemWPF.Pages
{
    /// <summary>
    /// Interaction logic for EditProductPage.xaml
    /// </summary>
    public partial class EditProductPage : Page
    {
        private Frame _frame;
        private Product _product;
        private User _currentUser;
        private string _newImgPath;
        private readonly ShopContext _context = new();
        public EditProductPage(Frame frame, User user, int productId)
        {
            InitializeComponent();
            _frame = frame;
            _currentUser = user;

            LoadLists();

            if (productId != 0)
                LoadProduct(productId);
            else
                _product = new Product();
        }

        private void LoadLists()
        {
            CategoryBox.ItemsSource = _context.Products.Select(c => c.Category).Distinct().ToList();
            ManufacturerBox.ItemsSource = _context.Manufacturers.ToList();
            SupplierBox.ItemsSource = _context.Suppliers.ToList();
        }

        private void LoadProduct(int productId)
        {
            _product = _context.Products.First(p => p.Id == productId);

            ArticleTextBox.Text = _product.Article;
            TitleTextBox.Text = _product.Title;
            DescriptionTextBox.Text = _product.Description;
            PriceTextBox.Text = _product.Price.ToString();
            UnitTextBox.Text = _product.Unit;
            AmountTextBox.Text = _product.Amount.ToString();
            DiscountTextBox.Text = _product.Discount.ToString();

            SupplierBox.SelectedItem = _product.Supplier;
            ManufacturerBox.SelectedItem = _product.Manufacturer;
            CategoryBox.SelectedItem = _product.Category;

            ProductImage.Source = new BitmapImage(new Uri(_product.PhotoPath, UriKind.Absolute));
        }

        private void SelectImageButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog();
            dialog.Filter = "Image (*.jpg, *.png)|*.jpg;*.png";

            if (dialog.ShowDialog() != true)
                return;

            var image = new BitmapImage(new Uri(dialog.FileName));

            if (image.Width > 300 && image.Height > 200)
            {
                MessageBox.Show("Невозможно добавить картинку: слишком большой размер");
                return;
            }

            var folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
            Directory.CreateDirectory(folder);

            _newImgPath = Path.Combine(folder, Path.GetFileName(dialog.FileName));
            File.Copy(dialog.FileName, _newImgPath, true);

            ProductImage.Source = image;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            _product.Article = ArticleTextBox.Text;
            _product.Title = TitleTextBox.Text;
            _product.Description = DescriptionTextBox.Text;
            _product.Price = decimal.Parse(PriceTextBox.Text);
            _product.Unit = UnitTextBox.Text;
            _product.Amount = int.Parse(AmountTextBox.Text);
            _product.Discount = int.Parse(DiscountTextBox.Text);
            _product.Category = CategoryBox.SelectedItem.ToString();

            _product.Supplier = SupplierBox.SelectedItem as Supplier;
            _product.Manufacturer = ManufacturerBox.SelectedItem as Manufacturer;
    
            if (_newImgPath != null)
                _product.Photo = Path.GetFileName(_newImgPath);

            if (_context.Products.Any(p => p.Id == _product.Id))
            {
                _context.Products.Update(_product);
            }
            else
            {
                _product.Id = _context.Products.Max(p => p.Id) + 1;
                _context.Products.Add(_product);
            }

            try
            {
                _context.SaveChanges();
                GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            bool inOrder = _context.OrderedProducts.Any(p => p.ProductId == _product.Id);

            if (inOrder)
            {
                MessageBox.Show("Товар используется в заказе");
                return;
            }

            _context.Remove(_product);
            _context.SaveChanges();

            GoBack();
        }

        private void GoBack()
        {
            _frame.Navigate(new ProductPage(_frame, _currentUser));
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            GoBack();
        }
    }
}

using System;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Input;
using System.Data.Entity.Infrastructure;
using _03._12UP.Windows;

namespace _03._12UP.pages
{
    public partial class CatalogPage : Page
    {
        private readonly bool staff;
        private readonly bool admin;
        private bool ready;

        public CatalogPage(string displayName, string role)
        {
            InitializeComponent();

            admin = role == "Администратор";
            staff = admin || role == "Менеджер";
            EditPanel.Visibility = AddButton.Visibility = DeleteButton.Visibility = admin
                ? Visibility.Visible
                : Visibility.Collapsed;

            UserLabel.Text = displayName;

            if (!string.IsNullOrEmpty(role))
            {
                UserLabel.Text += " · " + role;
            }

            ToolsPanel.Visibility = staff
                ? Visibility.Visible
                : Visibility.Collapsed;

            if (staff)
            {
                var suppliers = Core.Context.Suppliers_
                    .Select(s => s.SupplierName)
                    .OrderBy(s => s)
                    .ToList();

                suppliers.Insert(0, "Все поставщики");

                SupplierBox.ItemsSource = suppliers;
                SupplierBox.SelectedIndex = 0;
            }

            Loaded += OnLoaded;

            ready = true;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            while (NavigationService?.RemoveBackEntry() != null)
            {
            }
        }

        internal void LoadProducts()
        {
            var products =
                (from p in Core.Context.Products_.AsNoTracking()

                 join t in Core.Context.Types_
                 on p.TypeID equals (double?)t.ID

                 join c in Core.Context.Categories_
                 on p.CategoryID equals (double?)c.ID

                 join m in Core.Context.Manufacturers_
                 on p.ManufacturerID equals (double?)m.ID

                 join s in Core.Context.Suppliers_
                 on p.SupplierID equals (double?)s.ID

                 select new
                 {
                     p.ID,
                     p.Article,

                     ProductName = t.TypeName,

                     c.CategoryName,
                     m.ManufacturerName,
                     s.SupplierName,

                     p.Description,
                     p.MeasurementUnit,

                     Price = p.Price ?? 0,
                     Discount = p.Discount ?? 0,

                     StockQuantity = Core.Context.ProductSizes_
                         .Where(ps => ps.ProductID == p.ID)
                         .Sum(ps => ps.StockQuantity) ?? 0,

                     p.Photo

                 }).ToList();

            var rows = products
                .OrderBy(p => p.Article)
                .AsEnumerable();

            if (staff)
            {
                var words = SearchBox.Text.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);

                rows = rows.Where(p => words.All(word => new[]
                {
                    p.Article, p.ProductName, p.CategoryName, p.ManufacturerName,
                    p.SupplierName, p.Description, p.MeasurementUnit, p.Photo
                }.Any(value => (value ?? "").IndexOf(word, StringComparison.CurrentCultureIgnoreCase) >= 0)));

                if (SupplierBox.SelectedIndex > 0)
                {
                    string supplier = SupplierBox.SelectedItem as string;

                    rows = rows.Where(p =>
                        p.SupplierName == supplier);
                }

                switch (SortBox.SelectedIndex)
                {
                    case 1:
                        rows = rows.OrderBy(p => p.StockQuantity);
                        break;

                    case 2:
                        rows = rows.OrderByDescending(p => p.StockQuantity);
                        break;

                    case 3:
                        rows = rows.OrderBy(p => p.Price);
                        break;

                    case 4:
                        rows = rows.OrderByDescending(p => p.Price);
                        break;

                    case 5:
                        rows = rows.OrderBy(p => p.Discount);
                        break;

                    case 6:
                        rows = rows.OrderByDescending(p => p.Discount);
                        break;
                }
            }

            ProductsList.ItemsSource = rows.Select(p => new
            {
                p.ID,
                p.Article,
                p.ProductName,
                p.CategoryName,
                p.ManufacturerName,
                p.SupplierName,
                p.Description,
                p.MeasurementUnit,
                p.Price,
                p.Discount,
                p.StockQuantity,

                LargeDiscount = p.Discount > 15,
                HasDiscount = p.Discount > 0,
                OutOfStock = p.StockQuantity == 0,

                FinalPrice = Math.Round(
                    p.Price * (1 - p.Discount / 100), 2),

                ImagePath = LoadImage(p.Photo)

            }).ToList();
        }

        internal static BitmapImage LoadImage(string photo)
        {
            string name = Path.GetFileName((photo ?? "").Trim());
            if (!string.IsNullOrEmpty(name))
            {
                string[] candidates =
                {
                    name,
                    Path.ChangeExtension(name, ".png"),
                    Path.ChangeExtension(name, ".jpg"),
                    Path.ChangeExtension(name, ".jpeg")
                };

                foreach (string candidate in candidates.Distinct(StringComparer.OrdinalIgnoreCase))
                {
                    try
                    {
                        BitmapImage image = ReadImage(candidate);
                        if (image != null)
                        {
                            return image;
                        }
                    }
                    catch (Exception ex) when (ex is IOException ||
                                               ex is FormatException ||
                                               ex is NotSupportedException)
                    {
                    }
                }
            }

            return ReadImage("picture.png");
        }

        private static BitmapImage ReadImage(string fileName)
        {
            string localFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images", fileName);
            if (File.Exists(localFile))
            {
                return ReadLocalImage(localFile);
            }

            var uri = new Uri("pack://application:,,,/images/" + Uri.EscapeDataString(fileName));
            var resource = Application.GetResourceStream(uri);
            if (resource == null)
            {
                return null;
            }

            using (Stream stream = resource.Stream)
            {
                return DecodeImage(stream);
            }
        }

        internal static BitmapImage ReadLocalImage(string fileName)
        {
            using (Stream stream = File.OpenRead(fileName))
            {
                return DecodeImage(stream);
            }
        }

        private static BitmapImage DecodeImage(Stream stream)
        {
            var image = new BitmapImage();
            image.BeginInit();
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.StreamSource = stream;
            image.EndInit();
            image.Freeze();
            return image;
        }

        private void Orders_Click(object sender, RoutedEventArgs e)
        {
            if (!staff)
            {
                return;
            }
            try
            {
                NavigationService.Navigate(new OrdersPage(UserLabel.Text, admin));
            }
            catch (Exception ex)
            {
                ShowError("Не удалось открыть заказы. Проверьте подключение к базе. " + ex.GetBaseException().Message);
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            OpenEditor(null);
        }

        private void Edit_Click(object sender, MouseButtonEventArgs e)
        {
            if (!admin || !(e.OriginalSource is DependencyObject source))
            {
                return;
            }

            var item = ItemsControl.ContainerFromElement(ProductsList, source) as ListViewItem;
            if (item != null)
            {
                ProductsList.SelectedItem = item.Content;
                if (ProductsList.SelectedValue is double id)
                {
                    e.Handled = true;
                    OpenEditor(id);
                }
            }
        }

        private void OpenEditor(double? productId)
        {
            if (!admin)
            {
                return;
            }

            try
            {
                var editor = new ProductEditWindow(productId);
                editor.UserLabel.Text = UserLabel.Text;
                editor.Owner = Window.GetWindow(this);
                if (editor.ShowDialog() == true)
                {
                    LoadProducts();
                }
            }
            catch (Exception ex)
            {
                ShowError("Не удалось открыть форму или обновить каталог. " + ex.GetBaseException().Message);
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (!admin)
            {
                return;
            }

            if (!(ProductsList.SelectedValue is double id))
            {
                MessageBox.Show("Выберите товар в каталоге.", "Удаление товара",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                using (var db = new UPEntities())
                {
                    var product = db.Set<Products_>().Find(id);
                    if (product == null)
                    {
                        MessageBox.Show("Товар уже удалён. Список будет обновлён.", "Удаление товара",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                        LoadProducts();
                        return;
                    }

                    if (db.Set<OrderProducts_>().Any(row => row.ProductID == id))
                    {
                        ShowOrderWarning();
                        return;
                    }

                    if (MessageBox.Show("Удалить товар с артикулом " + product.Article +
                        "? Восстановить его после удаления нельзя.", "Удаление товара",
                        MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No) != MessageBoxResult.Yes)
                    {
                        return;
                    }

                    db.Set<ProductSizes_>().RemoveRange(db.Set<ProductSizes_>()
                        .Where(row => row.ProductID == id).ToList());
                    db.Set<Products_>().Remove(product);

                    try
                    {
                        db.SaveChanges();
                    }
                    catch (DbUpdateException)
                    {
                        using (var check = new UPEntities())
                        {
                            if (check.Set<OrderProducts_>().Any(row => row.ProductID == id))
                            {
                                ShowOrderWarning();
                                return;
                            }
                        }
                        throw;
                    }

                    try
                    {
                        ProductEditWindow.RemoveUnusedPhoto(db, product.Photo);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Товар удалён. Проверить его фото не удалось. " +
                            ex.GetBaseException().Message, "Фото товара", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }

                LoadProducts();
            }
            catch (Exception ex)
            {
                ShowError("Не удалось удалить товар или обновить каталог. " + ex.GetBaseException().Message);
            }
        }

        private static void ShowOrderWarning()
        {
            MessageBox.Show("Товар есть в заказе. Выберите для удаления товар без заказов.",
                "Удаление запрещено", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private static void ShowError(string message)
        {
            MessageBox.Show(message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        private void FiltersChanged(object sender, RoutedEventArgs e)
        {
            if (!ready || !staff)
            {
                return;
            }

            try
            {
                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Проверьте подключение к базе и повторите поиск. " + ex.GetBaseException().Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new LoginPage());
        }
    }
}

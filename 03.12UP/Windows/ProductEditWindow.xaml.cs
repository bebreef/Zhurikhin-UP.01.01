using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using _03._12UP.pages;

namespace _03._12UP.Windows
{
    public partial class ProductEditWindow : Window
    {
        private readonly double? productId;
        private List<StockRow> stockRows;
        private BitmapSource selectedPhoto;

        internal ProductEditWindow(double? productId)
        {
            InitializeComponent();
            this.productId = productId;
            Title = productId.HasValue ? "Редактирование товара" : "Добавление товара";
            IdPanel.Visibility = productId.HasValue ? Visibility.Visible : Visibility.Collapsed;

            using (var db = new UPEntities())
            {
                CategoryBox.ItemsSource = db.Set<Categories_>().AsNoTracking()
                    .OrderBy(item => item.CategoryName).ToList();
                ManufacturerBox.ItemsSource = db.Set<Manufacturers_>().AsNoTracking()
                    .OrderBy(item => item.ManufacturerName).ToList();
                SupplierBox.ItemsSource = db.Set<Suppliers_>().AsNoTracking()
                    .OrderBy(item => item.SupplierName).ToList();

                var stock = db.Set<ProductSizes_>().AsNoTracking()
                    .Where(item => item.ProductID == productId && productId.HasValue).ToList();

                stockRows = db.Set<Sizes_>().AsNoTracking().OrderBy(item => item.Size)
                    .ToList().Select(size => new StockRow
                    {
                        SizeId = size.ID,
                        SizeLabel = Convert.ToString(size.Size, CultureInfo.CurrentCulture),
                        StockText = stock.Where(row => row.SizeID == size.ID)
                            .Sum(row => row.StockQuantity ?? 0).ToString("G", CultureInfo.CurrentCulture)
                    }).ToList();
                StockGrid.ItemsSource = stockRows;

                if (!productId.HasValue)
                {
                    Preview.Source = CatalogPage.LoadImage(null);
                    PriceBox.Text = "0,00";
                    DiscountBox.Text = "0";
                    return;
                }

                var product = db.Set<Products_>().Find(productId.Value);
                if (product == null)
                {
                    throw new InvalidOperationException("Товар уже удалён. Вернитесь в каталог.");
                }

                IdBox.Text = product.ID.ToString(CultureInfo.CurrentCulture);
                ArticleBox.Text = product.Article;
                NameBox.Text = db.Set<Types_>().Where(item => item.ID == product.TypeID)
                    .Select(item => item.TypeName).FirstOrDefault();
                DescriptionBox.Text = product.Description;
                CategoryBox.SelectedValue = product.CategoryID;
                ManufacturerBox.SelectedValue = product.ManufacturerID;
                SupplierBox.SelectedValue = product.SupplierID;
                PriceBox.Text = (product.Price ?? 0).ToString("0.00", CultureInfo.CurrentCulture);
                UnitBox.Text = product.MeasurementUnit;
                DiscountBox.Text = (product.Discount ?? 0).ToString("G", CultureInfo.CurrentCulture);
                Preview.Source = CatalogPage.LoadImage(product.Photo);
            }
        }

        private void Photo_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Filter = "Изображения (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp"
            };

            if (dialog.ShowDialog(this) != true)
            {
                return;
            }

            try
            {
                selectedPhoto = CatalogPage.ReadLocalImage(dialog.FileName);
                Preview.Source = selectedPhoto;
            }
            catch (Exception ex)
            {
                ShowMessage("Не удалось открыть фото. Выберите исправный файл изображения. " +
                    ex.GetBaseException().Message, "Ошибка", MessageBoxImage.Error);
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            string newPhoto = null;
            string oldPhoto = null;
            try
            {
                StockGrid.CommitEdit(DataGridEditingUnit.Cell, true);
                StockGrid.CommitEdit(DataGridEditingUnit.Row, true);
                string article = ArticleBox.Text.Trim();
                string name = NameBox.Text.Trim();
                string description = DescriptionBox.Text.Trim();
                string unit = UnitBox.Text.Trim();
                if (article.Length == 0 || name.Length == 0 || description.Length == 0 || unit.Length == 0)
                {
                    throw new ArgumentException("Заполните артикул, название, описание и единицу измерения.");
                }

                if (!(CategoryBox.SelectedValue is double category) ||
                    !(ManufacturerBox.SelectedValue is double manufacturer) ||
                    !(SupplierBox.SelectedValue is double supplier))
                {
                    throw new ArgumentException("Выберите категорию, производителя и поставщика.");
                }

                decimal price = ReadNumber(PriceBox.Text, "Цена");
                if (decimal.Round(price, 2) != price)
                {
                    throw new ArgumentException("Укажите цену с точностью до двух знаков после запятой.");
                }

                decimal discount = ReadNumber(DiscountBox.Text, "Скидка");
                if (discount > 100)
                {
                    throw new ArgumentException("Укажите скидку от 0 до 100%.");
                }

                var stock = stockRows.ToDictionary(row => row.SizeId,
                    row => ReadQuantity(row.StockText, "Количество для размера " + row.SizeLabel));

                if (selectedPhoto != null)
                {
                    newPhoto = "images/" + Guid.NewGuid().ToString("N") + ".png";
                    SavePhoto(selectedPhoto, newPhoto);
                }

                using (var db = new UPEntities())
                using (var transaction = db.Database.BeginTransaction(IsolationLevel.Serializable))
                {
                    var products = db.Set<Products_>();
                    var types = db.Set<Types_>();
                    Products_ product;
                    if (productId.HasValue)
                    {
                        product = products.Find(productId.Value);
                        if (product == null)
                        {
                            throw new ArgumentException("Товар уже удалён. Закройте форму и обновите каталог.");
                        }
                    }
                    else
                    {
                        product = new Products_ { ID = (products.Max(item => (double?)item.ID) ?? 0) + 1 };
                    }

                    if (products.Any(item => item.Article == article && item.ID != product.ID))
                    {
                        throw new ArgumentException("Товар с таким артикулом уже есть. Укажите другой артикул.");
                    }

                    var type = types.FirstOrDefault(item => item.TypeName == name);
                    if (type == null)
                    {
                        type = new Types_
                        {
                            ID = (types.Max(item => (double?)item.ID) ?? 0) + 1,
                            TypeName = name
                        };
                        types.Add(type);
                        db.SaveChanges();
                    }

                    if (!productId.HasValue)
                    {
                        products.Add(product);
                    }

                    oldPhoto = product.Photo;
                    product.Article = article;
                    product.TypeID = type.ID;
                    product.Description = description;
                    product.MeasurementUnit = unit;
                    product.CategoryID = category;
                    product.ManufacturerID = manufacturer;
                    product.SupplierID = supplier;
                    product.Price = (double)price;
                    product.Discount = (double)discount;
                    if (newPhoto != null)
                    {
                        product.Photo = newPhoto;
                    }

                    db.SaveChanges();
                    SaveStock(db, product.ID, stock);
                    db.SaveChanges();
                    transaction.Commit();
                }
            }
            catch (ArgumentException ex)
            {
                RemovePendingPhoto(newPhoto);
                ShowMessage(ex.Message, "Проверьте данные", MessageBoxImage.Warning);
                return;
            }
            catch (Exception ex)
            {
                RemovePendingPhoto(newPhoto);
                ShowMessage("Товар не сохранён. Проверьте соединение и введённые данные. " +
                    ex.GetBaseException().Message, "Ошибка", MessageBoxImage.Error);
                return;
            }

            if (newPhoto != null && !string.IsNullOrWhiteSpace(oldPhoto))
            {
                try
                {
                    using (var db = new UPEntities())
                    {
                        RemoveUnusedPhoto(db, oldPhoto);
                    }
                }
                catch (Exception ex)
                {
                    ShowMessage("Товар сохранён. Проверить старое фото не удалось. " +
                        ex.GetBaseException().Message, "Фото товара", MessageBoxImage.Warning);
                }
            }

            DialogResult = true;
        }

        private static double ReadQuantity(string text, string field)
        {
            decimal number = ReadNumber(text, field);
            if (number != decimal.Truncate(number))
            {
                throw new ArgumentException(field + ": укажите целое количество.");
            }
            return (double)number;
        }

        private static decimal ReadNumber(string text, string field)
        {
            decimal number;
            string normalized = (text ?? "").Trim().Replace(',', '.');
            if (!decimal.TryParse(normalized, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture, out number) || number < 0)
            {
                throw new ArgumentException(field + ": введите неотрицательное число.");
            }
            return number;
        }

        private static void SaveStock(DbContext db, double id, Dictionary<double, double> stock)
        {
            var sizes = db.Set<ProductSizes_>();
            var existing = sizes.Where(row => row.ProductID == id && row.SizeID.HasValue)
                .ToList().ToLookup(row => row.SizeID.Value);
            double nextId = (sizes.Max(row => (double?)row.ID) ?? 0) + 1;

            foreach (var size in stock)
            {
                var rows = existing[size.Key].ToList();
                if (rows.Count > 0)
                {
                    if (rows.Sum(row => row.StockQuantity ?? 0) != size.Value)
                    {
                        rows[0].StockQuantity = size.Value;
                        foreach (var duplicate in rows.Skip(1))
                        {
                            duplicate.StockQuantity = 0;
                        }
                    }
                }
                else if (size.Value > 0)
                {
                    sizes.Add(new ProductSizes_
                    {
                        ID = nextId,
                        ProductID = id,
                        SizeID = size.Key,
                        StockQuantity = size.Value
                    });
                    nextId++;
                }
            }
        }

        private static void SavePhoto(BitmapSource image, string photo)
        {
            string path = PhotoFile(photo);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            double scale = Math.Min(1, Math.Min(300.0 / image.PixelWidth, 200.0 / image.PixelHeight));
            BitmapSource scaled = scale < 1
                ? new TransformedBitmap(image, new ScaleTransform(scale, scale))
                : image;
            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(scaled));
            using (var file = new FileStream(path, FileMode.CreateNew))
            {
                encoder.Save(file);
            }
        }

        private static string PhotoFile(string photo)
        {
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images", Path.GetFileName(photo));
        }

        internal static void RemoveUnusedPhoto(DbContext db, string photo)
        {
            if (string.IsNullOrWhiteSpace(photo))
            {
                return;
            }

            string name = Path.GetFileName(photo.Trim());
            if (string.IsNullOrEmpty(name) || name.Equals("picture.png", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            string path = PhotoFile(name);
            if (!File.Exists(path))
            {
                return;
            }

            bool used = db.Set<Products_>().Select(product => product.Photo).ToList()
                .Any(other => string.Equals(Path.GetFileName((other ?? "").Trim()), name,
                    StringComparison.OrdinalIgnoreCase));
            if (!used)
            {
                try
                {
                    File.Delete(path);
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    MessageBox.Show("Изменения сохранены. Старое фото осталось в папке images. " +
                        ex.Message, "Фото товара", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }

        private void RemovePendingPhoto(string photo)
        {
            if (photo == null)
            {
                return;
            }

            try
            {
                using (var db = new UPEntities())
                {
                    RemoveUnusedPhoto(db, photo);
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Проверьте подключение к базе. Временное фото осталось в папке images. " +
                    ex.GetBaseException().Message, "Фото товара", MessageBoxImage.Warning);
            }
        }

        private void ShowMessage(string text, string title, MessageBoxImage icon)
        {
            MessageBox.Show(this, text, title, MessageBoxButton.OK, icon);
        }

        public class StockRow
        {
            public double SizeId { get; set; }
            public string SizeLabel { get; set; }
            public string StockText { get; set; }
        }
    }
}

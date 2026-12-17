using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace _03._12UP.Windows
{
    public partial class OrderEditWindow : Window
    {
        private readonly double? orderId;
        private readonly ObservableCollection<Line> lines = new ObservableCollection<Line>();
        public IEnumerable ProductOptions { get; private set; }

        public class Line
        {
            public double? ProductId { get; set; }
            public string Quantity { get; set; } = "1";
        }

        internal OrderEditWindow(double? id, string user)
        {
            InitializeComponent();
            orderId = id;
            UserLabel.Text = user;
            using (var db = new UPEntities())
            {
                StatusBox.ItemsSource = db.Statuses_.AsNoTracking().ToList();
                PointBox.ItemsSource = db.PVZs_.AsNoTracking().OrderBy(p => p.Address).ToList();
                ClientBox.ItemsSource = db.Users_.OrderBy(u => u.FullName)
                    .Select(u => new { u.ID, u.FullName }).ToList();
                ProductOptions = db.Products_.OrderBy(p => p.Article)
                    .Select(p => new { p.ID, Label = p.Article + " — " + p.Types_.TypeName }).ToList();
                Lines.ItemsSource = lines;
                if (!id.HasValue)
                {
                    OrderDate.SelectedDate = DateTime.Today;
                    DeliveryDate.SelectedDate = DateTime.Today.AddDays(1);
                    StatusBox.SelectedValue = db.Statuses_.FirstOrDefault(s => s.StatusName == "Новый")?.ID;
                    lines.Add(new Line());
                    return;
                }

                Title = "Заказ № " + id;
                var order = db.Orders_.Include(o => o.OrderProducts_).SingleOrDefault(o => o.ID == id);
                if (order == null)
                {
                    throw new InvalidOperationException("Заказ уже удалён.");
                }

                StatusBox.SelectedValue = order.StatusID;
                PointBox.SelectedValue = order.PVZID;
                ClientBox.SelectedValue = order.UserID;
                OrderDate.SelectedDate = order.OrderDate;
                DeliveryDate.SelectedDate = order.DeliverDate;
                foreach (var item in order.OrderProducts_.OrderBy(i => i.ID))
                {
                    lines.Add(new Line { ProductId = item.ProductID, Quantity = item.Quantity.ToString() });
                }
            }
        }

        private void InvalidDate(object sender, DatePickerDateValidationErrorEventArgs e)
        {
            MessageBox.Show(this, "Выберите дату в календаре или введите её в формате ДД.ММ.ГГГГ.",
                "Некорректная дата", MessageBoxButton.OK, MessageBoxImage.Warning);
            ((DatePicker)sender).SelectedDate = null;
        }

        private void AddLine_Click(object sender, RoutedEventArgs e)
        {
            lines.Add(new Line());
        }

        private void RemoveLine_Click(object sender, RoutedEventArgs e)
        {
            lines.Remove((Line)((Button)sender).DataContext);
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                SaveOrder();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(this, ex.Message, "Проверьте заказ", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Не удалось сохранить заказ. Проверьте подключение и актуальность данных. " +
                    ex.GetBaseException().Message, "Ошибка сохранения", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            DialogResult = true;
        }

        private void SaveOrder()
        {
            if (!(StatusBox.SelectedValue is double status) || !(PointBox.SelectedValue is double point))
            {
                throw new ArgumentException("Выберите статус и пункт выдачи.");
            }
            if (!(OrderDate.SelectedDate is DateTime start) || !(DeliveryDate.SelectedDate is DateTime end)
                || start.Year < 1753 || end < start)
            {
                throw new ArgumentException("Укажите обе даты с 1753 года. Дата выдачи не может быть раньше даты заказа.");
            }
            if (lines.Count == 0 || lines.Any(l => !l.ProductId.HasValue ||
                !int.TryParse(l.Quantity, out int count) || count < 1))
            {
                throw new ArgumentException("Добавьте товар. В каждой строке выберите артикул и укажите целое количество от 1.");
            }
            if (lines.GroupBy(l => l.ProductId).Any(g => g.Count() > 1))
            {
                throw new ArgumentException("Артикулы повторяются. Объедините количество товара в одной строке.");
            }

            // Блокировка до конца транзакции защищает ручную нумерацию ID.
            using (var db = new UPEntities())
            using (var transaction = db.Database.BeginTransaction(IsolationLevel.Serializable))
            {
                Orders_ order;
                if (orderId.HasValue)
                {
                    order = db.Orders_.Find(orderId.Value);
                    if (order == null)
                    {
                        throw new ArgumentException("Заказ уже удалён. Вернитесь к списку.");
                    }
                }
                else
                {
                    order = new Orders_
                    {
                        ID = (db.Orders_.Max(o => (double?)o.ID) ?? 0) + 1,
                        Code = (db.Orders_.Max(o => o.Code) ?? 900) + 1
                    };
                    db.Orders_.Add(order);
                }

                order.StatusID = status;
                order.PVZID = point;
                order.UserID = ClientBox.SelectedValue as double?;
                order.OrderDate = start;
                order.DeliverDate = end;
                db.SaveChanges();

                var oldLines = db.OrderProducts_.Where(l => l.OrderID == order.ID).ToList();
                double next = (db.OrderProducts_.Max(l => (double?)l.ID) ?? 0) + 1;
                foreach (var line in lines)
                {
                    var item = oldLines.FirstOrDefault(l => l.ProductID == line.ProductId);
                    if (item == null)
                    {
                        item = new OrderProducts_ { ID = next, ProductID = line.ProductId, OrderID = order.ID };
                        next++;
                        db.OrderProducts_.Add(item);
                    }
                    else
                    {
                        oldLines.Remove(item);
                    }
                    item.Quantity = int.Parse(line.Quantity);
                }
                db.OrderProducts_.RemoveRange(oldLines);
                db.SaveChanges();
                transaction.Commit();
            }
        }
    }
}

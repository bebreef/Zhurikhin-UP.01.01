using System;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

using _03._12UP.Windows;

namespace _03._12UP.pages
{
    public partial class OrdersPage : Page
    {
        private readonly bool admin;

        internal OrdersPage(string user, bool admin)
        {
            InitializeComponent();
            UserLabel.Text = user;
            this.admin = admin;
            Actions.Visibility = admin ? Visibility.Visible : Visibility.Collapsed;
            Reload();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }

        private void Reload()
        {
            using (var db = new UPEntities())
            {
                var orders = db.Orders_.AsNoTracking()
                    .Include(o => o.Statuses_)
                    .Include(o => o.PVZs_)
                    .Include(o => o.OrderProducts_.Select(line => line.Products_))
                    .OrderByDescending(o => o.ID).ToList();

                OrderList.ItemsSource = orders.Select(o => new
                {
                    o.ID,
                    Heading = "Заказ № " + o.ID + "   ·   " + string.Join(", ",
                        o.OrderProducts_.OrderBy(line => line.ID)
                            .Select(line => line.Products_?.Article + " × " + line.Quantity)),
                    Status = o.Statuses_?.StatusName,
                    Address = o.PVZs_?.Address,
                    o.OrderDate,
                    o.DeliverDate
                }).ToList();
                Empty.Visibility = orders.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            OpenEditor(null);
        }

        private void Edit_Click(object sender, MouseButtonEventArgs e)
        {
            if (e.OriginalSource is DependencyObject source &&
                ItemsControl.ContainerFromElement(OrderList, source) is ListViewItem item)
            {
                OrderList.SelectedItem = item.Content;
                OpenEditor((double)OrderList.SelectedValue);
            }
        }

        private void OpenEditor(double? id)
        {
            if (!admin)
            {
                return;
            }

            try
            {
                var dialog = new OrderEditWindow(id, UserLabel.Text) { Owner = Window.GetWindow(this) };
                if (dialog.ShowDialog() == true)
                {
                    Reload();
                }
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (!admin)
            {
                return;
            }
            if (!(OrderList.SelectedValue is double id))
            {
                MessageBox.Show(Window.GetWindow(this), "Выберите заказ в списке.", "Удаление заказа",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (MessageBox.Show(Window.GetWindow(this), $"Удалить заказ № {id} вместе с его позициями? Отменить удаление нельзя.",
                "Удаление заказа", MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No)
                != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                using (var db = new UPEntities())
                using (var transaction = db.Database.BeginTransaction(IsolationLevel.Serializable))
                {
                    var order = db.Orders_.Find(id);
                    if (order != null)
                    {
                        db.OrderProducts_.RemoveRange(db.OrderProducts_.Where(line => line.OrderID == id).ToList());
                        db.Orders_.Remove(order);
                        db.SaveChanges();
                    }
                    transaction.Commit();
                }
                Reload();
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void ShowError(Exception ex)
        {
            MessageBox.Show(Window.GetWindow(this), "Проверьте подключение к базе и откройте список заново. " +
                ex.GetBaseException().Message, "Ошибка при работе с заказами", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}

using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace _03._12UP.pages
{
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            while (NavigationService.RemoveBackEntry() != null)
            {
            }

            LoginBox.Focus();
        }

        private async void SignIn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LoginBox.Text) ||
                PasswordBox.Password.Length == 0)
            {
                MessageBox.Show("Введите логин и пароль.", "Вход", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            await OpenCatalog(false);
        }

        private async void Guest_Click(object sender, RoutedEventArgs e)
        {
            await OpenCatalog(true);
        }

        /// <summary>Авторизация и переход в каталог</summary>
        private async Task OpenCatalog(bool guest)
        {
            LoginPanel.IsEnabled = false;

            try
            {
                string displayName = "Гость";
                string roleName = "";

                if (!guest)
                {
                    string login = LoginBox.Text.Trim();
                    string password = PasswordBox.Password;

                    var accounts = await
                        (from user in Core.Context.Users_
                         join role in Core.Context.Roles_
                         on user.RoleID equals (double?)role.ID
                         where user.Login == login
                         select new
                         {
                             user.FullName,
                             user.Password,
                             role.RoleName
                         }).ToListAsync();

                    var account = accounts.FirstOrDefault(
                        u => u.Password == password);

                    if (account == null)
                    {
                        MessageBox.Show("Проверьте логин, пароль и раскладку клавиатуры.", "Ошибка входа", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    displayName = account.FullName;
                    roleName = account.RoleName;
                }

                var catalog = new CatalogPage(displayName, roleName);

                catalog.LoadProducts();

                PasswordBox.Clear();

                NavigationService.Navigate(catalog);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Проверьте подключение к базе и повторите вход. " + ex.GetBaseException().Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            finally
            {
                LoginPanel.IsEnabled = true;
            }
        }
    }
}
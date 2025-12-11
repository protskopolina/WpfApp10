

using System.Windows;
using WpfApp10.Services;
using WpfApp10.Models;

namespace WpfApp10
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string username = LoginUsernameTextBox.Text.Trim();
            string password = LoginPasswordBox.Password.Trim();

            var user = UserStore.ValidateUser(username, password);
            if (user == null)
            {
                MessageBox.Show("Невірний логін або пароль!", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // --- Вхід успішний, відкриваємо MainWindow ---
            MainWindow mainWindow = new MainWindow(user);
            mainWindow.Show();

            this.Close(); // Закриваємо LoginWindow
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string username = RegisterUsernameTextBox.Text.Trim();
            string password = RegisterPasswordBox.Password.Trim();
            string confirm = RegisterConfirmPasswordBox.Password.Trim();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || password != confirm)
            {
                MessageBox.Show("Перевірте дані для реєстрації!", "Помилка");
                return;
            }

            if (!UserStore.AddUser(username, password))
            {
                MessageBox.Show("Користувач вже існує!", "Помилка");
                return;
            }

            // --- Автоматичний вхід після реєстрації ---
            var user = UserStore.ValidateUser(username, password);
            MainWindow mainWindow = new MainWindow(user);
            mainWindow.Show();
            this.Close();
        }
    }
}

using System;
using System.Windows;
using System.Windows.Input;
using ShopApp.Data;
using ShopApp.Models;

namespace ShopApp
{
    /// <summary>
    /// Окно авторизации пользователя в системе терминала.
    /// </summary>
    public partial class LoginWindow : Window
    {
        private readonly AppDbContext _db;

        /// <summary>
        /// Пользователь, успешно прошедший проверку логина и пароля.
        /// </summary>
        public User? LoggedInUser { get; private set; }

        /// <summary>
        /// Инициализирует окно входа в систему.
        /// </summary>
        /// <param name="db">Контекст доступа к базе данных.</param>
        public LoginWindow(AppDbContext db)
        {
            InitializeComponent();
            _db = db;
            LoginBox.Focus();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            TryLogin();
        }

        private void PasswordBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                TryLogin();
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void TryLogin()
        {
            string login = LoginBox.Text.Trim();
            string password = PasswordBox.Password.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                ErrorText.Text = "Введите логин и пароль для входа.";
                ErrorText.Visibility = Visibility.Visible;
                return;
            }

            try
            {
                User? user = _db.Authenticate(login, password);

                if (user != null)
                {
                    LoggedInUser = user;
                    DialogResult = true;
                    Close();
                }
                else
                {
                    ErrorText.Text = "Неверный логин или пароль. Проверьте введенные данные.";
                    ErrorText.Visibility = Visibility.Visible;
                    PasswordBox.Password = string.Empty;
                    PasswordBox.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при попытке авторизации:\n{ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}

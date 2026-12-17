using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ShopApp.Data;
using ShopApp.Models;

namespace ShopApp
{
    /// <summary>
    /// Главное окно терминала для просмотра каталога товаров и формирования заказа.
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly AppDbContext? _db;
        private List<Product> _allProducts = new();
        private List<Product> _filteredProducts = new();
        private string _searchText = string.Empty;
        private string _selectedManufacturer = "Все производители";
        private decimal? _minPrice;
        private decimal? _maxPrice;
        private string _sortBy = "По умолчанию";

        /// <summary>
        /// Инициализирует главное окно, загружает данные из БД и восстанавливает сессию пользователя.
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();

            try
            {
                string connStr = @"Server=(localdb)\MSSQLLocalDB;Database=BookStoreTerminal;Trusted_Connection=True;TrustServerCertificate=True;";
                _db = new AppDbContext(connStr);
                UpdateUserUI();
                LoadManufacturers();
                LoadData();
                UpdateCartButton();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Не удалось загрузить данные при запуске приложения:\n{ex.Message}",
                    "Ошибка инициализации",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void LoadData()
        {
            if (_db == null) return;

            _allProducts = _db.GetProducts();
            ApplyFilters();
        }

        private void LoadManufacturers()
        {
            if (_db == null) return;

            ManufacturerFilter.Items.Clear();
            ManufacturerFilter.Items.Add("Все производители");

            foreach (string manufacturer in _db.GetManufacturers())
            {
                ManufacturerFilter.Items.Add(manufacturer);
            }

            ManufacturerFilter.SelectedIndex = 0;
        }

        private void ApplyFilters()
        {
            if (ProductsListBox == null || _allProducts == null) return;

            IEnumerable<Product> query = _allProducts;

            if (!string.IsNullOrWhiteSpace(_searchText))
            {
                query = query.Where(p =>
                    p.Name.Contains(_searchText, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrEmpty(_selectedManufacturer) &&
                _selectedManufacturer != "Все производители")
            {
                query = query.Where(p => p.ManufacturerName == _selectedManufacturer);
            }

            if (_minPrice.HasValue)
            {
                query = query.Where(p => p.FinalPrice >= _minPrice.Value);
            }

            if (_maxPrice.HasValue)
            {
                query = query.Where(p => p.FinalPrice <= _maxPrice.Value);
            }

            query = _sortBy switch
            {
                "По стоимости ↑" => query.OrderBy(p => p.FinalPrice),
                "По стоимости ↓" => query.OrderByDescending(p => p.FinalPrice),
                "По наименованию А→Я" => query.OrderBy(p => p.Name),
                "По наименованию Я→А" => query.OrderByDescending(p => p.Name),
                _ => query
            };

            _filteredProducts = query.ToList();
            ProductsListBox.ItemsSource = _filteredProducts;

            CountInfoTextBlock.Text = $"{_filteredProducts.Count} из {_allProducts.Count}";
            EmptyResultTextBlock.Visibility = _filteredProducts.Count == 0
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            _searchText = SearchBox.Text;
            ApplyFilters();
        }

        private void ManufacturerFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ManufacturerFilter.SelectedItem is string manufacturer)
            {
                _selectedManufacturer = manufacturer;
                ApplyFilters();
            }
        }

        private void PriceFilter_TextChanged(object sender, TextChangedEventArgs e)
        {
            _minPrice = ParsePriceInput(MinPriceBox.Text, "минимальной");
            _maxPrice = ParsePriceInput(MaxPriceBox.Text, "максимальной");
            ApplyFilters();
        }

        private decimal? ParsePriceInput(string text, string fieldLabel)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                StatusTextBlock.Text = "Готово";
                return null;
            }

            if (decimal.TryParse(text.Trim(), out decimal value) && value >= 0)
            {
                StatusTextBlock.Text = "Готово";
                return value;
            }

            StatusTextBlock.Text = $"Некорректное значение {fieldLabel} цены. Введите положительное число.";
            return null;
        }

        private void SortBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SortBox.SelectedItem is ComboBoxItem item)
            {
                _sortBy = item.Content?.ToString() ?? "По умолчанию";
                ApplyFilters();
            }
        }

        private void OrderButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button button || button.Tag is not Product product)
                return;

            if (product.StockQuantity <= 0)
            {
                MessageBox.Show(
                    $"Товар «{product.Name}» временно отсутствует на складе.",
                    "Нет в наличии",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            OrderItem? existingItem = CurrentSession.CurrentOrder.OrderItems
                .FirstOrDefault(oi => oi.Article == product.Article);

            if (existingItem != null)
            {
                if (existingItem.Quantity >= product.StockQuantity)
                {
                    MessageBox.Show(
                        $"Достигнуто максимальное доступное количество товара на складе ({product.StockQuantity} шт.).",
                        "Ограничение остатка",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                existingItem.Quantity++;
            }
            else
            {
                CurrentSession.CurrentOrder.OrderItems.Add(new OrderItem
                {
                    ProductId = product.Id,
                    Article = product.Article,
                    ProductName = product.Name,
                    Author = product.Author,
                    CategoryName = product.CategoryName,
                    ManufacturerName = product.ManufacturerName,
                    Description = product.Description,
                    Quantity = 1,
                    Price = product.FinalPrice
                });
            }

            CurrentSession.CurrentOrder.TotalAmount = CurrentSession.CurrentOrder.OrderItems.Sum(oi => oi.Total);
            StatusTextBlock.Text = $"Товар «{product.Name}» добавлен в заказ.";
            UpdateCartButton();
        }

        private void UpdateCartButton()
        {
            int totalItems = CurrentSession.CurrentOrder.OrderItems.Sum(oi => oi.Quantity);
            if (totalItems > 0)
            {
                CartButton.Visibility = Visibility.Visible;
                CartButton.Content = $"Просмотр заказа ({totalItems})";
            }
            else
            {
                CartButton.Visibility = Visibility.Collapsed;
            }
        }

        private void CartButton_Click(object sender, RoutedEventArgs e)
        {
            if (_db == null || CurrentSession.CurrentOrder.OrderItems.Count == 0)
                return;

            var cartWindow = new CartWindow(_db) { Owner = this };
            cartWindow.ShowDialog();

            UpdateCartButton();
            LoadData();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            if (_db == null) return;

            var loginWindow = new LoginWindow(_db) { Owner = this };
            if (loginWindow.ShowDialog() == true && loginWindow.LoggedInUser != null)
            {
                CurrentSession.SignIn(loginWindow.LoggedInUser);
                UpdateUserUI();
                StatusTextBlock.Text = $"Выполнен вход: {CurrentSession.UserFullName}";
            }
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            CurrentSession.SignOut();
            UpdateUserUI();
            StatusTextBlock.Text = "Вы вышли из учетной записи.";
        }

        private void UpdateUserUI()
        {
            if (CurrentSession.IsAuthorized)
            {
                UserInfo.Text = CurrentSession.UserFullName;
                LoginButton.Visibility = Visibility.Collapsed;
                LogoutButton.Visibility = Visibility.Visible;

                bool isStaff = CurrentSession.UserRole == "Администратор" ||
                               CurrentSession.UserRole == "Менеджер";
                OrdersButton.Visibility = isStaff ? Visibility.Visible : Visibility.Collapsed;
            }
            else
            {
                UserInfo.Text = "Гость";
                LoginButton.Visibility = Visibility.Visible;
                LogoutButton.Visibility = Visibility.Collapsed;
                OrdersButton.Visibility = Visibility.Collapsed;
            }
        }
        private void OrdersButton_Click(object sender, RoutedEventArgs e)
        {
            if (_db == null) return;
            var ordersWindow = new OrdersWindow(_db) { Owner = this };
            ordersWindow.ShowDialog();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ShopApp.Data;
using ShopApp.Models;

namespace ShopApp
{
    /// <summary>
    /// Окно просмотра и редактирования заказов для менеджера и администратора.
    /// </summary>
    public partial class OrdersWindow : Window
    {
        private readonly AppDbContext _db;
        private List<Order> _allOrders = new();
        private Order? _selectedOrder;

        /// <summary>
        /// Инициализирует окно управления заказами и проверяет права доступа текущего пользователя.
        /// </summary>
        /// <param name="db">Контекст доступа к базе данных.</param>
        public OrdersWindow(AppDbContext db)
        {
            InitializeComponent();
            _db = db;

            if (CurrentSession.UserRole != "Администратор" && CurrentSession.UserRole != "Менеджер")
            {
                MessageBox.Show(
                    "Доступ к разделу управления заказами разрешен только менеджеру и администратору.",
                    "Доступ запрещен",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                Close();
                return;
            }

            LoadOrders();
        }

        private void LoadOrders()
        {
            try
            {
                _allOrders = _db.GetOrders();
                foreach (Order order in _allOrders)
                {
                    order.OrderItems = _db.GetOrderItems(order.Id);
                }

                OrdersList.ItemsSource = null;
                OrdersList.ItemsSource = _allOrders;
                EmptyOrdersTextBlock.Visibility = _allOrders.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
                UpdateButton.IsEnabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Не удалось загрузить список заказов:\n{ex.Message}",
                    "Ошибка загрузки",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void OrderNumberBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_allOrders == null) return;

            string queryText = OrderNumberBox.Text.Trim();
            if (string.IsNullOrEmpty(queryText))
            {
                OrdersList.ItemsSource = _allOrders;
                EmptyOrdersTextBlock.Visibility = _allOrders.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
                StatusText.Text = string.Empty;
                return;
            }

            if (int.TryParse(queryText, out int number))
            {
                List<Order> filtered = _allOrders.Where(o => o.OrderNumber == number).ToList();
                OrdersList.ItemsSource = filtered;
                EmptyOrdersTextBlock.Visibility = filtered.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
                StatusText.Text = filtered.Count == 0 ? $"Заказ №{number} не найден." : string.Empty;
            }
            else
            {
                StatusText.Text = "Введите числовой номер заказа.";
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            OrderNumberBox.Text = string.Empty;
            LoadOrders();
            StatusText.Text = "Список заказов обновлен.";
        }

        private void OrdersList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedOrder = OrdersList.SelectedItem as Order;

            if (_selectedOrder != null)
            {
                StatusBox.SelectedItem = StatusBox.Items
                    .Cast<ComboBoxItem>()
                    .FirstOrDefault(item => item.Content?.ToString() == _selectedOrder.Status);

                DeliveryDatePicker.SelectedDate = _selectedOrder.DeliveryDate;
                UpdateButton.IsEnabled = true;
            }
            else
            {
                UpdateButton.IsEnabled = false;
            }
        }

        private void UpdateButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedOrder == null)
            {
                MessageBox.Show("Выберите заказ из списка для редактирования.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                string status = (StatusBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Новый";
                DateTime? deliveryDate = DeliveryDatePicker.SelectedDate;

                _db.UpdateOrderStatus(_selectedOrder.Id, status, deliveryDate);

                _selectedOrder.Status = status;
                _selectedOrder.DeliveryDate = deliveryDate;

                OrdersList.Items.Refresh();
                StatusText.Text = $"Заказ №{_selectedOrder.OrderNumber} обновлен.";

                MessageBox.Show(
                    $"Данные заказа №{_selectedOrder.OrderNumber} успешно сохранены.",
                    "Сохранено",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка при обновлении заказа:\n{ex.Message}",
                    "Ошибка сохранения",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}

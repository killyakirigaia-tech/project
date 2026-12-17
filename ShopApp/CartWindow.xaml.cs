using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Win32;
using ShopApp.Data;
using ShopApp.Models;

namespace ShopApp
{
    /// <summary>
    /// Окно просмотра состава текущего заказа, изменения количества и оформления заказа.
    /// </summary>
    public partial class CartWindow : Window
    {
        private readonly AppDbContext _db;

        /// <summary>
        /// Инициализирует окно просмотра заказа.
        /// </summary>
        /// <param name="db">Контекст доступа к базе данных.</param>
        public CartWindow(AppDbContext db)
        {
            InitializeComponent();
            _db = db;

            ClientInfoTextBlock.Text = CurrentSession.IsAuthorized
                ? $"Клиент: {CurrentSession.UserFullName}"
                : "Клиент: Гость";

            RefreshOrderView();
        }

        private void RefreshOrderView()
        {
            ItemsListBox.ItemsSource = null;
            ItemsListBox.ItemsSource = CurrentSession.CurrentOrder.OrderItems;

            CurrentSession.CurrentOrder.TotalAmount = CurrentSession.CurrentOrder.OrderItems.Sum(oi => oi.Total);
            TotalTextBlock.Text = $"Итого к оплате: {CurrentSession.CurrentOrder.TotalAmount:F2} руб.";

            if (CurrentSession.CurrentOrder.OrderItems.Count == 0)
            {
                Close();
            }
        }

        private void RemoveOne_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button button || button.Tag is not OrderItem item) return;

            if (item.Quantity > 1)
            {
                item.Quantity--;
            }
            else
            {
                CurrentSession.CurrentOrder.OrderItems.Remove(item);
            }

            RefreshOrderView();
        }

        private void AddOne_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button button || button.Tag is not OrderItem item) return;

            Product? product = _db.GetProducts().FirstOrDefault(p => p.Article == item.Article);
            if (product != null && item.Quantity >= product.StockQuantity)
            {
                MessageBox.Show($"Доступно на складе: {product.StockQuantity} шт.", "Ограничение остатка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            item.Quantity++;
            RefreshOrderView();
        }

        private void DeleteItem_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button button || button.Tag is not OrderItem item) return;

            CurrentSession.CurrentOrder.OrderItems.Remove(item);
            RefreshOrderView();
        }

        private void QuantityBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && sender is TextBox textBox)
            {
                ApplyManualQuantity(textBox);
            }
        }

        private void QuantityBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (sender is TextBox textBox)
            {
                ApplyManualQuantity(textBox);
            }
        }

        private void ApplyManualQuantity(TextBox textBox)
        {
            if (textBox.Tag is not OrderItem item) return;

            if (!int.TryParse(textBox.Text, out int newQty) || newQty < 0)
            {
                MessageBox.Show("Введите корректное целое число (0 для удаления товара).", "Некорректный ввод", MessageBoxButton.OK, MessageBoxImage.Warning);
                RefreshOrderView();
                return;
            }

            if (newQty == 0)
            {
                CurrentSession.CurrentOrder.OrderItems.Remove(item);
            }
            else
            {
                Product? product = _db.GetProducts().FirstOrDefault(p => p.Article == item.Article);
                if (product != null && newQty > product.StockQuantity)
                {
                    MessageBox.Show($"На складе доступно только {product.StockQuantity} шт.", "Ограничение остатка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    newQty = product.StockQuantity;
                }
                item.Quantity = newQty;
            }

            RefreshOrderView();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentSession.CurrentOrder.OrderItems.Count == 0) return;

            try
            {
                Order order = CurrentSession.CurrentOrder;
                order.UserId = CurrentSession.UserId;
                order.UserName = CurrentSession.IsAuthorized ? CurrentSession.UserFullName : "Гость";
                order.Status = "Новый";
                order.OrderDate = DateTime.Now;
                order.TotalAmount = order.OrderItems.Sum(oi => oi.Total);

                _db.SaveOrder(order);

                MessageBoxResult result = MessageBox.Show(
                    $"Заказ №{order.OrderNumber} успешно оформлен!\nКод получения: {order.PickupCode}\n\nСохранить талон на получение заказа в файл?",
                    "Заказ оформлен",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Information);

                if (result == MessageBoxResult.Yes)
                {
                    SaveReceipt(order);
                }

                CurrentSession.ResetOrder();
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при оформлении заказа:\n{ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private static void SaveReceipt(Order order)
        {
            var dialog = new SaveFileDialog
            {
                Filter = "Текстовые файлы (*.txt)|*.txt",
                DefaultExt = "txt",
                FileName = $"Талон_заказа_{order.OrderNumber}.txt"
            };

            if (dialog.ShowDialog() == true)
            {
                var sb = new StringBuilder();
                sb.AppendLine("========= ТАЛОН НА ПОЛУЧЕНИЕ ЗАКАЗА =========");
                sb.AppendLine($"Дата заказа:    {order.OrderDate:dd.MM.yyyy}");
                sb.AppendLine($"Номер заказа:   {order.OrderNumber}");
                sb.AppendLine($"Код получения:  {order.PickupCode}");
                if (!string.IsNullOrWhiteSpace(order.UserName) && order.UserName != "Гость")
                {
                    sb.AppendLine($"Клиент:         {order.UserName}");
                }
                sb.AppendLine("---------------------------------------------");
                sb.AppendLine("Состав заказа:");

                foreach (OrderItem item in order.OrderItems)
                {
                    sb.AppendLine($"- {item.ProductName} ({item.Author}) — {item.Quantity} шт. x {item.Price:F2} руб. = {item.Total:F2} руб.");
                }

                sb.AppendLine("---------------------------------------------");
                sb.AppendLine($"Сумма заказа:   {order.TotalAmount:F2} руб.");
                sb.AppendLine("=============================================");

                File.WriteAllText(dialog.FileName, sb.ToString(), Encoding.UTF8);
                MessageBox.Show("Талон успешно сохранен.", "Сохранение выполнено", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}

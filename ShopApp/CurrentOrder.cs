using System.Collections.Generic;
using ShopApp.Models;

namespace ShopApp
{
    /// <summary>
    /// Управляет текущим заказом терминала и данными авторизованного пользователя.
    /// </summary>
    public static class CurrentSession
    {
        /// <summary>
        /// Текущий формируемый заказ покупателя.
        /// </summary>
        public static Order CurrentOrder { get; set; } = new Order
        {
            OrderItems = new List<OrderItem>()
        };

        /// <summary>
        /// Возвращает true, если пользователь авторизован в системе.
        /// </summary>
        public static bool IsAuthorized => Settings.Default.UserId > 0;

        /// <summary>
        /// Идентификатор текущего авторизованного пользователя или null для гостя.
        /// </summary>
        public static int? UserId => Settings.Default.UserId > 0 ? Settings.Default.UserId : null;

        /// <summary>
        /// ФИО текущего пользователя из настроек приложения.
        /// </summary>
        public static string UserFullName => Settings.Default.UserFullName;

        /// <summary>
        /// Роль текущего пользователя из настроек приложения.
        /// </summary>
        public static string UserRole => Settings.Default.UserRole;

        /// <summary>
        /// Сохраняет данные авторизованного пользователя в настройки приложения.
        /// </summary>
        /// <param name="user">Объект авторизованного пользователя.</param>
        public static void SignIn(User user)
        {
            Settings.Default.UserId = user.Id;
            Settings.Default.UserFullName = user.FullName;
            Settings.Default.UserRole = user.Role;
            Settings.Default.Save();
        }

        /// <summary>
        /// Очищает данные пользователя в настройках приложения при выходе.
        /// </summary>
        public static void SignOut()
        {
            Settings.Default.UserId = 0;
            Settings.Default.UserFullName = string.Empty;
            Settings.Default.UserRole = string.Empty;
            Settings.Default.Save();
        }

        /// <summary>
        /// Сбрасывает текущий заказ после оформления или очистки корзины.
        /// </summary>
        public static void ResetOrder()
        {
            CurrentOrder = new Order
            {
                OrderItems = new List<OrderItem>()
            };
        }
    }
}

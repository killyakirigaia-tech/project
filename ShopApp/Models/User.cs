namespace ShopApp.Models
{
    /// <summary>
    /// Модель пользователя системы.
    /// </summary>
    public class User
    {
        /// <summary>Уникальный идентификатор пользователя.</summary>
        public int Id { get; set; }

        /// <summary>Фамилия, имя и отчество пользователя.</summary>
        public string FullName { get; set; } = string.Empty;

        /// <summary>Логин для входа в систему.</summary>
        public string Login { get; set; } = string.Empty;

        /// <summary>Хеш пароля пользователя.</summary>
        public string PasswordHash { get; set; } = string.Empty;

        /// <summary>Роль пользователя в системе.</summary>
        public string Role { get; set; } = string.Empty;
    }
}

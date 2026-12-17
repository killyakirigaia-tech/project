using System;
using System.Globalization;
using System.IO;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace ShopApp.Converters
{
    /// <summary>
    /// Конвертер пути к изображению товара в объект BitmapImage с подстановкой заглушки.
    /// </summary>
    public class ImageConverter : IValueConverter
    {
        /// <summary>
        /// Преобразует имя файла изображения в BitmapImage. При отсутствии файла возвращает picture.png.
        /// </summary>
        /// <param name="value">Имя файла или относительный путь к изображению.</param>
        /// <param name="targetType">Целевой тип привязки.</param>
        /// <param name="parameter">Дополнительный параметр конвертера.</param>
        /// <param name="culture">Информация о культуре.</param>
        /// <returns>Объект BitmapImage для отображения в интерфейсе.</returns>
        public object? Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string placeholderPath = Path.Combine(baseDir, "Images", "picture.png");

            string? imageName = value?.ToString();
            if (!string.IsNullOrWhiteSpace(imageName))
            {
                string[] candidatePaths =
                {
                    Path.Combine(baseDir, "Images", Path.GetFileName(imageName)),
                    Path.Combine(baseDir, imageName),
                    imageName
                };

                foreach (string path in candidatePaths)
                {
                    if (File.Exists(path))
                    {
                        var loaded = LoadBitmap(path);
                        if (loaded != null)
                        {
                            return loaded;
                        }
                    }
                }
            }

            return File.Exists(placeholderPath) ? LoadBitmap(placeholderPath) : null;
        }

        /// <summary>
        /// Обратное преобразование не поддерживается.
        /// </summary>
        /// <param name="value">Значение привязки.</param>
        /// <param name="targetType">Целевой тип.</param>
        /// <param name="parameter">Дополнительный параметр.</param>
        /// <param name="culture">Информация о культуре.</param>
        /// <returns>Не возвращает значение, выбрасывает NotSupportedException.</returns>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }

        private static BitmapImage? LoadBitmap(string filePath)
        {
            try
            {
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(filePath, UriKind.Absolute);
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();
                bitmap.Freeze();
                return bitmap;
            }
            catch
            {
                return null;
            }
        }
    }
}

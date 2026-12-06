using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Chipher.Helpers;

public static class ImageHelper
{
    /// <summary>
    /// Читает картинку с диска, ресайзит её до указанных размеров и возвращает массив байтов (PNG).
    /// </summary>
    public static byte[]? ProcessImageFile(string filePath, int maxWidth = 124, int maxHeight = 124)
    {
        try
        {
            var originalBytes = File.ReadAllBytes(filePath);
            using var ms = new MemoryStream(originalBytes);
            
            // Читаем картинку
            var decoder = BitmapDecoder.Create(ms, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad);
            var frame = decoder.Frames[0];

            // Вычисляем пропорции, чтобы не сплющить картинку
            double ratioX = (double)maxWidth / frame.PixelWidth;
            double ratioY = (double)maxHeight / frame.PixelHeight;
            double ratio = Math.Min(ratioX, ratioY); // Берем меньший коэффициент, чтобы картинка вписалась целиком

            // Если картинка уже маленькая, не растягиваем её
            if (ratio >= 1.0)
                ratio = 1.0;

            var transformed = new TransformedBitmap(frame, new ScaleTransform(ratio, ratio));

            // Кодируем в PNG (сохраняет прозрачность, что важно для иконок)
            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(transformed));

            using var outStream = new MemoryStream();
            encoder.Save(outStream);
            return outStream.ToArray();
        }
        catch (Exception ex)
        {
            // Логируем ошибку (например, битый файл)
            System.Diagnostics.Debug.WriteLine($"Ошибка загрузки изображения: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// Превращает массив байтов из БД в картинку для WPF.
    /// </summary>
    public static BitmapImage? BytesToImage(byte[]? bytes)
    {
        if (bytes == null || bytes.Length == 0)
            return null;

        using var ms = new MemoryStream(bytes);
        var image = new BitmapImage();
        image.BeginInit();
        image.CacheOption = BitmapCacheOption.OnLoad; // Загружаем в память сразу
        image.StreamSource = ms;
        image.EndInit();
        image.Freeze(); // Замораживаем для потокобезопасности и производительности
        return image;
    }
}
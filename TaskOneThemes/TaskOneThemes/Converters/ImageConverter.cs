using Avalonia.Data.Converters;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using System;
using System.Collections.Concurrent;
using System.Globalization;
using System.IO;
using System.Net.Http;

namespace TaskOneThemes.Converters
{
    public class ImageConverter : IValueConverter
    {
        private static readonly ConcurrentDictionary<string, Bitmap> _imageCache = new ConcurrentDictionary<string, Bitmap>();

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string path && !string.IsNullOrEmpty(path))
            {
                try
                {
                    if (_imageCache.TryGetValue(path, out var cachedImage))
                    {
                        return cachedImage;
                    }

                    Bitmap image = null;

                    if (path.StartsWith("avares://", StringComparison.OrdinalIgnoreCase))
                    {
                        image = new Bitmap(AssetLoader.Open(new Uri(path)));
                    }
                    else if (File.Exists(path))
                    {
                        image = new Bitmap(path);
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine($"Image not found: {path}");
                        return null;
                    }

                    if (image != null)
                    {
                        _imageCache[path] = image;
                        return image;
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error loading image '{path}': {ex.Message}");
                    return null;
                }
            }

            System.Diagnostics.Debug.WriteLine($"Invalid image path: {value}");
            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException("ConvertBack is not supported for images");
        }
    }
}
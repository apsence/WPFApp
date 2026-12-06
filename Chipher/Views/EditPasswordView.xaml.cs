using System.Windows;
using Chipher.Views;
using Microsoft.Win32;
using System.IO;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using Chipher.Helpers;

namespace Chipher.Views;

public partial class EditPasswordView : Window
{
    private readonly VaultItemValidator _validator = new();
    private byte[]? _selectedIconBytes = null;
    private bool _isUpdatingPassword;
    
    private static readonly ImageSource HideEyeIcon = new BitmapImage(
        new Uri("pack://application:,,,/Chipher;component/Resources/Images/UI/hideEye.png"));
    
    private static readonly ImageSource ShowEyeIcon = new BitmapImage(
        new Uri("pack://application:,,,/Chipher;component/Resources/Images/UI/showEye.png"));
    
    public EditPasswordView()
    {
        InitializeComponent();
    }

    private void CloseWindowButton_OnClick(object sender, RoutedEventArgs e)
    {
        Close();
    }
    
    private void PasswordInput_LostFocus(object sender, RoutedEventArgs e)
    {
        // Здесь логика, которая должна выполняться при потере фокуса
        // Например, валидация пароля и вывод ошибки в HintTextBlock
    }
    

    private void EditIconButton_OnClick(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = "Выберите иконку для сайта",
            Filter = "Image files (*.png;*.jpg;*.jpeg;*.ico)|*.png;*.jpg;*.jpeg;*.ico|All files (*.*)|*.*"
        };

        if (dialog.ShowDialog() == true)
        {
            // 1. Обрабатываем файл (конвертация в PNG)
            var processedBytes = ImageHelper.ProcessImageFile(dialog.FileName, 124, 124);

            if (processedBytes != null)
            {
                _selectedIconBytes = processedBytes;

                // 2. Обновляем картинку в UI
                var imageSource = ImageHelper.BytesToImage(_selectedIconBytes);
                if (imageSource != null)
                {
                    IconImage.Source = imageSource; 
                }
            }
            else
            {
                MessageBox.Show("Не удалось загрузить изображение. Возможно, файл поврежден.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private void SaveButton_OnClick(object sender, RoutedEventArgs e)
    {
        throw new NotImplementedException();
    }
}